using System.Collections.Generic;
using System.Linq;
using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DocumentModel.InOpenXml.Generators;

[Generator]
public sealed class ModelTypeInfoGenerator : IIncrementalGenerator
{
  public void Initialize(IncrementalGeneratorInitializationContext context)
  {
    var classSymbols = context.SyntaxProvider.CreateSyntaxProvider(
        static (node, _) => node is ClassDeclarationSyntax,
        static (ctx, _) => ctx.SemanticModel.GetDeclaredSymbol((ClassDeclarationSyntax)ctx.Node) as INamedTypeSymbol)
      .Where(static symbol => symbol is not null)!;

    context.RegisterSourceOutput(classSymbols.Collect(), static (sourceContext, symbols) =>
      Emit(sourceContext, symbols));
  }

  private static void Emit(SourceProductionContext context, IReadOnlyList<INamedTypeSymbol?> symbols)
  {
    var uniqueSymbols = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
    foreach (var symbol in symbols)
    {
      if (symbol is not null)
        uniqueSymbols.Add(symbol);
    }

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
      if (propertyInfos.Length == 0)
        continue;

      var updateMethodName = GetTypeUpdateMethodName(typeSymbol);

      var fullyQualifiedTypeName = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      source.AppendLine($"    RegisterForType(typeof({fullyQualifiedTypeName}), {ToNullableStringLiteral(updateMethodName)}, new Dictionary<string, GeneratedPropertyFlags>(System.StringComparer.Ordinal)");
      source.AppendLine("    {");

      foreach (var propertyInfo in propertyInfos)
      {
        source.AppendLine($"      [\"{Escape(propertyInfo.Name)}\"] = new GeneratedPropertyFlags");
        source.AppendLine("      {");
        source.AppendLine($"        IsSerializable = {ToLowerInvariant(propertyInfo.IsSerializable)},");
        source.AppendLine($"        IsXmlAttribute = {ToLowerInvariant(propertyInfo.IsXmlAttribute)},");
        source.AppendLine($"        IsXmlElement = {ToLowerInvariant(propertyInfo.IsXmlElement)},");
        source.AppendLine($"        IsXmlIgnore = {ToLowerInvariant(propertyInfo.IsXmlIgnore)},");
        source.AppendLine($"        IsXmlArray = {ToLowerInvariant(propertyInfo.IsXmlArray)},");
        source.AppendLine($"        IsContentProperty = {ToLowerInvariant(propertyInfo.IsContentProperty)},");
        source.AppendLine($"        IsNotMapped = {ToLowerInvariant(propertyInfo.IsNotMapped)},");
        source.AppendLine($"        OpenXmlElementType = {ToTypeOfLiteral(propertyInfo.OpenXmlElementTypeName)},");
        source.AppendLine($"        XmlName = {ToNullableStringLiteral(propertyInfo.XmlName)},");
        source.AppendLine($"        MeasureUnitValue = {ToNullableIntLiteral(propertyInfo.MeasureUnitValue)},");
        source.AppendLine($"        UpdateMethodName = {ToNullableStringLiteral(propertyInfo.UpdateMethodName)}");
        source.AppendLine("      },");
      }

      source.AppendLine("    });");
    }

