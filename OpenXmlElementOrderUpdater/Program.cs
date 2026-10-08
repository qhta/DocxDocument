using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Schema;

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Office.Y2022.FeaturePropertyBag;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

internal static class Program
{
  private static int Main(string[] args)
  {
    var options = AppOptions.Parse(args);
    if (options.ShowHelp)
    {
      AppOptions.PrintHelp();
      return 0;
    }

    var repoRoot = options.RootPath ?? FindRepoRoot(AppContext.BaseDirectory);

    if (repoRoot == null)
    {
      Console.WriteLine("Could not find repository root.");
      return 1;
    }

    var projectRoot = Path.Combine(repoRoot, "DocumentModel.InOpenXml");
    var schemaDirectory = Path.Combine(repoRoot, "DocumentModel.BaseConverters", "Schema");
    var schemaPaths = new[]
    {
      Path.Combine(schemaDirectory, "wml.xsd"),
      Path.Combine(schemaDirectory, "vml-main.xsd")
    };

    if (!Directory.Exists(projectRoot))
    {
      Console.WriteLine($"Project folder not found: {projectRoot}");
      return 1;
    }

    var missingSchemaPaths = schemaPaths.Where(path => !File.Exists(path)).ToArray();
    if (missingSchemaPaths.Length > 0)
    {
      Console.WriteLine($"Schema file not found: {string.Join(", ", missingSchemaPaths)}");
      return 1;
    }

    var schemaOrder = new SchemaOrderProvider(schemaPaths);

    var files = Directory.GetFiles(projectRoot, "*.cs", SearchOption.AllDirectories)
      .Where(file => !file.Contains("\\bin\\", StringComparison.OrdinalIgnoreCase)
                     && !file.Contains("\\obj\\", StringComparison.OrdinalIgnoreCase))
      .ToArray();

    var reportRows = new List<ChangeRow>();
    var updatedCount = 0;
    var totalStats = ProcessingStats.Empty;
    var totalResolutionFailures = new Dictionary<string, int>(StringComparer.Ordinal);
    foreach (var file in files)
    {
      var result = ProcessFile(file, schemaOrder, options);
      totalStats = totalStats.Add(result.Stats);
      foreach (var failure in result.ResolutionFailures)
      {
        if (totalResolutionFailures.TryGetValue(failure.Key, out var count))
          totalResolutionFailures[failure.Key] = count + failure.Count;
        else
          totalResolutionFailures[failure.Key] = failure.Count;
      }

      if (result.IsChanged)
      {
        updatedCount++;
        reportRows.AddRange(result.Changes);
        Console.WriteLine(options.DryRun ? $"Would update: {file}" : $"Updated: {file}");
      }
    }

    WriteCsvReport(options.GetReportPath(repoRoot), reportRows);

    Console.WriteLine($"Done. Updated files: {updatedCount}. Changed attributes: {reportRows.Count}");
    Console.WriteLine($"Diagnostics: classes={totalStats.ClassesVisited}, classesWithOpenXmlType={totalStats.ClassesWithOpenXmlType}, classesWithSchemaOrder={totalStats.ClassesWithSchemaOrder}, openXmlElementAttributes={totalStats.OpenXmlElementAttributesVisited}, matchedBySchema={totalStats.OpenXmlElementAttributesMatchedBySchema}, classTypeResFailures={totalStats.ClassOpenXmlTypeResolutionFailures}, attrTypeResFailures={totalStats.AttributeOpenXmlTypeResolutionFailures}");
    Console.WriteLine($"Schema diagnostics: lookups={schemaOrder.LookupCount}, cacheHits={schemaOrder.CacheHitCount}, successfulLookups={schemaOrder.SuccessfulLookupCount}");

    if (totalResolutionFailures.Count > 0)
    {
      Console.WriteLine("Top type resolution failures:");
      foreach (var pair in totalResolutionFailures.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.Ordinal).Take(12))
        Console.WriteLine($"  {pair.Value,4}x {pair.Key}");
    }

