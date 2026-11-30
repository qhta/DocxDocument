using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DocumentModel.InOpenXml.Generators;

[Generator]

/// <summary>
/// Generates model type metadata used to populate the runtime model type registry.
/// </summary>
public sealed class ModelTypeInfoGenerator: IIncrementalGenerator
{
  /// <summary>
  /// Configures the incremental source generation pipeline.
  /// </summary>
  /// <param name="context">The source generator initialization context.</param>
  public void Initialize(IncrementalGeneratorInitializationContext context)
  {
    var classSymbols = context.SyntaxProvider.CreateSyntaxProvider(
      static (node, _) => node is ClassDeclarationSyntax,
      static
        (ctx, _) =>
        ctx.SemanticModel.GetDeclaredSymbol((ClassDeclarationSyntax)ctx.Node) as
          INamedTypeSymbol).Where(static symbol => symbol is not null)!;
    context.RegisterSourceOutput(classSymbols.Collect(),
      static (sourceContext, symbols) => Emit(sourceContext, symbols));
  }

  /// <summary>
  /// Emits the generated registrar source file for all discovered model types.
  /// </summary>
  /// <param name="context">The source production context used to add generated sources.</param>
  /// <param name="symbols">The collected candidate type symbols.</param>
  private static void Emit
    (SourceProductionContext context, IReadOnlyList<INamedTypeSymbol?> symbols)
  {
    var uniqueSymbols = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
    foreach (var symbol in symbols)
    {
      if (symbol is not null)
        uniqueSymbols.Add(symbol);
    }
    var documentModelToOpenXmlMappings = GetDocumentModelToOpenXmlMappings(uniqueSymbols);
    var source = new StringBuilder();
    source.AppendLine("#nullable enable");
    source.AppendLine("using System.Collections.Generic;");
    source.AppendLine("using System.Reflection;");
    source.AppendLine("using System.Runtime.CompilerServices;");
    source.AppendLine();
    source.AppendLine("namespace DocumentModel.Generated;");
    source.AppendLine();
    source.AppendLine("internal static class GeneratedModelTypeInfoRegistrar");
    source.AppendLine("{");
    source.AppendLine("  [ModuleInitializer]");
    source.AppendLine("  internal static void Register()");
    source.AppendLine("  {");
    foreach (var typeSymbol in uniqueSymbols.OrderBy(item => item.ToDisplayString()))
    {
      if (!CanGenerateFor(typeSymbol))
        continue;

      var propertyInfos = GetModelPropertyInfos(typeSymbol).ToArray();
      var hasProperties = propertyInfos.Any(p => p.IsDataMember);
      var (xmlRootName, xmlRootNamespace) = GetTypeXmlRootInfo(typeSymbol);
      var loadMethodName = GetTypeLoadMethodName(typeSymbol);
      var updateMethodName = GetTypeUpdateMethodName(typeSymbol);
      var hasDirectAccess =
        GetTypeAttributeEnabled(typeSymbol, "DocumentModel.DirectAccessAttribute");
      var isLazyLoad = GetTypeAttributeEnabled(typeSymbol, "DocumentModel.LazyLoadAttribute");
      var isDataContract =
        HasAttribute(typeSymbol, "System.Runtime.Serialization.DataContractAttribute");
      var (openXmlItemAttributeCount, openXmlItemTypeName) = GetTypeOpenXmlItemInfo(typeSymbol);
      var openXmlTypeName = GetTypeOpenXmlTypeName(typeSymbol);
      var knownTypeTypeNames = GetTypeKnownTypeNames(typeSymbol);
      var collectionInterfaces = typeSymbol.AllInterfaces.Where(i =>
          i.OriginalDefinition.ToDisplayString() == "System.Collections.Generic.ICollection<T>")
        .ToArray();
      var modelItemType = collectionInterfaces.FirstOrDefault()?.TypeArguments[0];
      var modelItemTypeInitialized = collectionInterfaces.Length <= 1 &&
                                     (modelItemType == null || CanReferenceType(modelItemType));
      var modelItemTypeName = modelItemTypeInitialized
        ? modelItemType?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)
        : null;
      var hasTypeLevelMetadata = hasDirectAccess || isLazyLoad || isDataContract ||
                                 !string.IsNullOrEmpty(xmlRootName) ||
                                 !string.IsNullOrEmpty(xmlRootNamespace) ||
                                 !string.IsNullOrEmpty(loadMethodName) ||
                                 !string.IsNullOrEmpty(updateMethodName) ||
                                 knownTypeTypeNames.Length > 0 ||
                                 openXmlItemAttributeCount > 0 ||
                                 !string.IsNullOrEmpty(openXmlItemTypeName) ||
                                 !string.IsNullOrEmpty(openXmlTypeName) ||
                                 modelItemType != null;
      if (propertyInfos.Length == 0 && !hasTypeLevelMetadata)
        continue;

      var fullyQualifiedTypeName =
        typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      source.AppendLine(
        $"    RegisterForType(typeof({fullyQualifiedTypeName}), {ToNullableStringLiteral(xmlRootName)}, {ToNullableStringLiteral(xmlRootNamespace)}, {ToNullableStringLiteral(loadMethodName)}, {ToNullableStringLiteral(updateMethodName)}, {ToLowerInvariant(hasDirectAccess)}, {ToLowerInvariant(isLazyLoad)}, {ToLowerInvariant(hasProperties)}, {ToStringArrayLiteral(knownTypeTypeNames)}, {openXmlItemAttributeCount}, {ToTypeOfLiteral(openXmlItemTypeName)}, {ToTypeOfLiteral(openXmlTypeName)}, {ToTypeOfLiteral(modelItemTypeName)}, {ToLowerInvariant(modelItemTypeInitialized)}, {ToLowerInvariant(isDataContract)}, new Dictionary<string, GeneratedPropertyFeatures>(System.StringComparer.Ordinal)");
      source.AppendLine("    {");
      foreach (var propertyInfo in propertyInfos)
      {
        source.AppendLine(
          $"      [\"{Escape(propertyInfo.Name)}\"] = new GeneratedPropertyFeatures");
        source.AppendLine("      {");
        if (propertyInfo.IsNotMapped)
          source.AppendLine("        IsNotMapped = true,");
        if (propertyInfo.IsOpenXmlNotMapped)
          source.AppendLine("        IsOpenXmlNotMapped = true,");
        if (propertyInfo.IsSerializable)
          source.AppendLine(
            $"        IsSerializable = {ToLowerInvariant(propertyInfo.IsSerializable)},");
        if (propertyInfo.IsDataMember)
          source.AppendLine(
            $"        IsDataMember = {ToLowerInvariant(propertyInfo.IsDataMember)},");
        if (propertyInfo.IsXmlAttribute)
          source.AppendLine(
            $"        IsXmlAttribute = {ToLowerInvariant(propertyInfo.IsXmlAttribute)},");
        source.AppendLine(
          $"        IsXmlElement = {ToLowerInvariant(propertyInfo.IsXmlElement)},");
        if (propertyInfo.IsXmlIgnore)
          source.AppendLine(
            $"        IsXmlIgnore = {ToLowerInvariant(propertyInfo.IsXmlIgnore)},");
        if (propertyInfo.IsXmlArray)
          source.AppendLine(
            $"        IsXmlArray = {ToLowerInvariant(propertyInfo.IsXmlArray)},");
        if (propertyInfo.IsContentProperty)
          source.AppendLine(
            $"        IsContentProperty = {ToLowerInvariant(propertyInfo.IsContentProperty)},");
        if (propertyInfo.OpenXmlPropertyName != null)
          source.AppendLine(
            $"        OpenXmlPropertyName = {ToNullableStringLiteral(propertyInfo.OpenXmlPropertyName)},");
        if (propertyInfo.OpenXmlPropertyDirectAccess)
          source.AppendLine(
            $"        OpenXmlPropertyDirectAccess = {ToLowerInvariant(propertyInfo.OpenXmlPropertyDirectAccess)},");
        if (propertyInfo.OpenXmlAttributeName != null)
          source.AppendLine(
            $"        OpenXmlAttributeName = {ToNullableStringLiteral(propertyInfo.OpenXmlAttributeName)},");
        if (propertyInfo.OpenXmlAttributeDirectAccess)
          source.AppendLine(
            $"        OpenXmlAttributeDirectAccess = {ToLowerInvariant(propertyInfo.OpenXmlAttributeDirectAccess)},");
        if (propertyInfo.OpenXmlAttributeTypeName != null)
          source.AppendLine(
            $"        OpenXmlAttributeTypeName = {ToNullableStringLiteral(propertyInfo.OpenXmlAttributeTypeName)},");
        if (propertyInfo.DefaultValueLiteral != null)
          source.AppendLine($"        DefaultValue = {propertyInfo.DefaultValueLiteral},");
        if (propertyInfo.OpenXmlElementTypeNames.Length > 0)
          source.AppendLine(
            $"        OpenXmlElementTypeNames = {ToStringArrayLiteral(propertyInfo.OpenXmlElementTypeNames)},");
        if (propertyInfo.OpenXmlElementOrder.HasValue)
          source.AppendLine(
            $"        OpenXmlElementOrder = {ToNullableIntLiteral(propertyInfo.OpenXmlElementOrder)},");
        if (propertyInfo.OpenXmlElementCollectionTypeName != null)
          source.AppendLine(
            $"        OpenXmlElementCollectionTypeName = {ToNullableStringLiteral(propertyInfo.OpenXmlElementCollectionTypeName)},");
        if (propertyInfo.OpenXmlItemTypeName != null)
          source.AppendLine(
            $"        OpenXmlItemTypeName = {ToNullableStringLiteral(propertyInfo.OpenXmlItemTypeName)},");
        if (propertyInfo.XmlName != null)
          source.AppendLine(
            $"        XmlName = {ToNullableStringLiteral(propertyInfo.XmlName)},");
        if (propertyInfo.MeasureUnitValue.HasValue)
          source.AppendLine(
            $"        MeasureUnitValue = {ToNullableIntLiteral(propertyInfo.MeasureUnitValue)},");
        if (propertyInfo.LoadMethodName != null)
          source.AppendLine(
            $"        LoadMethodName = {ToNullableStringLiteral(propertyInfo.LoadMethodName)},");
        if (propertyInfo.UpdateMethodName != null)
          source.AppendLine(
            $"        UpdateMethodName = {ToNullableStringLiteral(propertyInfo.UpdateMethodName)}");
        source.AppendLine("      },");
      }
      source.AppendLine("    });");
    }
    source.AppendLine("  }");
    source.AppendLine();
    source.AppendLine(
      "  private static void RegisterForType(global::System.Type modelType, string? xmlRootName, string? xmlRootNamespace, string? loadMethodName, string? updateMethodName, bool hasDirectAccess, bool isLazyLoad, bool hasProperties, string[] knownTypeTypeNames, int openXmlItemAttributeCount, global::System.Type? openXmlItemType, global::System.Type? openXmlType, global::System.Type? modelItemType, bool modelItemTypeInitialized, bool isDataContract, Dictionary<string, GeneratedPropertyFeatures> featuresByName)");
    source.AppendLine("  {");
    source.AppendLine(
      "    var reflectionProperties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);");
    source.AppendLine(
      "    var modelProperties = new List<global::DocumentModel.ModelPropertyInfo>(reflectionProperties.Length);");
    source.AppendLine("    foreach (var reflectionProperty in reflectionProperties)");
    source.AppendLine("    {");
    source.AppendLine("      if (reflectionProperty.GetIndexParameters().Length > 0)");
    source.AppendLine("        continue;");
    source.AppendLine(
      "      if (!featuresByName.TryGetValue(reflectionProperty.Name, out var features))");
    source.AppendLine("        continue;");
    source.AppendLine(
      "      if ((!reflectionProperty.CanWrite || reflectionProperty.SetMethod == null || !reflectionProperty.SetMethod.IsPublic) && !features.IsContentProperty)");
    source.AppendLine("        continue;");
    source.AppendLine(
      "      var modelPropertyInfo = new global::DocumentModel.ModelPropertyInfo(reflectionProperty);");
    source.AppendLine("      {");
    source.AppendLine("        modelPropertyInfo.IsSerializable = features.IsSerializable;");
    source.AppendLine("        modelPropertyInfo.IsDataMember = features.IsDataMember;");
    source.AppendLine("        modelPropertyInfo.IsXmlAttribute = features.IsXmlAttribute;");
    source.AppendLine("        modelPropertyInfo.IsXmlElement = features.IsXmlElement;");
    source.AppendLine("        modelPropertyInfo.IsXmlIgnore = features.IsXmlIgnore;");
    source.AppendLine("        modelPropertyInfo.IsXmlArray = features.IsXmlArray;");
    source.AppendLine(
      "        modelPropertyInfo.IsContentProperty = features.IsContentProperty;");
    source.AppendLine("        modelPropertyInfo.IsNotMapped = features.IsNotMapped;");
    source.AppendLine(
      "        modelPropertyInfo.IsOpenXmlNotMapped = features.IsOpenXmlNotMapped;");
    source.AppendLine(
      "        modelPropertyInfo.OpenXmlPropertyName = features.OpenXmlPropertyName;");
    source.AppendLine(
      "        modelPropertyInfo.OpenXmlPropertyDirectAccess = features.OpenXmlPropertyDirectAccess;");
    source.AppendLine(
      "        modelPropertyInfo.OpenXmlAttributeName = features.OpenXmlAttributeName;");
    source.AppendLine(
      "        modelPropertyInfo.OpenXmlAttributeDirectAccess = features.OpenXmlAttributeDirectAccess;");
    source.AppendLine("        if (features.OpenXmlAttributeTypeName != null)");
    source.AppendLine("        {");
    source.AppendLine(
      "          var openXmlAttributeTypeName = features.OpenXmlAttributeTypeName.StartsWith(\"global::\", global::System.StringComparison.Ordinal) ? features.OpenXmlAttributeTypeName.Substring(8) : features.OpenXmlAttributeTypeName;");
    source.AppendLine(
      "          modelPropertyInfo.OpenXmlAttributeType = ResolveType(openXmlAttributeTypeName, modelType);");
    source.AppendLine("        }");
    source.AppendLine("        modelPropertyInfo.DefaultValue = features.DefaultValue;");
    source.AppendLine("        if (features.OpenXmlElementTypeNames.Length > 0)");
    source.AppendLine("        {");
    source.AppendLine(
      "          var resolvedElementTypes = new global::System.Collections.Generic.List<global::System.Type>(features.OpenXmlElementTypeNames.Length);");
    source.AppendLine(
      "          foreach (var openXmlElementTypeName in features.OpenXmlElementTypeNames)");
    source.AppendLine("          {");
    source.AppendLine(
      "            var normalizedOpenXmlElementTypeName = openXmlElementTypeName.StartsWith(\"global::\", global::System.StringComparison.Ordinal) ? openXmlElementTypeName.Substring(8) : openXmlElementTypeName;");
    source.AppendLine(
      "            var resolvedElementType = ResolveType(normalizedOpenXmlElementTypeName, modelType);");
    source.AppendLine("            if (resolvedElementType != null)");
    source.AppendLine("              resolvedElementTypes.Add(resolvedElementType);");
    source.AppendLine("          }");
    source.AppendLine("          if (resolvedElementTypes.Count > 0)");
    source.AppendLine(
      "            modelPropertyInfo.OpenXmlElementTypes = resolvedElementTypes.ToArray();");
    source.AppendLine("        }");
    source.AppendLine(
      "        modelPropertyInfo.OpenXmlElementOrder = features.OpenXmlElementOrder;");
    source.AppendLine("        if (features.OpenXmlElementCollectionTypeName != null)");
    source.AppendLine("        {");
    source.AppendLine(
      "          var openXmlElementCollectionTypeName = features.OpenXmlElementCollectionTypeName.StartsWith(\"global::\", global::System.StringComparison.Ordinal) ? features.OpenXmlElementCollectionTypeName.Substring(8) : features.OpenXmlElementCollectionTypeName;");
    source.AppendLine(
      "          modelPropertyInfo.OpenXmlElementCollectionType = ResolveType(openXmlElementCollectionTypeName, modelType);");
    source.AppendLine("        }");
    source.AppendLine("        if (features.OpenXmlItemTypeName != null)");
    source.AppendLine("        {");
    source.AppendLine(
      "          var openXmlItemTypeName = features.OpenXmlItemTypeName.StartsWith(\"global::\", global::System.StringComparison.Ordinal) ? features.OpenXmlItemTypeName.Substring(8) : features.OpenXmlItemTypeName;");
    source.AppendLine(
      "          modelPropertyInfo.OpenXmlItemType = ResolveType(openXmlItemTypeName, modelType);");
    source.AppendLine("        }");
    source.AppendLine("        modelPropertyInfo.XmlName = features.XmlName;");
    source.AppendLine("        modelPropertyInfo.SortOrder = features.SortOrder;");
    source.AppendLine("        if (features.MeasureUnitValue.HasValue)");
    source.AppendLine(
      "          modelPropertyInfo.MeasureUnit = (global::DocumentModel.MeasureUnit)features.MeasureUnitValue.Value;");
    source.AppendLine("        if (features.LoadMethodName != null)");
    source.AppendLine("        {");
    source.AppendLine(
      "          modelPropertyInfo.LoadMethod = modelType.GetMethod(features.LoadMethodName,");
    source.AppendLine(
      "            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);");
    source.AppendLine("        }");
    source.AppendLine("        if (features.UpdateMethodName != null)");
    source.AppendLine("        {");
    source.AppendLine(
      "          modelPropertyInfo.UpdateMethod = modelType.GetMethod(features.UpdateMethodName,");
    source.AppendLine(
      "            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);");
    source.AppendLine("        }");
    source.AppendLine("        modelProperties.Add(modelPropertyInfo);");
    source.AppendLine("      }");
    source.AppendLine("    }");
    source.AppendLine();
    source.AppendLine(
      "    var knownTypes = new global::System.Collections.Generic.List<global::System.Type>(knownTypeTypeNames.Length);");
    source.AppendLine("    foreach (var knownTypeTypeName in knownTypeTypeNames)");
    source.AppendLine("    {");
    source.AppendLine(
      "      var normalizedKnownTypeName = knownTypeTypeName.StartsWith(\"global::\", global::System.StringComparison.Ordinal) ? knownTypeTypeName.Substring(8) : knownTypeTypeName;");
    source.AppendLine("      var knownType = ResolveType(normalizedKnownTypeName, modelType);");
    source.AppendLine("      if (knownType != null)");
    source.AppendLine("        knownTypes.Add(knownType);");
    source.AppendLine("    }");
    source.AppendLine(
      "    global::DocumentModel.ModelTypeRegistry.Register(modelType, modelProperties.ToArray(), xmlRootName, xmlRootNamespace, loadMethodName, updateMethodName, hasDirectAccess, isLazyLoad, hasProperties, knownTypes.ToArray(), openXmlItemAttributeCount, openXmlItemType, openXmlType, modelItemType, modelItemTypeInitialized, isDataContract);");
    source.AppendLine("  }");
    source.AppendLine();
    source.AppendLine(
      "  private static global::System.Type? ResolveType(string typeName, global::System.Type modelType)");
    source.AppendLine("  {");
    source.AppendLine(
      "    var resolved = global::System.Type.GetType(typeName, throwOnError: false);");
    source.AppendLine("    if (resolved != null)");
    source.AppendLine("      return resolved;");
    source.AppendLine();
    source.AppendLine(
      "    foreach (var assembly in global::System.AppDomain.CurrentDomain.GetAssemblies())");
    source.AppendLine("    {");
    source.AppendLine(
      "      resolved = assembly.GetType(typeName, throwOnError: false, ignoreCase: false);");
    source.AppendLine("      if (resolved != null)");
    source.AppendLine("        return resolved;");
    source.AppendLine("    }");
    source.AppendLine();
    source.AppendLine(
      "    foreach (var assemblyName in modelType.Assembly.GetReferencedAssemblies())");
    source.AppendLine("    {");
    source.AppendLine("      try");
    source.AppendLine("      {");
    source.AppendLine(
      "        var assembly = global::System.Reflection.Assembly.Load(assemblyName);");
    source.AppendLine(
      "        resolved = assembly.GetType(typeName, throwOnError: false, ignoreCase: false);");
    source.AppendLine("        if (resolved != null)");
    source.AppendLine("          return resolved;");
    source.AppendLine("      }");
    source.AppendLine("      catch");
    source.AppendLine("      {");
    source.AppendLine("      }");
    source.AppendLine("    }");
    source.AppendLine();
    source.AppendLine("    return null;");
    source.AppendLine("  }");
    source.AppendLine();
    source.AppendLine("  private sealed class GeneratedPropertyFeatures");
    source.AppendLine("  {");
    source.AppendLine("    public bool IsSerializable { get; init; }");
    source.AppendLine("    public bool IsDataMember { get; init; }");
    source.AppendLine("    public bool IsXmlAttribute { get; init; }");
    source.AppendLine("    public bool IsXmlElement { get; init; }");
    source.AppendLine("    public bool IsXmlIgnore { get; init; }");
    source.AppendLine("    public bool IsXmlArray { get; init; }");
    source.AppendLine("    public bool IsContentProperty { get; init; }");
    source.AppendLine("    public bool IsNotMapped { get; init; }");
    source.AppendLine("    public bool IsOpenXmlNotMapped { get; init; }");
    source.AppendLine("    public string? OpenXmlPropertyName { get; init; }");
    source.AppendLine("    public bool OpenXmlPropertyDirectAccess { get; init; }");
    source.AppendLine("    public string? OpenXmlAttributeName { get; init; }");
    source.AppendLine("    public bool OpenXmlAttributeDirectAccess { get; init; }");
    source.AppendLine("    public string? OpenXmlAttributeTypeName { get; init; }");
    source.AppendLine("    public object? DefaultValue { get; init; }");
    source.AppendLine(
      "    public string[] OpenXmlElementTypeNames { get; init; } = global::System.Array.Empty<string>();");
    source.AppendLine("    public int? OpenXmlElementOrder { get; init; }");
    source.AppendLine("    public string? OpenXmlElementCollectionTypeName { get; init; }");
    source.AppendLine("    public string? OpenXmlItemTypeName { get; init; }");
    source.AppendLine("    public string? XmlName { get; init; }");
    source.AppendLine("    public int? SortOrder { get; init; }");
    source.AppendLine("    public int? MeasureUnitValue { get; init; }");
    source.AppendLine("    public string? LoadMethodName { get; init; }");
    source.AppendLine("    public string? UpdateMethodName { get; init; }");
    source.AppendLine("  }");
    source.AppendLine("}");
    context.AddSource("GeneratedModelTypeInfoRegistrar.g.cs", source.ToString());
    context.AddSource("DocumentModel2OpenXmlMapping.g.cs",
      BuildDocumentModelToOpenXmlMappingSource(documentModelToOpenXmlMappings));
  }

  private static List<(string ModelType, string OpenXmlType)> GetDocumentModelToOpenXmlMappings
    (IEnumerable<INamedTypeSymbol> symbols)
  {
    var mappings = new HashSet<(string ModelType, string OpenXmlType)>();
    foreach (var typeSymbol in symbols)
    {
      foreach (var attribute in typeSymbol.GetAttributes())
      {
        if (!IsAttributeMatch(attribute, "DocumentModel.OpenXmlTypeAttribute"))
          continue;
        if (attribute.ConstructorArguments.Length == 0)
          continue;
        if (attribute.ConstructorArguments[0].Value is not ITypeSymbol openXmlTypeSymbol)
          continue;

        var modelType = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        var openXmlType =
          openXmlTypeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        mappings.Add((modelType, openXmlType));
      }
    }
    return mappings.OrderBy(item => item.ModelType).ThenBy(item => item.OpenXmlType).ToList();
  }

  private static string BuildDocumentModelToOpenXmlMappingSource
    (IEnumerable<(string ModelType, string OpenXmlType)> mappings)
  {
    var source = new StringBuilder();
    source.AppendLine("#nullable enable");
    source.AppendLine("using System.Collections.Generic;");
    source.AppendLine("using System.IO;");
    source.AppendLine("using System.Text;");
    source.AppendLine();
    source.AppendLine("namespace DocumentModel.Generated;");
    source.AppendLine();
    source.AppendLine("internal static class DocumentModel2OpenXmlMapping");
    source.AppendLine("{");
    source.AppendLine(
      "  internal static IReadOnlyList<(string DocumentModelType, string OpenXmlType)> Items { get; } =");
    source.AppendLine("    new (string DocumentModelType, string OpenXmlType)[]");
    source.AppendLine("    {");
    foreach (var (modelType, openXmlType) in mappings)
      source.AppendLine($"      (\"{Escape(modelType)}\", \"{Escape(openXmlType)}\"),");
    source.AppendLine("    };");
    source.AppendLine();
    source.AppendLine("  internal static void WriteCsv(string filePath)");
    source.AppendLine("  {");
    source.AppendLine(
      "    using var writer = new StreamWriter(filePath, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));");
    source.AppendLine("    writer.WriteLine(\"DocumentModelType,OpenXmlType\");");
    source.AppendLine("    foreach (var item in Items)");
    source.AppendLine("    {");
    source.AppendLine("      writer.Write('\"' + EscapeCsv(item.DocumentModelType) + '\"');");
    source.AppendLine("      writer.Write(',');");
    source.AppendLine("      writer.Write('\"' + EscapeCsv(item.OpenXmlType) + '\"');");
    source.AppendLine("      writer.WriteLine();");
    source.AppendLine("    }");
    source.AppendLine("  }");
    source.AppendLine();
    source.AppendLine(
      "  private static string EscapeCsv(string value) => value.Replace(((char)34).ToString(), new string((char)34, 2));");
    source.AppendLine("}");
    return source.ToString();
  }

  /// <summary>
  /// Creates generated property metadata entries for a model type.
  /// </summary>
  /// <param name="typeSymbol">The model type symbol to inspect.</param>
  /// <returns>A sequence of generated property metadata entries.</returns>
  internal static IEnumerable<GeneratedModelPropertyInfo> GetModelPropertyInfos
    (INamedTypeSymbol typeSymbol)
  {
    var contentPropertyName = GetContentPropertyName(typeSymbol);
    foreach (var property in GetPublicInstanceProperties(typeSymbol))
    {
      if (property.IsStatic)
        continue;
      if (property.IsIndexer)
        continue;

      var isContentProperty =
        contentPropertyName is not null && property.Name == contentPropertyName;
      if ((property.SetMethod is null ||
           property.SetMethod.DeclaredAccessibility != Accessibility.Public) &&
          !isContentProperty)
        continue;

      var generated = new GeneratedModelPropertyInfo
      {
        Name = property.Name,
        Symbol = property
      };
      generated.IsDataMember = HasPropertyAttribute(property,
        "System.Runtime.Serialization.DataMemberAttribute");
      generated.IsNotMapped = HasInheritedPropertyAttribute(property,
        "System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute");
      generated.IsOpenXmlNotMapped =
        HasInheritedPropertyAttribute(property, "DocumentModel.OpenXmlNotMappedAttribute");
      generated.IsXmlIgnore =
        HasPropertyAttribute(property, "System.Xml.Serialization.XmlIgnoreAttribute");
      var (openXmlPropertyName, openXmlPropertyDirectAccess) = GetOpenXmlPropertyInfo(property);
      generated.OpenXmlPropertyName = openXmlPropertyName;
      generated.OpenXmlPropertyDirectAccess = openXmlPropertyDirectAccess;
      var (openXmlAttributeName, openXmlAttributeDirectAccess, openXmlAttributeTypeName) =
        GetOpenXmlAttributeInfo(property);
      generated.OpenXmlAttributeName = openXmlAttributeName;
      generated.OpenXmlAttributeDirectAccess = openXmlAttributeDirectAccess;
      generated.OpenXmlAttributeTypeName = openXmlAttributeTypeName;
      generated.DefaultValueLiteral = GetDefaultValueLiteral(property);
      generated.OpenXmlElementTypeNames = GetOpenXmlElementTypeNames(property);
      generated.OpenXmlElementOrder = GetOpenXmlElementOrder(property);
      generated.OpenXmlElementCollectionTypeName =
        GetOpenXmlElementCollectionTypeName(property);
      generated.OpenXmlItemTypeName = GetOpenXmlItemTypeName(property);
      generated.LoadMethodName = GetLoadMethodName(property);
      generated.UpdateMethodName = GetUpdateMethodName(property);
      var isSerializable =
        IsSerializableProperty(property, generated.IsXmlIgnore, generated.IsDataMember);
      if (contentPropertyName is not null && property.Name == contentPropertyName)
      {
        generated.IsContentProperty = true;
        isSerializable = true;
      }
      generated.IsSerializable = isSerializable;
      if (generated.IsSerializable && !generated.IsXmlIgnore && !generated.IsContentProperty)
      {
        generated.MeasureUnitValue = GetMeasureUnitValue(property);
        if (TryGetXmlAttributeName(property, out var xmlAttributeName))
        {
          generated.IsXmlAttribute = true;
          generated.XmlName = xmlAttributeName;
        }
        else if (TryGetXmlElementName(property, out var xmlElementName))
        {
          generated.IsXmlElement = true;
          generated.XmlName = xmlElementName;
        }
        else if (TryGetXmlArrayName(property, out var xmlArrayName))
        {
          generated.IsXmlArray = true;
          generated.XmlName = xmlArrayName;
        }
        else if (IsSimpleType(property.Type))
        {
          generated.IsXmlAttribute = true;
        }
        else
        {
          generated.IsXmlElement = true;
        }
      }
      yield return generated;
    }
  }

  /// <summary>
  /// Enumerates public instance properties declared on a type and its base types.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to inspect.</param>
  /// <returns>A sequence of unique public instance properties.</returns>
  private static IEnumerable<IPropertySymbol> GetPublicInstanceProperties
    (INamedTypeSymbol typeSymbol)
  {
    var seenNames = new HashSet<string>(System.StringComparer.Ordinal);
    var current = typeSymbol;
    while (current is not null)
    {
      foreach (var property in current.GetMembers().OfType<IPropertySymbol>())
      {
        if (property.IsStatic)
          continue;
        if (property.DeclaredAccessibility != Accessibility.Public)
          continue;
        if (property.IsIndexer)
          continue;

        if (seenNames.Add(property.Name))
          yield return property;
      }
      current = current.BaseType;
    }
  }

  /// <summary>
  /// Determines whether source can be generated for a type symbol.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to evaluate.</param>
  /// <returns><see langword="true"/> when generation is allowed; otherwise, <see langword="false"/>.</returns>
  private static bool CanGenerateFor(INamedTypeSymbol typeSymbol)
  {
    if (typeSymbol.TypeKind != TypeKind.Class)
      return false;
    if (typeSymbol.IsAnonymousType)
      return false;
    if (typeSymbol.IsGenericType)
      return false;
    if (!IsTypeAccessible(typeSymbol))
      return false;

    var containingType = typeSymbol.ContainingType;
    while (containingType is not null)
    {
      if (containingType.IsGenericType)
        return false;

      containingType = containingType.ContainingType;
    }
    return true;
  }

  /// <summary>
  /// Determines whether a type and all containing types are accessible for generation.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to evaluate.</param>
  /// <returns><see langword="true"/> when the type is public or internal in its full containment chain; otherwise, <see langword="false"/>.</returns>
  private static bool IsTypeAccessible(INamedTypeSymbol typeSymbol)
  {
    bool IsAllowed(Accessibility a) => a == Accessibility.Public || a == Accessibility.Internal;
    if (!IsAllowed(typeSymbol.DeclaredAccessibility))
      return false;

    var containingType = typeSymbol.ContainingType;
    while (containingType is not null)
    {
      if (!IsAllowed(containingType.DeclaredAccessibility))
        return false;

      containingType = containingType.ContainingType;
    }
    return true;
  }

  private static bool CanReferenceType(ITypeSymbol type)
  {
    if (type is IArrayTypeSymbol arrayType)
      return CanReferenceType(arrayType.ElementType);
    if (type is not INamedTypeSymbol namedType || !IsTypeAccessible(namedType))
      return false;

    return namedType.TypeArguments.All(CanReferenceType) && (namedType.ContainingType == null ||
                                                             CanReferenceType(namedType
                                                               .ContainingType));
  }

  /// <summary>
  /// Determines whether a property should be treated as serializable model content.
  /// </summary>
  /// <param name="property">The property to evaluate.</param>
  /// <param name="hasXmlIgnore">Whether the property has an XML ignore attribute.</param>
  /// <param name="hasDataMember">Whether the property has a data member attribute.</param>
  /// <returns><see langword="true"/> when the property is serializable; otherwise, <see langword="false"/>.</returns>
  private static bool IsSerializableProperty
    (IPropertySymbol property, bool hasXmlIgnore, bool hasDataMember)
  {
    var canRead = property.GetMethod is not null;
    var canWrite = property.SetMethod is not null;
    var isIndexer = property.Parameters.Length > 0;
    var isEnumerable = IsEnumerable(property.Type);
    return canRead && (canWrite || isEnumerable) && !isIndexer && !hasXmlIgnore &&
           hasDataMember;
  }

  /// <summary>
  /// Determines whether a type can be represented as a simple XML value.
  /// </summary>
  /// <param name="type">The type to evaluate.</param>
  /// <returns><see langword="true"/> when the type is simple; otherwise, <see langword="false"/>.</returns>
  private static bool IsSimpleType(ITypeSymbol type)
  {
    if (type.IsValueType || type.SpecialType == SpecialType.System_String)
      return true;

    foreach (var member in type.GetMembers("Parse"))
    {
      if (member is IMethodSymbol method && method.IsStatic &&
          method.DeclaredAccessibility == Accessibility.Public)
        return true;
    }
    return false;
  }

  /// <summary>
  /// Gets the configured measure unit value from a property attribute.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>The configured measure unit value, or <see langword="null"/> when not specified.</returns>
  private static int? GetMeasureUnitValue(IPropertySymbol property)
  {
    var measureUnitAttribute = property.GetAttributes().FirstOrDefault(item =>
      item.AttributeClass?.ToDisplayString() == "DocumentModel.MeasureUnitAttribute");
    if (measureUnitAttribute is null || measureUnitAttribute.ConstructorArguments.Length == 0)
      return null;

    var value = measureUnitAttribute.ConstructorArguments[0].Value;
    if (value is null)
      return null;

    return System.Convert.ToInt32(value);
  }

  /// <summary>
  /// Gets the update method name configured on a property.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>The configured update method name, or <see langword="null"/> when not configured.</returns>
  private static string? GetUpdateMethodName(IPropertySymbol property)
  {
    var updateMethodAttribute = property.GetAttributes().FirstOrDefault(item =>
      item.AttributeClass?.ToDisplayString() == "DocumentModel.OpenXmlUpdateDataAttribute");
    if (updateMethodAttribute is null || updateMethodAttribute.ConstructorArguments.Length == 0)
      return null;

    return updateMethodAttribute.ConstructorArguments[0].Value as string;
  }

  /// <summary>
  /// Gets the load method name configured on a property.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>The configured load method name, or <see langword="null"/> when not configured.</returns>
  private static string? GetLoadMethodName(IPropertySymbol property)
  {
    if (!TryFindPropertyAttribute(property, "DocumentModel.OpenXmlLoadDataAttribute",
          out var loadMethodAttribute) || loadMethodAttribute is null ||
        loadMethodAttribute.ConstructorArguments.Length == 0)
      return null;

    return loadMethodAttribute.ConstructorArguments[0].Value as string;
  }

  /// <summary>
  /// Determines whether a type is enumerable, excluding strings.
  /// </summary>
  /// <param name="type">The type to inspect.</param>
  /// <returns><see langword="true"/> when the type is enumerable; otherwise, <see langword="false"/>.</returns>
  private static bool IsEnumerable(ITypeSymbol type)
  {
    if (type.SpecialType == SpecialType.System_String)
      return false;
    if (type is IArrayTypeSymbol)
      return true;

    foreach (var implementedInterface in type.AllInterfaces)
    {
      if (implementedInterface.ToDisplayString() == "System.Collections.IEnumerable")
        return true;
    }
    return false;
  }

  /// <summary>
  /// Determines whether a symbol has an attribute matching the specified metadata name.
  /// </summary>
  /// <param name="symbol">The symbol to inspect.</param>
  /// <param name="attributeMetadataName">The attribute metadata name to match.</param>
  /// <returns><see langword="true"/> when a matching attribute is found; otherwise, <see langword="false"/>.</returns>
  private static bool HasAttribute(ISymbol symbol, string attributeMetadataName)
  {
    foreach (var attribute in symbol.GetAttributes())
    {
      if (IsAttributeMatch(attribute, attributeMetadataName))
        return true;
    }
    return false;
  }

  /// <summary>
  /// Determines whether a property has an attribute matching the specified metadata name.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <param name="attributeMetadataName">The attribute metadata name to match.</param>
  /// <returns><see langword="true"/> when a matching attribute is found; otherwise, <see langword="false"/>.</returns>
  private static bool HasPropertyAttribute
    (IPropertySymbol property, string attributeMetadataName) =>
    TryFindPropertyAttribute(property, attributeMetadataName, out _);

  private static bool HasInheritedPropertyAttribute
    (IPropertySymbol property, string attributeMetadataName)
  {
    for (IPropertySymbol? current = property;
         current is not null;
         current = current.OverriddenProperty)
    {
      if (HasPropertyAttribute(current, attributeMetadataName))
        return true;
    }
    return false;
  }

  /// <summary>
  /// Tries to find an attribute on a property or its original generic definition.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <param name="attributeMetadataName">The attribute metadata name to match.</param>
  /// <param name="attribute">When this method returns, contains the matching attribute if found; otherwise, <see langword="null"/>.</param>
  /// <returns><see langword="true"/> when a matching attribute is found; otherwise, <see langword="false"/>.</returns>
  private static bool TryFindPropertyAttribute
    (IPropertySymbol property, string attributeMetadataName, out AttributeData? attribute)
  {
    foreach (var item in property.GetAttributes())
    {
      if (IsAttributeMatch(item, attributeMetadataName))
      {
        attribute = item;
        return true;
      }
    }
    var originalDefinition = property.OriginalDefinition;
    if (!SymbolEqualityComparer.Default.Equals(originalDefinition, property))
    {
      foreach (var item in originalDefinition.GetAttributes())
      {
        if (IsAttributeMatch(item, attributeMetadataName))
        {
          attribute = item;
          return true;
        }
      }
    }
    attribute = null;
    return false;
  }

  /// <summary>
  /// Determines whether an attribute instance matches a metadata name.
  /// </summary>
  /// <param name="attribute">The attribute to compare.</param>
  /// <param name="attributeMetadataName">The expected attribute metadata name.</param>
  /// <returns><see langword="true"/> when the attribute matches; otherwise, <see langword="false"/>.</returns>
  private static bool IsAttributeMatch(AttributeData attribute, string attributeMetadataName)
  {
    var attributeClass = attribute.AttributeClass;
    if (attributeClass is null)
      return false;
    if (attributeClass.ToDisplayString() == attributeMetadataName)
      return true;
    if (attributeClass.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) ==
        $"global::{attributeMetadataName}")
      return true;

    var lastDot = attributeMetadataName.LastIndexOf('.');
    var expectedNamespace =
      lastDot >= 0 ? attributeMetadataName.Substring(0, lastDot) : string.Empty;
    var expectedName = lastDot >= 0
      ? attributeMetadataName.Substring(lastDot + 1)
      : attributeMetadataName;
    return attributeClass.Name == expectedName &&
           attributeClass.ContainingNamespace?.ToDisplayString() == expectedNamespace;
  }

  /// <summary>
  /// Tries to get the XML attribute name configured for a property.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <param name="xmlName">When this method returns, contains the configured XML attribute name if available.</param>
  /// <returns><see langword="true"/> when the attribute exists; otherwise, <see langword="false"/>.</returns>
  private static bool TryGetXmlAttributeName
    (IPropertySymbol property, out string? xmlName) => TryGetXmlName(property,
    "System.Xml.Serialization.XmlAttributeAttribute", "AttributeName", out xmlName);

  /// <summary>
  /// Tries to get the XML element name configured for a property.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <param name="xmlName">When this method returns, contains the configured XML element name if available.</param>
  /// <returns><see langword="true"/> when the attribute exists; otherwise, <see langword="false"/>.</returns>
  private static bool TryGetXmlElementName
    (IPropertySymbol property, out string? xmlName) => TryGetXmlName(property,
    "System.Xml.Serialization.XmlElementAttribute", "ElementName", out xmlName);

  /// <summary>
  /// Gets the Open XML element order configured for a property.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>The Open XML element order value, or <see langword="null"/> when not configured.</returns>
  private static int? GetOpenXmlElementOrder(IPropertySymbol property)
  {
    foreach (var attribute in property.GetAttributes())
    {
      if (IsAttributeMatch(attribute, "DocumentModel.OpenXmlElementAttribute") ||
          IsAttributeMatch(attribute, "DocumentModel.OpenXmlElementsAttribute") ||
          IsAttributeMatch(attribute, "DocumentModel.OpenXmlElementCollectionAttribute"))
      {
        foreach (var namedArgument in attribute.NamedArguments)
        {
          if (namedArgument.Key == "Order" && namedArgument.Value.Value is int order)
            return order;
        }
      }
    }
    return null;
  }

  /// <summary>
  /// Gets known type names configured on an abstract model type.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to inspect.</param>
  /// <returns>Fully qualified known type names declared via <c>KnownTypeAttribute</c>.</returns>
  private static string[] GetTypeKnownTypeNames(INamedTypeSymbol typeSymbol)
  {
    if (!typeSymbol.IsAbstract)
      return Array.Empty<string>();

    return typeSymbol.GetAttributes()
      .Where(attribute =>
        IsAttributeMatch(attribute, "System.Runtime.Serialization.KnownTypeAttribute"))
      .Where(attribute => attribute.ConstructorArguments.Length > 0)
      .Select(attribute => attribute.ConstructorArguments[0].Value as ITypeSymbol)
      .Where(knownTypeSymbol => knownTypeSymbol is not null).Select(knownTypeSymbol =>
        knownTypeSymbol!.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))
      .Distinct(StringComparer.Ordinal).ToArray();
  }

  /// <summary>
  /// Gets all Open XML element type names configured for a property using OpenXmlElement/OpenXmlElements attributes.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>The fully qualified Open XML element type names, or an empty array when not configured.</returns>
  private static string[] GetOpenXmlElementTypeNames(IPropertySymbol property)
  {
    var typeNames = new List<string>();
    foreach (var attribute in property.GetAttributes())
    {
      if (IsAttributeMatch(attribute, "DocumentModel.OpenXmlElementAttribute"))
      {
        if (attribute.ConstructorArguments.Length > 0 &&
            attribute.ConstructorArguments[0].Value is ITypeSymbol singleTypeSymbol)
        {
          var singleTypeName =
            singleTypeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
          if (!string.IsNullOrEmpty(singleTypeName))
            typeNames.Add(singleTypeName);
        }
        continue;
      }
      if (IsAttributeMatch(attribute, "DocumentModel.OpenXmlElementsAttribute") &&
          attribute.ConstructorArguments.Length > 0 &&
          attribute.ConstructorArguments[0].Values is { IsDefault: false } arrayValues)
      {
        foreach (var item in arrayValues)
        {
          if (item.Value is ITypeSymbol itemTypeSymbol)
          {
            var itemTypeName =
              itemTypeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            if (!string.IsNullOrEmpty(itemTypeName))
              typeNames.Add(itemTypeName);
          }
        }
      }
    }
    return [.. typeNames];
  }

  /// <summary>
  /// Gets XML root element metadata for a type, including inherited declarations.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to inspect.</param>
  /// <returns>A tuple containing the XML root element name and namespace.</returns>
  private static (string? ElementName, string? Namespace) GetTypeXmlRootInfo
    (INamedTypeSymbol typeSymbol)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      var xmlRootAttribute = current.GetAttributes().FirstOrDefault(item =>
        IsAttributeMatch(item, "System.Xml.Serialization.XmlRootAttribute"));
      if (xmlRootAttribute is not null)
      {
        string? elementName = null;
        string? xmlNamespace = null;
        if (xmlRootAttribute.ConstructorArguments.Length > 0 &&
            xmlRootAttribute.ConstructorArguments[0].Value is string constructorElementName &&
            !string.IsNullOrEmpty(constructorElementName))
        {
          elementName = constructorElementName;
        }
        foreach (var argument in xmlRootAttribute.NamedArguments)
        {
          if (argument.Key == "ElementName" &&
              argument.Value.Value is string namedElementName &&
              !string.IsNullOrEmpty(namedElementName))
            elementName = namedElementName;
          else if (argument.Key == "Namespace" &&
                   argument.Value.Value is string namedNamespace &&
                   !string.IsNullOrEmpty(namedNamespace))
            xmlNamespace = namedNamespace;
        }
        return (elementName, xmlNamespace);
      }
      current = current.BaseType;
    }
    return (null, null);
  }

  /// <summary>
  /// Gets the Open XML load method name configured on a type or its base types.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to inspect.</param>
  /// <returns>The configured method name, or <see langword="null"/> when not configured.</returns>
  private static string? GetTypeLoadMethodName(INamedTypeSymbol typeSymbol)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      var loadMethodAttribute = current.GetAttributes().FirstOrDefault(item =>
        IsAttributeMatch(item, "DocumentModel.OpenXmlLoadDataAttribute"));
      if (loadMethodAttribute is not null)
      {
        if (loadMethodAttribute.ConstructorArguments.Length > 0 &&
            loadMethodAttribute.ConstructorArguments[0].Value is string constructorValue)
          return constructorValue;

        foreach (var argument in loadMethodAttribute.NamedArguments)
        {
          if (argument.Key == "MethodName" && argument.Value.Value is string methodName)
            return methodName;
        }
      }
      current = current.BaseType;
    }
    return null;
  }

  /// <summary>
  /// Gets the effective enabled state for a boolean marker attribute on a type hierarchy.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to inspect.</param>
  /// <param name="attributeMetadataName">The attribute metadata name to match.</param>
  /// <returns><see langword="true"/> when the attribute is enabled; otherwise, <see langword="false"/>.</returns>
  private static bool GetTypeAttributeEnabled
    (INamedTypeSymbol typeSymbol, string attributeMetadataName)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      foreach (var attribute in current.GetAttributes())
      {
        if (!IsAttributeMatch(attribute, attributeMetadataName))
          continue;

        if (attribute.ConstructorArguments.Length > 0 &&
            attribute.ConstructorArguments[0].Value is bool constructorBool)
          return constructorBool;

        foreach (var namedArgument in attribute.NamedArguments)
        {
          if (namedArgument.Key == "IsEnabled" && namedArgument.Value.Value is bool namedBool)
            return namedBool;
        }
        return true;
      }
      current = current.BaseType;
    }
    return false;
  }

  /// <summary>
  /// Gets the Open XML element collection type name configured for a property.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>The fully qualified collection element type name, or <see langword="null"/> when not configured.</returns>
  private static string? GetOpenXmlElementCollectionTypeName(IPropertySymbol property)
  {
    if (!TryFindPropertyAttribute(property, "DocumentModel.OpenXmlElementCollectionAttribute",
          out var attribute) || attribute is null || attribute.ConstructorArguments.Length == 0)
      return null;
    if (attribute.ConstructorArguments[0].Value is ITypeSymbol typeSymbol)
      return typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    return null;
  }

  /// <summary>
  /// Gets the Open XML item type name inferred from the property's declared type.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>The fully qualified item type name, or <see langword="null"/> when unavailable.</returns>
  private static string? GetOpenXmlItemTypeName(IPropertySymbol property)
  {
    var propertyType = property.Type as INamedTypeSymbol;
    if (propertyType is null)
      return null;

    var (_, typeName) = GetTypeOpenXmlItemInfo(propertyType);
    return typeName;
  }

  /// <summary>
  /// Gets Open XML property mapping information from a property attribute.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>A tuple containing the mapped Open XML property name and direct-access flag.</returns>
  private static (string? PropertyName, bool DirectAccess) GetOpenXmlPropertyInfo
    (IPropertySymbol property)
  {
    if (!TryFindPropertyAttribute(property, "DocumentModel.OpenXmlPropertyAttribute",
          out var attribute) || attribute is null)
      return (null, false);

    string? propertyName = null;
    if (attribute.ConstructorArguments.Length == 1 &&
        attribute.ConstructorArguments[0].Value is string oneArgName)
      propertyName = oneArgName;
    else if (attribute.ConstructorArguments.Length >= 2 &&
             attribute.ConstructorArguments[1].Value is string twoArgName)
      propertyName = twoArgName;
    bool directAccess = false;
    foreach (var argument in attribute.NamedArguments)
    {
      if (argument.Key == "DirectAccess" && argument.Value.Value is bool b)
      {
        directAccess = b;
        break;
      }
    }
    return (propertyName, directAccess);
  }

  /// <summary>
  /// Gets Open XML attribute mapping information from a property attribute.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>A tuple containing the mapped Open XML attribute name, direct-access flag, and optional Open XML type name.</returns>
  private static (string? AttributeName, bool DirectAccess, string? TypeName)
    GetOpenXmlAttributeInfo(IPropertySymbol property)
  {
    if (!TryFindPropertyAttribute(property, "DocumentModel.OpenXmlAttributeAttribute",
          out var attribute) || attribute is null)
      return (null, false, null);

    string? attributeName = null;
    string? typeName = null;
    if (attribute.ConstructorArguments.Length == 1 &&
        attribute.ConstructorArguments[0].Value is string oneArgName)
      attributeName = oneArgName;
    else if (attribute.ConstructorArguments.Length >= 2)
    {
      if (attribute.ConstructorArguments[0].Value is ITypeSymbol typeSymbol)
        typeName = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      if (attribute.ConstructorArguments[1].Value is string twoArgName)
        attributeName = twoArgName;
    }
    bool directAccess = false;
    foreach (var argument in attribute.NamedArguments)
    {
      if (argument.Key == "DirectAccess" && argument.Value.Value is bool b)
      {
        directAccess = b;
        break;
      }
    }
    return (attributeName, directAccess, typeName);
  }

  /// <summary>
  /// Gets the default value literal configured for a property.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <returns>A C# literal expression text for the default value, or <see langword="null"/> when not configured.</returns>
  private static string? GetDefaultValueLiteral(IPropertySymbol property)
  {
    if (!TryFindPropertyAttribute(property, "System.ComponentModel.DefaultValueAttribute",
          out var attribute) || attribute is null || attribute.ConstructorArguments.Length == 0)
      return null;

    return ToTypedConstantLiteral(attribute.ConstructorArguments[0]);
  }

  /// <summary>
  /// Converts a Roslyn typed constant into a C# literal expression.
  /// </summary>
  /// <param name="value">The typed constant to convert.</param>
  /// <returns>A C# literal expression text.</returns>
  private static string ToTypedConstantLiteral(TypedConstant value)
  {
    if (value.IsNull)
      return "null";
    if (value.Kind == TypedConstantKind.Type && value.Value is ITypeSymbol typeSymbol)
      return ToTypeOfLiteral(
        typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));

    var type = value.Type;
    var raw = value.Value;
    if (raw is null)
      return "null";

    if (type?.TypeKind == TypeKind.Enum)
    {
      var enumTypeName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      var enumValue =
        System.Convert.ToInt64(raw, System.Globalization.CultureInfo.InvariantCulture);
      return $"({enumTypeName}){enumValue}";
    }
    return raw switch
    {
      string s => ToNullableStringLiteral(s),
      char c => c switch
      {
        '\\' => "'\\\\'",
        '\'' => "'\\\''",
        _ => $"'{c}'"
      },
      bool b => b ? "true" : "false",
      float f => $"{f.ToString(System.Globalization.CultureInfo.InvariantCulture)}F",
      double d => d.ToString("R", System.Globalization.CultureInfo.InvariantCulture),
      decimal m => $"{m.ToString(System.Globalization.CultureInfo.InvariantCulture)}M",
      sbyte sb => sb.ToString(System.Globalization.CultureInfo.InvariantCulture),
      byte bt => bt.ToString(System.Globalization.CultureInfo.InvariantCulture),
      short sh => sh.ToString(System.Globalization.CultureInfo.InvariantCulture),
      ushort ush => ush.ToString(System.Globalization.CultureInfo.InvariantCulture),
      int i => i.ToString(System.Globalization.CultureInfo.InvariantCulture),
      uint ui => $"{ui.ToString(System.Globalization.CultureInfo.InvariantCulture)}U",
      long l => $"{l.ToString(System.Globalization.CultureInfo.InvariantCulture)}L",
      ulong ul => $"{ul.ToString(System.Globalization.CultureInfo.InvariantCulture)}UL",
      _ => ToNullableStringLiteral(raw.ToString() ?? string.Empty)
    };
  }

  /// <summary>
  /// Gets Open XML item attribute summary information for a type.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to inspect.</param>
  /// <returns>A tuple containing the number of item attributes and the first item type name.</returns>
  private static (int Count, string? OpenXmlItemTypeName) GetTypeOpenXmlItemInfo
    (INamedTypeSymbol typeSymbol)
  {
    var attrs = typeSymbol.GetAttributes().Where(item =>
      item.AttributeClass?.ToDisplayString() == "DocumentModel.OpenXmlItemAttribute").ToArray();
    if (attrs.Length == 0)
      return (0, null);

    string? typeName = null;
    if (attrs[0].ConstructorArguments.Length > 0 &&
        attrs[0].ConstructorArguments[0].Value is ITypeSymbol itemType)
      typeName = itemType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
    return (attrs.Length, typeName);
  }

  /// <summary>
  /// Gets the Open XML type name configured on a model type.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to inspect.</param>
  /// <returns>The fully qualified Open XML type name, or <see langword="null"/> when not configured.</returns>
  private static string? GetTypeOpenXmlTypeName(INamedTypeSymbol typeSymbol)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      var attr = current.GetAttributes().FirstOrDefault(item =>
        IsAttributeMatch(item, "DocumentModel.OpenXmlTypeAttribute"));
      if (attr is not null)
      {
        if (attr.ConstructorArguments.Length > 0 &&
            attr.ConstructorArguments[0].Value is ITypeSymbol openXmlType)
          return openXmlType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        return null;
      }
      current = current.BaseType;
    }
    return null;
  }

  /// <summary>
  /// Tries to get the XML array element name configured for a property.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <param name="xmlName">When this method returns, contains the configured XML array name if available.</param>
  /// <returns><see langword="true"/> when the attribute exists; otherwise, <see langword="false"/>.</returns>
  private static bool TryGetXmlArrayName
    (IPropertySymbol property, out string? xmlName) => TryGetXmlName(property,
    "System.Xml.Serialization.XmlArrayAttribute", "ElementName", out xmlName);

  /// <summary>
  /// Tries to get an XML name value from a specified XML serialization attribute.
  /// </summary>
  /// <param name="property">The property to inspect.</param>
  /// <param name="attributeMetadataName">The attribute metadata name to match.</param>
  /// <param name="xmlNamePropertyName">The named argument that carries the XML name value.</param>
  /// <param name="xmlName">When this method returns, contains the resolved XML name if available.</param>
  /// <returns><see langword="true"/> when the attribute exists; otherwise, <see langword="false"/>.</returns>
  private static bool TryGetXmlName
  (IPropertySymbol property, string attributeMetadataName, string xmlNamePropertyName,
    out string? xmlName)
  {
    xmlName = null;
    if (!TryFindPropertyAttribute(property, attributeMetadataName, out var attribute) ||
        attribute is null)
      return false;

    foreach (var namedArgument in attribute.NamedArguments)
    {
      if (namedArgument.Key == xmlNamePropertyName &&
          namedArgument.Value.Value is string namedValue)
      {
        if (!string.IsNullOrEmpty(namedValue))
          xmlName = namedValue;
        return true;
      }
    }
    if (attribute.ConstructorArguments.Length > 0)
    {
      var firstArgument = attribute.ConstructorArguments[0].Value as string;
      if (!string.IsNullOrEmpty(firstArgument))
        xmlName = firstArgument;
    }
    return true;
  }

  /// <summary>
  /// Gets the content property name configured on a type or its base types.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to inspect.</param>
  /// <returns>The configured content property name, or <see langword="null"/> when not configured.</returns>
  private static string? GetContentPropertyName(INamedTypeSymbol typeSymbol)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      var contentPropertyAttribute = current.GetAttributes().FirstOrDefault(item =>
        item.AttributeClass?.ToDisplayString() ==
        "DocumentModel.Attributes.ContentPropertyAttribute");
      if (contentPropertyAttribute is not null)
      {
        if (contentPropertyAttribute.ConstructorArguments.Length > 0 &&
            contentPropertyAttribute.ConstructorArguments[0].Value is string constructorValue)
          return constructorValue;

        foreach (var argument in contentPropertyAttribute.NamedArguments)
        {
          if (argument.Key == "PropertyName" && argument.Value.Value is string propertyName)
            return propertyName;
        }
      }
      current = current.BaseType;
    }
    return null;
  }

  /// <summary>
  /// Gets the Open XML update method name configured on a type or its base types.
  /// </summary>
  /// <param name="typeSymbol">The type symbol to inspect.</param>
  /// <returns>The configured method name, or <see langword="null"/> when not configured.</returns>
  private static string? GetTypeUpdateMethodName(INamedTypeSymbol typeSymbol)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      var updateMethodAttribute = current.GetAttributes().FirstOrDefault(item =>
        item.AttributeClass?.ToDisplayString() == "DocumentModel.OpenXmlUpdateDataAttribute");
      if (updateMethodAttribute is not null)
      {
        if (updateMethodAttribute.ConstructorArguments.Length > 0 &&
            updateMethodAttribute.ConstructorArguments[0].Value is string constructorValue)
          return constructorValue;

        foreach (var argument in updateMethodAttribute.NamedArguments)
        {
          if (argument.Key == "MethodName" && argument.Value.Value is string methodName)
            return methodName;
        }
      }
      current = current.BaseType;
    }
    return null;
  }

  /// <summary>
  /// Converts a string to a nullable C# literal representation.
  /// </summary>
  /// <param name="value">The input string value.</param>
  /// <returns>A C# string literal or <c>null</c> token text.</returns>
  private static string ToNullableStringLiteral
    (string? value) => value is null ? "null" : $"\"{Escape(value)}\"";

  /// <summary>
  /// Converts a nullable integer to a C# literal representation.
  /// </summary>
  /// <param name="value">The nullable integer value.</param>
  /// <returns>An integer literal or <c>null</c> token text.</returns>
  private static string ToNullableIntLiteral
    (int? value) => value.HasValue ? value.Value.ToString() : "null";

  /// <summary>
  /// Converts a sequence of strings to a C# string-array literal representation.
  /// </summary>
  /// <param name="values">The string values to convert.</param>
  /// <returns>A C# string-array literal.</returns>
  private static string ToStringArrayLiteral
    (IEnumerable<string> values) =>
    $"[{string.Join(", ", values.Select(ToNullableStringLiteral))}]";

  /// <summary>
  /// Converts a sequence of integers to a C# int-array literal representation.
  /// </summary>
  /// <param name="values">The integer values to convert.</param>
  /// <returns>A C# int-array literal.</returns>
  private static string ToIntArrayLiteral
    (IEnumerable<int> values) =>
    $"[{string.Join(", ", values.Select(item => item.ToString()))}]";

  /// <summary>
  /// Converts a type name to a C# <c>typeof</c> expression literal.
  /// </summary>
  /// <param name="typeName">The fully qualified type name.</param>
  /// <returns>A <c>typeof</c> expression string or <c>null</c> token text.</returns>
  private static string ToTypeOfLiteral
    (string? typeName) => string.IsNullOrEmpty(typeName) ? "null" : $"typeof({typeName})";

  /// <summary>
  /// Escapes special characters for embedding text in generated string literals.
  /// </summary>
  /// <param name="value">The raw text value.</param>
  /// <returns>The escaped string value.</returns>
  private static string Escape
    (string value) => value.Replace("\\", "\\\\").Replace("\"", "\\\"");

  /// <summary>
  /// Converts a boolean value to its lowercase invariant text representation.
  /// </summary>
  /// <param name="value">The boolean value.</param>
  /// <returns><c>true</c> or <c>false</c>.</returns>
  private static string ToLowerInvariant(bool value) => value ? "true" : "false";

  /// <summary>
  /// Stores generated metadata flags and values for a model property.
  /// </summary>
  internal sealed class GeneratedModelPropertyInfo
  {
    /// <summary>
    /// Gets or sets the property name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the property symbol.
    /// </summary>
    public IPropertySymbol? Symbol { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the property is serializable.
    /// </summary>
    public bool IsSerializable { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the property has a data member attribute.
    /// </summary>
    public bool IsDataMember { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the property is serialized as an XML attribute.
    /// </summary>
    public bool IsXmlAttribute { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the property is serialized as an XML element.
    /// </summary>
    public bool IsXmlElement { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the property is ignored for XML serialization.
    /// </summary>
    public bool IsXmlIgnore { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the property is serialized as an XML array.
    /// </summary>
    public bool IsXmlArray { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the property is the content property.
    /// </summary>
    public bool IsContentProperty { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the property has a NotMapped attribute.
    /// </summary>
    public bool IsNotMapped { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the property has an OpenXmlNotMapped attribute.
    /// </summary>
    public bool IsOpenXmlNotMapped { get; set; }

    /// <summary>
    /// Gets or sets the mapped Open XML property name.
    /// </summary>
    public string? OpenXmlPropertyName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether direct Open XML property access is enabled.
    /// </summary>
    public bool OpenXmlPropertyDirectAccess { get; set; }

    /// <summary>
    /// Gets or sets the mapped Open XML attribute name.
    /// </summary>
    public string? OpenXmlAttributeName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether direct Open XML attribute access is enabled.
    /// </summary>
    public bool OpenXmlAttributeDirectAccess { get; set; }

    /// <summary>
    /// Gets or sets the mapped Open XML attribute owner type name.
    /// </summary>
    public string? OpenXmlAttributeTypeName { get; set; }

    /// <summary>
    /// Gets or sets the C# literal expression for the default value.
    /// </summary>
    public string? DefaultValueLiteral { get; set; }

    /// <summary>
    /// Gets or sets the Open XML element type names.
    /// </summary>
    public string[] OpenXmlElementTypeNames { get; set; } = [];

    /// <summary>
    /// Gets or sets the Open XML element order value.
    /// </summary>
    public int? OpenXmlElementOrder { get; set; }

    /// <summary>
    /// Gets or sets the Open XML collection element type name.
    /// </summary>
    public string? OpenXmlElementCollectionTypeName { get; set; }

    /// <summary>
    /// Gets or sets the Open XML item type name.
    /// </summary>
    public string? OpenXmlItemTypeName { get; set; }

    /// <summary>
    /// Gets or sets the XML name override.
    /// </summary>
    public string? XmlName { get; set; }

    /// <summary>
    /// Gets or sets the sort order for serialization/update.
    /// </summary>
    public int? SortOrder { get; set; }

    /// <summary>
    /// Gets or sets the numeric measure unit value.
    /// </summary>
    public int? MeasureUnitValue { get; set; }

    /// <summary>
    /// Gets or sets the load method name.
    /// </summary>
    public string? LoadMethodName { get; set; }

    /// <summary>
    /// Gets or sets the update method name.
    /// </summary>
    public string? UpdateMethodName { get; set; }
  }
}