    source.AppendLine("  }");
    source.AppendLine();
    source.AppendLine("  private static void RegisterForType(global::System.Type modelType, string? updateMethodName, Dictionary<string, GeneratedPropertyFlags> flagsByName)");
    source.AppendLine("  {");
    source.AppendLine("    var reflectionProperties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);");
    source.AppendLine("    var modelProperties = new List<global::DocumentModel.ModelPropertyInfo>(reflectionProperties.Length);");
    source.AppendLine("    foreach (var reflectionProperty in reflectionProperties)");
    source.AppendLine("    {");
    source.AppendLine("      var modelPropertyInfo = new global::DocumentModel.ModelPropertyInfo(reflectionProperty);");
    source.AppendLine("      if (flagsByName.TryGetValue(reflectionProperty.Name, out var flags))");
    source.AppendLine("      {");
    source.AppendLine("        modelPropertyInfo.IsSerializable = flags.IsSerializable;");
    source.AppendLine("        modelPropertyInfo.IsXmlAttribute = flags.IsXmlAttribute;");
    source.AppendLine("        modelPropertyInfo.IsXmlElement = flags.IsXmlElement;");
    source.AppendLine("        modelPropertyInfo.IsXmlIgnore = flags.IsXmlIgnore;");
    source.AppendLine("        modelPropertyInfo.IsXmlArray = flags.IsXmlArray;");
    source.AppendLine("        modelPropertyInfo.IsContentProperty = flags.IsContentProperty;");
    source.AppendLine("        modelPropertyInfo.IsNotMapped = flags.IsNotMapped;");
    source.AppendLine("        modelPropertyInfo.OpenXmlElementType = flags.OpenXmlElementType;");
    source.AppendLine("        modelPropertyInfo.XmlName = flags.XmlName;");
    source.AppendLine("        if (flags.MeasureUnitValue.HasValue)");
    source.AppendLine("          modelPropertyInfo.MeasureUnit = (global::DocumentModel.MeasureUnit)flags.MeasureUnitValue.Value;");
    source.AppendLine("        if (flags.UpdateMethodName != null)");
    source.AppendLine("        {");
    source.AppendLine("          modelPropertyInfo.UpdateMethod = modelType.GetMethod(flags.UpdateMethodName,");
    source.AppendLine("            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);");
    source.AppendLine("        }");
    source.AppendLine("      }");
    source.AppendLine("      modelProperties.Add(modelPropertyInfo);");
    source.AppendLine("    }");
    source.AppendLine();
    source.AppendLine("    global::DocumentModel.ModelTypeRegistry.Register(modelType, modelProperties.ToArray(), updateMethodName);");
    source.AppendLine("  }");
    source.AppendLine();
    source.AppendLine("  private sealed class GeneratedPropertyFlags");
    source.AppendLine("  {");
    source.AppendLine("    public bool IsSerializable { get; init; }");
    source.AppendLine("    public bool IsXmlAttribute { get; init; }");
    source.AppendLine("    public bool IsXmlElement { get; init; }");
    source.AppendLine("    public bool IsXmlIgnore { get; init; }");
    source.AppendLine("    public bool IsXmlArray { get; init; }");
    source.AppendLine("    public bool IsContentProperty { get; init; }");
    source.AppendLine("    public bool IsNotMapped { get; init; }");
    source.AppendLine("    public global::System.Type? OpenXmlElementType { get; init; }");
    source.AppendLine("    public string? XmlName { get; init; }");
    source.AppendLine("    public int? MeasureUnitValue { get; init; }");
    source.AppendLine("    public string? UpdateMethodName { get; init; }");
    source.AppendLine("  }");
    source.AppendLine("}");