    return 0;
  }

  private static FileProcessResult ProcessFile(string filePath, SchemaOrderProvider schemaOrder, AppOptions options)
  {
    var text = File.ReadAllText(filePath);
    var tree = CSharpSyntaxTree.ParseText(text);
    var root = tree.GetCompilationUnitRoot();

    var aliasMap = BuildAliasMap(filePath, root);
    var rewriter = new OpenXmlElementOrderRewriter(aliasMap, schemaOrder, options.OnlyMissingOrder);
    var newRoot = rewriter.Visit(root);

    if (!rewriter.Changed)
      return FileProcessResult.NoChanges with
      {
        Stats = rewriter.GetStats(),
        ResolutionFailures = rewriter.GetResolutionFailures()
      };

    if (!options.DryRun)
    {
      if (options.Backup && !File.Exists(filePath + ".bak"))
        File.Copy(filePath, filePath + ".bak");

      File.WriteAllText(filePath, newRoot.NormalizeWhitespace("  ").ToFullString());
    }

    return new FileProcessResult(
      true,
      rewriter.Changes.Select(change => change with { FilePath = filePath }).ToArray(),
      rewriter.GetStats(),
      rewriter.GetResolutionFailures());
  }

  private static void WriteCsvReport(string reportPath, IReadOnlyList<ChangeRow> rows)
  {
    using var writer = new StreamWriter(reportPath, false);
    writer.WriteLine("FilePath,ClassName,PropertyName,OpenXmlElementType,OldOrder,NewOrder,Action");
    foreach (var row in rows)
    {
      writer.WriteLine(string.Join(",",
        Csv(row.FilePath),
        Csv(row.ClassName),
        Csv(row.PropertyName),
        Csv(row.OpenXmlElementType),
        Csv(row.OldOrder),
        Csv(row.NewOrder),
        Csv(row.Action)));
    }

    Console.WriteLine($"CSV report: {reportPath}");
  }

  private static string Csv(string? value)
  {
    value ??= string.Empty;
    return '"' + value.Replace("\"", "\"\"") + '"';
  }

  private static string? FindRepoRoot(string start)
  {
    var directory = new DirectoryInfo(start);
    while (directory != null)
    {
      if (Directory.Exists(Path.Combine(directory.FullName, "DocumentModel.InOpenXml")) &&
          Directory.Exists(Path.Combine(directory.FullName, "DocumentModel.BaseConverters")))
        return directory.FullName;
      directory = directory.Parent;
    }

    return null;
  }

  private static Dictionary<string, string> BuildAliasMap(string filePath, CompilationUnitSyntax root)
  {
    var map = new Dictionary<string, string>(StringComparer.Ordinal);

    foreach (var usingDirective in root.Usings.Where(u => u.Alias != null && u.Name != null))
      map[usingDirective.Alias!.Name.Identifier.Text] = usingDirective.Name!.ToString();

    var projectDir = FindProjectRoot(Path.GetDirectoryName(filePath)!);
    if (projectDir == null)
      return map;

    AddGlobalAliases(projectDir, map);

    foreach (var csproj in Directory.GetFiles(projectDir, "*.csproj", SearchOption.TopDirectoryOnly))
      AddLinkedGlobalAliases(csproj, map);

    return map;
  }

  private static string? FindProjectRoot(string startDir)
  {
    var dir = new DirectoryInfo(startDir);
    while (dir != null)
    {
      if (dir.GetFiles("*.csproj").Length > 0)
        return dir.FullName;
      dir = dir.Parent;
    }

    return null;
  }

  private static void AddGlobalAliases(string projectDir, Dictionary<string, string> map)
  {
    var globalUsingsPath = Path.Combine(projectDir, "GlobalUsings.cs");
    if (!File.Exists(globalUsingsPath))
      return;

    AddAliasesFromFile(globalUsingsPath, map);
  }

  private static void AddAliasesFromFile(string sourceFilePath, Dictionary<string, string> map)
  {
    foreach (var line in File.ReadLines(sourceFilePath))
    {
      var trimmed = line.Trim();
      if (!trimmed.StartsWith("global using", StringComparison.Ordinal) || !trimmed.Contains('='))
        continue;

      var eq = trimmed.IndexOf('=');
      var alias = trimmed.Substring("global using".Length, eq - "global using".Length).Trim();
      var ns = trimmed.Substring(eq + 1).Trim().TrimEnd(';');
      if (!string.IsNullOrWhiteSpace(alias) && !string.IsNullOrWhiteSpace(ns) && !map.ContainsKey(alias))
        map[alias] = ns;
    }
  }

  private static void AddLinkedGlobalAliases(string csprojPath, Dictionary<string, string> map)
  {
    var projectDir = Path.GetDirectoryName(csprojPath)!;
    var regex = new Regex("<Compile\\s+Include=\"(?<include>[^\"]+)\"\\s+Link=\"(?<link>[^\"]+)\"\\s*/>", RegexOptions.Compiled);

    foreach (var line in File.ReadLines(csprojPath))
    {
      var match = regex.Match(line);
      if (!match.Success)
        continue;

      var include = match.Groups["include"].Value;
      if (string.IsNullOrWhiteSpace(include))
        continue;

      var full = Path.GetFullPath(Path.Combine(projectDir, include));
      if (File.Exists(full))
        AddAliasesFromFile(full, map);
    }
  }
}

internal sealed record AppOptions(string? RootPath, bool DryRun, bool Backup, bool OnlyMissingOrder, string? ReportPath, bool ShowHelp)
{
  public static AppOptions Parse(string[] args)
  {
    string? rootPath = null;
    bool dryRun = false;
    bool backup = false;
    bool onlyMissing = false;
    string? reportPath = null;
    bool showHelp = false;

    for (var i = 0; i < args.Length; i++)
    {
      var arg = args[i];
      switch (arg)
      {
        case "--help":
        case "-h":
          showHelp = true;
          break;
        case "--dry-run":
          dryRun = true;
          break;
        case "--backup":
          backup = true;
          break;
        case "--only-missing-order":
          onlyMissing = true;
          break;
        case "--root":
          if (i + 1 < args.Length)
            rootPath = args[++i];
          break;
        case "--report":
          if (i + 1 < args.Length)
            reportPath = args[++i];
          break;
        default:
          if (!arg.StartsWith("-", StringComparison.Ordinal) && rootPath == null)
            rootPath = arg;
          break;
      }
    }

    return new AppOptions(rootPath, dryRun, backup, onlyMissing, reportPath, showHelp);
  }

  public string GetReportPath(string repoRoot)
  {
    if (!string.IsNullOrWhiteSpace(ReportPath))
      return Path.IsPathRooted(ReportPath) ? ReportPath : Path.GetFullPath(Path.Combine(repoRoot, ReportPath));
    return Path.Combine(repoRoot, "OpenXmlElementOrderUpdater-report.csv");
  }

  public static void PrintHelp()
  {
    Console.WriteLine("OpenXmlElementOrderUpdater");
    Console.WriteLine("Usage:");
    Console.WriteLine("  dotnet run --project OpenXmlElementOrderUpdater [--root <repo>] [--dry-run] [--backup] [--only-missing-order] [--report <csvPath>]");
  }
}

internal readonly record struct FileProcessResult(bool IsChanged, IReadOnlyList<ChangeRow> Changes, ProcessingStats Stats, IReadOnlyList<ResolutionFailureRow> ResolutionFailures)
{
  public static FileProcessResult NoChanges => new(false, Array.Empty<ChangeRow>(), ProcessingStats.Empty, Array.Empty<ResolutionFailureRow>());
}

internal readonly record struct ProcessingStats(
  int ClassesVisited,
  int ClassesWithOpenXmlType,
  int ClassesWithSchemaOrder,
  int OpenXmlElementAttributesVisited,
  int OpenXmlElementAttributesMatchedBySchema,
  int ClassOpenXmlTypeResolutionFailures,
  int AttributeOpenXmlTypeResolutionFailures)
{
  public static ProcessingStats Empty => new(0, 0, 0, 0, 0, 0, 0);

  public ProcessingStats Add(ProcessingStats other)
    => new(
      ClassesVisited + other.ClassesVisited,
      ClassesWithOpenXmlType + other.ClassesWithOpenXmlType,
      ClassesWithSchemaOrder + other.ClassesWithSchemaOrder,
      OpenXmlElementAttributesVisited + other.OpenXmlElementAttributesVisited,
      OpenXmlElementAttributesMatchedBySchema + other.OpenXmlElementAttributesMatchedBySchema,
      ClassOpenXmlTypeResolutionFailures + other.ClassOpenXmlTypeResolutionFailures,
      AttributeOpenXmlTypeResolutionFailures + other.AttributeOpenXmlTypeResolutionFailures);
}

internal readonly record struct ResolutionFailureRow(string Key, int Count);

internal sealed record ChangeRow(string FilePath, string ClassName, string PropertyName, string OpenXmlElementType, string OldOrder, string NewOrder, string Action);

internal sealed class OpenXmlElementOrderRewriter : CSharpSyntaxRewriter
{
  private sealed record OpenXmlTypeRef(Type Type, string NamespaceUri, string LocalName, string? SchemaTypeLocalName, string DisplayName);