    context.AddSource("GeneratedModelTypeInfoRegistrar.g.cs", source.ToString());
  }

  private static IEnumerable<GeneratedModelPropertyInfo> GetModelPropertyInfos(INamedTypeSymbol typeSymbol)
  {
    var contentPropertyName = GetContentPropertyName(typeSymbol);

    foreach (var property in GetPublicInstanceProperties(typeSymbol))
    {
      if (property.IsStatic)
        continue;

      var generated = new GeneratedModelPropertyInfo
      {
        Name = property.Name
      };

      generated.IsNotMapped = HasAttribute(property, "System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute");
      generated.IsXmlIgnore = HasAttribute(property, "System.Xml.Serialization.XmlIgnoreAttribute");

      var isSerializable = IsSerializableProperty(property);
      if (contentPropertyName is not null && property.Name == contentPropertyName)
      {
        generated.IsContentProperty = true;
        isSerializable = true;
      }

      generated.IsSerializable = isSerializable;

      if (generated.IsSerializable && !generated.IsXmlIgnore && !generated.IsContentProperty)
      {
        generated.MeasureUnitValue = GetMeasureUnitValue(property);
        generated.UpdateMethodName = GetUpdateMethodName(property);

        if (TryGetXmlAttributeName(property, out var xmlAttributeName))
        {
          generated.IsXmlAttribute = true;
          generated.XmlName = xmlAttributeName;
        }
        else if (TryGetXmlElementName(property, out var xmlElementName))
        {
          generated.IsXmlElement = true;
          generated.XmlName = xmlElementName;
          generated.OpenXmlElementTypeName = GetOpenXmlElementTypeName(property);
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

  private static IEnumerable<IPropertySymbol> GetPublicInstanceProperties(INamedTypeSymbol typeSymbol)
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

        if (seenNames.Add(property.Name))
          yield return property;
      }

      current = current.BaseType;
    }
  }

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

  private static bool IsTypeAccessible(INamedTypeSymbol typeSymbol)
  {
    bool IsAllowed(Accessibility a)
      => a == Accessibility.Public || a == Accessibility.Internal;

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

  private static bool IsSerializableProperty(IPropertySymbol property)
  {
    var canRead = property.GetMethod is not null;
    var canWrite = property.SetMethod is not null;
    var isIndexer = property.Parameters.Length > 0;
    var isEnumerable = IsEnumerable(property.Type);
    var hasXmlIgnore = HasAttribute(property, "System.Xml.Serialization.XmlIgnoreAttribute");
    var hasDataMember = HasAttribute(property, "System.Runtime.Serialization.DataMemberAttribute");

    return canRead && (canWrite || isEnumerable) && !isIndexer && !hasXmlIgnore && hasDataMember;
  }

  private static bool IsSimpleType(ITypeSymbol type)
  {
    if (type.IsValueType || type.SpecialType == SpecialType.System_String)
      return true;

    foreach (var member in type.GetMembers("Parse"))
    {
      if (member is IMethodSymbol method && method.IsStatic && method.DeclaredAccessibility == Accessibility.Public)
        return true;
    }

    return false;
  }

  private static int? GetMeasureUnitValue(IPropertySymbol property)
  {
    var measureUnitAttribute = property.GetAttributes()
      .FirstOrDefault(item => item.AttributeClass?.ToDisplayString() == "DocumentModel.MeasureUnitAttribute");

    if (measureUnitAttribute is null || measureUnitAttribute.ConstructorArguments.Length == 0)
      return null;

    var value = measureUnitAttribute.ConstructorArguments[0].Value;
    if (value is null)
      return null;

    return System.Convert.ToInt32(value);
  }

  private static string? GetUpdateMethodName(IPropertySymbol property)
  {
    var updateMethodAttribute = property.GetAttributes()
      .FirstOrDefault(item => item.AttributeClass?.ToDisplayString() == "DocumentModel.OpenXmlUpdateDataAttribute");

    if (updateMethodAttribute is null || updateMethodAttribute.ConstructorArguments.Length == 0)
      return null;

    return updateMethodAttribute.ConstructorArguments[0].Value as string;
  }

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

  private static bool HasAttribute(ISymbol symbol, string attributeMetadataName)
  {
    foreach (var attribute in symbol.GetAttributes())
    {
      if (attribute.AttributeClass?.ToDisplayString() == attributeMetadataName)
        return true;
    }

    return false;
  }

  private static bool TryGetXmlAttributeName(IPropertySymbol property, out string? xmlName)
    => TryGetXmlName(property, "System.Xml.Serialization.XmlAttributeAttribute", "AttributeName", out xmlName);

  private static bool TryGetXmlElementName(IPropertySymbol property, out string? xmlName)
    => TryGetXmlName(property, "System.Xml.Serialization.XmlElementAttribute", "ElementName", out xmlName);

  private static string? GetOpenXmlElementTypeName(IPropertySymbol property)
  {
    var attribute = property.GetAttributes()
      .FirstOrDefault(item => item.AttributeClass?.ToDisplayString() == "DocumentModel.OpenXmlElementAttribute");

    if (attribute is null || attribute.ConstructorArguments.Length == 0)
      return null;

    if (attribute.ConstructorArguments[0].Value is ITypeSymbol typeSymbol)
      return typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    return null;
  }

  private static bool TryGetXmlArrayName(IPropertySymbol property, out string? xmlName)
    => TryGetXmlName(property, "System.Xml.Serialization.XmlArrayAttribute", "ElementName", out xmlName);

  private static bool TryGetXmlName(IPropertySymbol property, string attributeMetadataName, string xmlNamePropertyName, out string? xmlName)
  {
    xmlName = null;

    var attribute = property.GetAttributes().FirstOrDefault(item => item.AttributeClass?.ToDisplayString() == attributeMetadataName);
    if (attribute is null)
      return false;

    foreach (var namedArgument in attribute.NamedArguments)
    {
      if (namedArgument.Key == xmlNamePropertyName && namedArgument.Value.Value is string namedValue)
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

  private static string? GetContentPropertyName(INamedTypeSymbol typeSymbol)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      var contentPropertyAttribute = current.GetAttributes()
        .FirstOrDefault(item => item.AttributeClass?.ToDisplayString() == "DocumentModel.Attributes.ContentPropertyAttribute");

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

  private static string? GetTypeUpdateMethodName(INamedTypeSymbol typeSymbol)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      var updateMethodAttribute = current.GetAttributes()
        .FirstOrDefault(item => item.AttributeClass?.ToDisplayString() == "DocumentModel.OpenXmlUpdateDataAttribute");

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

  private static string ToNullableStringLiteral(string? value)
    => value is null ? "null" : $"\"{Escape(value)}\"";

  private static string ToNullableIntLiteral(int? value)
    => value.HasValue ? value.Value.ToString() : "null";

  private static string ToTypeOfLiteral(string? typeName)
    => string.IsNullOrEmpty(typeName) ? "null" : $"typeof({typeName})";

  private static string Escape(string value)
    => value.Replace("\\", "\\\\").Replace("\"", "\\\"");

  private static string ToLowerInvariant(bool value)
    => value ? "true" : "false";

  private sealed class GeneratedModelPropertyInfo
  {
    public string Name { get; set; } = string.Empty;
    public bool IsSerializable { get; set; }
    public bool IsXmlAttribute { get; set; }
    public bool IsXmlElement { get; set; }
    public bool IsXmlIgnore { get; set; }
    public bool IsXmlArray { get; set; }
    public bool IsContentProperty { get; set; }
    public bool IsNotMapped { get; set; }
    public string? OpenXmlElementTypeName { get; set; }
    public string? XmlName { get; set; }
    public int? MeasureUnitValue { get; set; }
    public string? UpdateMethodName { get; set; }
  }
}