  private readonly Dictionary<string, string> _aliasMap;
  private readonly SchemaOrderProvider _schemaOrder;
  private readonly bool _onlyMissingOrder;
  private string _currentClassName = string.Empty;
  private int _classesVisited;
  private int _classesWithOpenXmlType;
  private int _classesWithSchemaOrder;
  private int _openXmlElementAttributesVisited;
  private int _openXmlElementAttributesMatchedBySchema;
  private int _classOpenXmlTypeResolutionFailures;
  private int _attributeOpenXmlTypeResolutionFailures;
  private readonly Dictionary<string, int> _resolutionFailures = new(StringComparer.Ordinal);

  public bool Changed { get; private set; }
  public List<ChangeRow> Changes { get; } = new();

  public OpenXmlElementOrderRewriter(Dictionary<string, string> aliasMap, SchemaOrderProvider schemaOrder, bool onlyMissingOrder)
  {
    _aliasMap = aliasMap;
    _schemaOrder = schemaOrder;
    _onlyMissingOrder = onlyMissingOrder;
  }

  public override SyntaxNode? VisitClassDeclaration(ClassDeclarationSyntax node)
  {
    _classesVisited++;
    _currentClassName = node.Identifier.Text;
    var classOpenXmlType = GetClassOpenXmlType(node);
    if (classOpenXmlType == null)
      return base.VisitClassDeclaration(node);

    _classesWithOpenXmlType++;
    if (!_schemaOrder.TryGetOrder(classOpenXmlType.NamespaceUri, classOpenXmlType.LocalName, classOpenXmlType.SchemaTypeLocalName, classOpenXmlType.Type, out var orderList))
      return base.VisitClassDeclaration(node);

    _classesWithSchemaOrder++;

    var newMembers = new List<MemberDeclarationSyntax>(node.Members.Count);

    foreach (var member in node.Members)
    {
      if (member is not PropertyDeclarationSyntax property)
      {
        newMembers.Add(member);
        continue;
      }

      var rewrittenProperty = RewriteProperty(property, orderList);
      newMembers.Add(rewrittenProperty);
    }

    return node.WithMembers(SyntaxFactory.List(newMembers));
  }

  private PropertyDeclarationSyntax RewriteProperty(PropertyDeclarationSyntax property, IReadOnlyDictionary<(string Ns, string Local), int> orderList)
  {
    var newAttributeLists = new List<AttributeListSyntax>();

    foreach (var attrList in property.AttributeLists)
    {
      var newAttributes = new List<AttributeSyntax>();

      foreach (var attr in attrList.Attributes)
      {
        if (!IsOpenXmlElementAttribute(attr))
        {
          newAttributes.Add(attr);
          continue;
        }

        _openXmlElementAttributesVisited++;

        var openXmlElementType = GetAttributeOpenXmlType(attr);
        if (openXmlElementType == null)
        {
          newAttributes.Add(attr);
          continue;
        }

        var key = (openXmlElementType.NamespaceUri, openXmlElementType.LocalName);
        if (!orderList.TryGetValue(key, out var order))
        {
          newAttributes.Add(attr);
          continue;
        }

        _openXmlElementAttributesMatchedBySchema++;

        newAttributes.Add(SetOrAddOrderArgument(attr, order, property.Identifier.Text, openXmlElementType.DisplayName));
      }

      newAttributeLists.Add(attrList.WithAttributes(SyntaxFactory.SeparatedList(newAttributes)));
    }

    return property.WithAttributeLists(SyntaxFactory.List(newAttributeLists));
  }

  private AttributeSyntax SetOrAddOrderArgument(AttributeSyntax attr, int order, string propertyName, string openXmlElementTypeName)
  {
    var arguments = attr.ArgumentList?.Arguments ?? default;
    var argumentList = arguments.ToList();

    for (var i = 0; i < argumentList.Count; i++)
    {
      var arg = argumentList[i];
      if (arg.NameEquals?.Name.Identifier.Text == "Order")
      {
        var current = arg.Expression.ToString();
        var target = order.ToString();
        if (_onlyMissingOrder)
          return attr;

        if (!string.Equals(current, target, StringComparison.Ordinal))
        {
          argumentList[i] = arg.WithExpression(SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(order)));
          Changed = true;
          Changes.Add(new ChangeRow(string.Empty, _currentClassName, propertyName, openXmlElementTypeName, current, target, "UpdatedOrder"));
        }

        return attr.WithArgumentList(SyntaxFactory.AttributeArgumentList(SyntaxFactory.SeparatedList(argumentList)));
      }
    }

    argumentList.Add(SyntaxFactory.AttributeArgument(
        nameEquals: SyntaxFactory.NameEquals("Order"),
        nameColon: null,
        expression: SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(order))));

    Changed = true;
    Changes.Add(new ChangeRow(string.Empty, _currentClassName, propertyName, openXmlElementTypeName, string.Empty, order.ToString(CultureInfo.InvariantCulture), "AddedOrder"));
    return attr.WithArgumentList(SyntaxFactory.AttributeArgumentList(SyntaxFactory.SeparatedList(argumentList)));
  }

  public ProcessingStats GetStats()
    => new(
      _classesVisited,
      _classesWithOpenXmlType,
      _classesWithSchemaOrder,
      _openXmlElementAttributesVisited,
      _openXmlElementAttributesMatchedBySchema,
      _classOpenXmlTypeResolutionFailures,
      _attributeOpenXmlTypeResolutionFailures);

  public IReadOnlyList<ResolutionFailureRow> GetResolutionFailures()
    => _resolutionFailures.Select(x => new ResolutionFailureRow(x.Key, x.Value)).ToArray();

  private void TrackResolutionFailure(bool classContext, string rawTypeName, string resolvedTypeName, string reason)
  {
    if (classContext)
      _classOpenXmlTypeResolutionFailures++;
    else
      _attributeOpenXmlTypeResolutionFailures++;

    var context = classContext ? "ClassOpenXmlType" : "OpenXmlElement";
    var key = $"{context} | raw={rawTypeName} | resolved={resolvedTypeName} | reason={reason}";
    if (_resolutionFailures.TryGetValue(key, out var count))
      _resolutionFailures[key] = count + 1;
    else
      _resolutionFailures[key] = 1;
  }

  private bool IsOpenXmlElementAttribute(AttributeSyntax attr)
  {
    var name = attr.Name.ToString();
    return name == "OpenXmlElement" || name.EndsWith(".OpenXmlElement", StringComparison.Ordinal) ||
           name == "OpenXmlElementAttribute" || name.EndsWith(".OpenXmlElementAttribute", StringComparison.Ordinal);
  }

  private OpenXmlTypeRef? GetClassOpenXmlType(ClassDeclarationSyntax classNode)
  {
    var attr = classNode.AttributeLists.SelectMany(x => x.Attributes)
      .FirstOrDefault(a => a.Name.ToString().Contains("OpenXmlType", StringComparison.Ordinal));

    if (attr?.ArgumentList == null || attr.ArgumentList.Arguments.Count == 0)
      return null;

    return ResolveTypeOfToOpenXmlElement(attr.ArgumentList.Arguments[0].Expression, true);
  }

  private OpenXmlTypeRef? GetAttributeOpenXmlType(AttributeSyntax attr)
  {
    if (attr.ArgumentList == null || attr.ArgumentList.Arguments.Count == 0)
      return null;

    return ResolveTypeOfToOpenXmlElement(attr.ArgumentList.Arguments[0].Expression, false);
  }

  private OpenXmlTypeRef? ResolveTypeOfToOpenXmlElement(ExpressionSyntax expr, bool classContext)
  {
    if (expr is not TypeOfExpressionSyntax typeOfExpr)
    {
      TrackResolutionFailure(classContext, expr.ToString(), expr.ToString(), "NotTypeOfExpression");
      return null;
    }

    var rawTypeName = typeOfExpr.Type.ToString();
    var typeName = ResolveAlias(rawTypeName);
    var type = ResolveType(typeName);
    if (type == null || !typeof(OpenXmlElement).IsAssignableFrom(type))
    {
      TrackResolutionFailure(classContext, rawTypeName, typeName, type == null ? "TypeNotFound" : "NotOpenXmlElement");
      return null;
    }

    var localName = GetElementLocalName(type);
    var namespaceUri = GetElementNamespace(type);
    var schemaTypeLocalName = GetSchemaTypeLocalName(type, localName);
    return new OpenXmlTypeRef(type, namespaceUri, localName, schemaTypeLocalName, type.Name);
  }

  private static string? GetSchemaTypeLocalName(Type type, string elementLocalName)
  {
    if (!string.IsNullOrWhiteSpace(elementLocalName))
      return ToSchemaTypeNamePart(elementLocalName);

    return !string.IsNullOrWhiteSpace(type.Name) ? type.Name : null;
  }

  private static string ToSchemaTypeNamePart(string value)
  {
    if (string.IsNullOrWhiteSpace(value))
      return value;

    if (value.Length == 1)
      return value.ToUpperInvariant();

    return char.ToUpperInvariant(value[0]) + value[1..];
  }

  private static string GetElementLocalName(Type type)
  {
    if (TryCreateOpenXmlElement(type, out var element) && !string.IsNullOrWhiteSpace(element.LocalName))
      return element.LocalName;

    var schemaAttr = type.GetCustomAttributes(inherit: true)
      .FirstOrDefault(a => string.Equals(a.GetType().FullName, "DocumentFormat.OpenXml.SchemaAttrAttribute", StringComparison.Ordinal));

    if (schemaAttr != null)
    {
      var tagProp = schemaAttr.GetType().GetProperty("Tag", BindingFlags.Public | BindingFlags.Instance);
      if (tagProp?.GetValue(schemaAttr) is string tag && !string.IsNullOrWhiteSpace(tag))
      {
        var idx = tag.IndexOf(':');
        return idx >= 0 ? tag[(idx + 1)..] : tag;
      }
    }

    return ToLowerCamel(type.Name);
  }

  private static string GetElementNamespace(Type type)
  {
    if (TryCreateOpenXmlElement(type, out var element) && !string.IsNullOrWhiteSpace(element.NamespaceUri))
      return element.NamespaceUri;

    var schemaAttr = type.GetCustomAttributes(inherit: true)
      .FirstOrDefault(a => string.Equals(a.GetType().FullName, "DocumentFormat.OpenXml.SchemaAttrAttribute", StringComparison.Ordinal));

    if (schemaAttr != null)
    {
      var nsIdProp = schemaAttr.GetType().GetProperty("NamespaceId", BindingFlags.Public | BindingFlags.Instance);
      if (nsIdProp?.GetValue(schemaAttr) is byte nsId)
      {
        return nsId switch
        {
          23 => "http://schemas.openxmlformats.org/wordprocessingml/2006/main",
          24 => "urn:schemas-microsoft-com:office:word",
          26 => "http://schemas.openxmlformats.org/drawingml/2006/main",
          _ => string.Empty
        };
      }
    }

    if (type.Namespace?.Contains("Wordprocessing", StringComparison.Ordinal) == true)
      return "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    return string.Empty;
  }

  private static bool TryCreateOpenXmlElement(Type type, out OpenXmlElement element)
  {
    element = null!;
    if (type.IsAbstract)
      return false;

    try
    {
      if (Activator.CreateInstance(type) is OpenXmlElement created)
      {
        element = created;
        return true;
      }
    }
    catch
    {
    }

    return false;
  }

  private static string ToLowerCamel(string value)
  {
    if (string.IsNullOrEmpty(value))
      return value;
    if (value.Length == 1)
      return value.ToLowerInvariant();
    return char.ToLowerInvariant(value[0]) + value[1..];
  }

  private string ResolveAlias(string typeName)
  {
    var dot = typeName.IndexOf('.');
    if (dot <= 0)
      return typeName;

    var alias = typeName[..dot];
    if (_aliasMap.TryGetValue(alias, out var ns))
      return ns + "." + typeName[(dot + 1)..];

    return typeName;
  }

  private static Type? ResolveType(string fullName)
  {
    var type = Type.GetType(fullName, throwOnError: false, ignoreCase: false);
    if (type != null)
      return type;

    foreach (var asm in GetOpenXmlAssemblies())
    {
      type = asm.GetType(fullName, throwOnError: false, ignoreCase: false);
      if (type != null)
        return type;
    }

    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
    {
      type = asm.GetType(fullName, throwOnError: false, ignoreCase: false);
      if (type != null)
        return type;
    }

    return null;
  }

  private static IEnumerable<Assembly> GetOpenXmlAssemblies()
  {
    yield return typeof(OpenXmlElement).Assembly;

    var loaded = AppDomain.CurrentDomain.GetAssemblies();
    var additionalNames = new[]
    {
      "DocumentFormat.OpenXml",
      "DocumentFormat.OpenXml.Framework"
    };

    foreach (var name in additionalNames)
    {
      var existing = loaded.FirstOrDefault(a => string.Equals(a.GetName().Name, name, StringComparison.Ordinal));
      if (existing != null)
      {
        yield return existing;
        continue;
      }

      Assembly? loadedAssembly = null;
      try
      {
        loadedAssembly = Assembly.Load(new AssemblyName(name));
      }
      catch
      {
      }

      if (loadedAssembly != null)
        yield return loadedAssembly;
    }
  }
}

internal sealed class SchemaOrderProvider
{
  private readonly XmlSchemaSet _schemaSet;
  private readonly Dictionary<XmlQualifiedName, XmlSchemaElement> _elements;
  private readonly Dictionary<XmlQualifiedName, XmlSchemaGroup> _groups;
  private readonly Dictionary<XmlQualifiedName, XmlSchemaComplexType> _complexTypes;
  private readonly Dictionary<(string Ns, string Local), IReadOnlyDictionary<(string Ns, string Local), int>> _cache = new();
  public int LookupCount { get; private set; }
  public int CacheHitCount { get; private set; }
  public int SuccessfulLookupCount { get; private set; }

  public SchemaOrderProvider(IEnumerable<string> schemaPaths)
  {
    _schemaSet = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
    foreach (var schemaPath in schemaPaths)
      _schemaSet.Add(null, schemaPath);
    _schemaSet.Compile();

    _elements = new Dictionary<XmlQualifiedName, XmlSchemaElement>();
    _groups = new Dictionary<XmlQualifiedName, XmlSchemaGroup>();
    _complexTypes = new Dictionary<XmlQualifiedName, XmlSchemaComplexType>();

    foreach (XmlSchema schema in _schemaSet.Schemas())
    {
      foreach (XmlSchemaObject item in schema.Items)
      {
        if (item is XmlSchemaElement element && !element.QualifiedName.IsEmpty)
          _elements[element.QualifiedName] = element;
        else if (item is XmlSchemaGroup group && !group.QualifiedName.IsEmpty)
          _groups[group.QualifiedName] = group;
        else if (item is XmlSchemaComplexType complexType && !complexType.QualifiedName.IsEmpty)
          _complexTypes[complexType.QualifiedName] = complexType;
      }
    }
  }

  public bool TryGetOrder(string namespaceUri, string localName, string? schemaTypeLocalName, Type? parentOpenXmlType, out IReadOnlyDictionary<(string Ns, string Local), int> order)
  {
    LookupCount++;
    var key = (namespaceUri ?? string.Empty, schemaTypeLocalName ?? localName);
    if (_cache.TryGetValue(key, out order!))
    {
      CacheHitCount++;
      if (order.Count > 0)
        SuccessfulLookupCount++;
      return true;
    }

    var names = GetChildOrder(namespaceUri ?? string.Empty, localName, schemaTypeLocalName, parentOpenXmlType);
    if (names.Count == 0)
    {
      order = new Dictionary<(string Ns, string Local), int>();
      _cache[key] = order;
      return false;
    }

    var map = new Dictionary<(string Ns, string Local), int>();
    for (var i = 0; i < names.Count; i++)
    {
      var n = names[i];
      var mk = (n.Namespace ?? string.Empty, n.Name);
      if (!map.ContainsKey(mk))
        map[mk] = i;
    }

    order = map;
    _cache[key] = order;
    SuccessfulLookupCount++;
    return true;
  }

  private IReadOnlyList<XmlQualifiedName> GetChildOrder(string namespaceUri, string elementLocalName, string? schemaTypeLocalName, Type? parentOpenXmlType)
  {
    if (!string.IsNullOrWhiteSpace(schemaTypeLocalName))
    {
      var byType = GetChildOrderByTypeName(namespaceUri, schemaTypeLocalName);
      if (byType.Count > 0)
        return byType;
    }

    var byElement = GetChildOrderByElementName(new XmlQualifiedName(elementLocalName, namespaceUri));
    if (byElement.Count > 0)
      return byElement;

    return GetChildOrderFromChildElementInfo(parentOpenXmlType);
  }

  private static IReadOnlyList<XmlQualifiedName> GetChildOrderFromChildElementInfo(Type? parentOpenXmlType)
  {
    if (parentOpenXmlType == null)
      return Array.Empty<XmlQualifiedName>();

    var childInfos = parentOpenXmlType
      .GetCustomAttributes(inherit: true)
      .Where(a => string.Equals(a.GetType().FullName, "DocumentFormat.OpenXml.ChildElementInfoAttribute", StringComparison.Ordinal))
      .ToArray();

    if (childInfos.Length == 0)
      return Array.Empty<XmlQualifiedName>();

    var result = new List<XmlQualifiedName>(childInfos.Length);
    foreach (var attr in childInfos)
    {
      var elementTypeProperty = attr.GetType().GetProperty("ElementType", BindingFlags.Public | BindingFlags.Instance);
      if (elementTypeProperty?.GetValue(attr) is not Type childType)
        continue;

      var qName = GetTypeQualifiedName(childType);
      if (!qName.IsEmpty)
        result.Add(qName);
    }

    return result;
  }

  private static XmlQualifiedName GetTypeQualifiedName(Type type)
  {
    var schemaAttr = type.GetCustomAttributes(inherit: true)
      .FirstOrDefault(a => string.Equals(a.GetType().FullName, "DocumentFormat.OpenXml.SchemaAttrAttribute", StringComparison.Ordinal));

    if (schemaAttr != null)
    {
      var tagProp = schemaAttr.GetType().GetProperty("Tag", BindingFlags.Public | BindingFlags.Instance);
      if (tagProp?.GetValue(schemaAttr) is string tag && !string.IsNullOrWhiteSpace(tag))
      {
        var idx = tag.IndexOf(':');
        var localName = idx >= 0 ? tag[(idx + 1)..] : tag;
        var namespaceUri = GetSchemaNamespace(type, schemaAttr);
        if (!string.IsNullOrWhiteSpace(localName))
          return new XmlQualifiedName(localName, namespaceUri ?? string.Empty);
      }
    }

    if (TryCreateOpenXmlElement(type, out var instance) && !string.IsNullOrWhiteSpace(instance.LocalName))
      return new XmlQualifiedName(instance.LocalName, instance.NamespaceUri ?? string.Empty);

    return XmlQualifiedName.Empty;
  }

  private static string GetSchemaNamespace(Type type, object schemaAttr)
  {
    var nsIdProp = schemaAttr.GetType().GetProperty("NamespaceId", BindingFlags.Public | BindingFlags.Instance);
    if (nsIdProp?.GetValue(schemaAttr) is byte nsId)
    {
      return nsId switch
      {
        23 => "http://schemas.openxmlformats.org/wordprocessingml/2006/main",
        24 => "urn:schemas-microsoft-com:office:word",
        26 => "http://schemas.openxmlformats.org/drawingml/2006/main",
        27 => "urn:schemas-microsoft-com:vml",
        _ => string.Empty
      };
    }

    if (type.Namespace?.Contains("Vml", StringComparison.Ordinal) == true)
      return "urn:schemas-microsoft-com:vml";
    return string.Empty;
  }

  private static bool TryCreateOpenXmlElement(Type type, out OpenXmlElement element)
  {
    element = null!;
    if (type.IsAbstract)
      return false;

    try
    {
      if (Activator.CreateInstance(type) is OpenXmlElement created)
      {
        element = created;
        return true;
      }
    }
    catch
    {
    }

    return false;
  }

  private IReadOnlyList<XmlQualifiedName> GetChildOrderByTypeName(string namespaceUri, string schemaTypeLocalName)
  {
    var typeQName = new XmlQualifiedName("CT_" + schemaTypeLocalName, namespaceUri);
    if (!_complexTypes.TryGetValue(typeQName, out var complexType) || complexType.ContentTypeParticle == null)
      return Array.Empty<XmlQualifiedName>();

    var result = new List<XmlQualifiedName>();
    VisitParticle(complexType.ContentTypeParticle, result);
    return result;
  }

  private IReadOnlyList<XmlQualifiedName> GetChildOrderByElementName(XmlQualifiedName elementName)
  {
    var result = new List<XmlQualifiedName>();

    if (!_elements.TryGetValue(elementName, out var element))
      return result;

    if (element.ElementSchemaType is not XmlSchemaComplexType ct)
      return result;

    VisitParticle(ct.ContentTypeParticle, result);
    return result;
  }

  private void VisitParticle(XmlSchemaParticle particle, List<XmlQualifiedName> acc)
  {
    switch (particle)
    {
      case XmlSchemaElement e:
        if (!e.QualifiedName.IsEmpty)
          acc.Add(e.QualifiedName);
        break;

      case XmlSchemaSequence sequence:
        foreach (XmlSchemaObject item in sequence.Items)
          if (item is XmlSchemaParticle p)
            VisitParticle(p, acc);
        break;

      case XmlSchemaChoice choice:
        foreach (XmlSchemaObject item in choice.Items)
          if (item is XmlSchemaParticle p)
            VisitParticle(p, acc);
        break;

      case XmlSchemaAll all:
        foreach (XmlSchemaObject item in all.Items)
          if (item is XmlSchemaParticle p)
            VisitParticle(p, acc);
        break;

      case XmlSchemaGroupRef groupRef:
        if (_groups.TryGetValue(groupRef.RefName, out var group) && group.Particle != null)
          VisitParticle(group.Particle, acc);
        break;
    }
  }
}
