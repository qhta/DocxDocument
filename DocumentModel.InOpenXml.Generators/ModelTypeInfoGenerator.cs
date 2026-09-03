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

      var (xmlRootName, xmlRootNamespace) = GetTypeXmlRootInfo(typeSymbol);
      var loadMethodName = GetTypeLoadMethodName(typeSymbol);
      var updateMethodName = GetTypeUpdateMethodName(typeSymbol);
      var hasDirectAccess = GetTypeAttributeEnabled(typeSymbol, "DocumentModel.DirectAccessAttribute");
      var isLazyLoad = GetTypeAttributeEnabled(typeSymbol, "DocumentModel.LazyLoadAttribute");
      var (openXmlItemAttributeCount, openXmlItemTypeName) = GetTypeOpenXmlItemInfo(typeSymbol);

      var fullyQualifiedTypeName = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      source.AppendLine($"    RegisterForType(typeof({fullyQualifiedTypeName}), {ToNullableStringLiteral(xmlRootName)}, {ToNullableStringLiteral(xmlRootNamespace)}, {ToNullableStringLiteral(loadMethodName)}, {ToNullableStringLiteral(updateMethodName)}, {ToLowerInvariant(hasDirectAccess)}, {ToLowerInvariant(isLazyLoad)}, {openXmlItemAttributeCount}, {ToTypeOfLiteral(openXmlItemTypeName)}, new Dictionary<string, GeneratedPropertyFlags>(System.StringComparer.Ordinal)");
      source.AppendLine("    {");

      foreach (var propertyInfo in propertyInfos)
      {
        source.AppendLine($"      [\"{Escape(propertyInfo.Name)}\"] = new GeneratedPropertyFlags");
        source.AppendLine("      {");
        source.AppendLine($"        IsSerializable = {ToLowerInvariant(propertyInfo.IsSerializable)},");
        source.AppendLine($"        IsDataMember = {ToLowerInvariant(propertyInfo.IsDataMember)},");
        source.AppendLine($"        IsXmlAttribute = {ToLowerInvariant(propertyInfo.IsXmlAttribute)},");
        source.AppendLine($"        IsXmlElement = {ToLowerInvariant(propertyInfo.IsXmlElement)},");
        source.AppendLine($"        IsXmlIgnore = {ToLowerInvariant(propertyInfo.IsXmlIgnore)},");
        source.AppendLine($"        IsXmlArray = {ToLowerInvariant(propertyInfo.IsXmlArray)},");
        source.AppendLine($"        IsContentProperty = {ToLowerInvariant(propertyInfo.IsContentProperty)},");
        source.AppendLine($"        IsNotMapped = {ToLowerInvariant(propertyInfo.IsNotMapped)},");
        source.AppendLine($"        OpenXmlPropertyName = {ToNullableStringLiteral(propertyInfo.OpenXmlPropertyName)},");
        source.AppendLine($"        OpenXmlPropertyDirectAccess = {ToLowerInvariant(propertyInfo.OpenXmlPropertyDirectAccess)},");
        source.AppendLine($"        OpenXmlElementType = {ToTypeOfLiteral(propertyInfo.OpenXmlElementTypeName)},");
        source.AppendLine($"        OpenXmlElementCollectionType = {ToTypeOfLiteral(propertyInfo.OpenXmlElementCollectionTypeName)},");
        source.AppendLine($"        OpenXmlItemType = {ToTypeOfLiteral(propertyInfo.OpenXmlItemTypeName)},");
        source.AppendLine($"        XmlName = {ToNullableStringLiteral(propertyInfo.XmlName)},");
        source.AppendLine($"        MeasureUnitValue = {ToNullableIntLiteral(propertyInfo.MeasureUnitValue)},");
        source.AppendLine($"        LoadMethodName = {ToNullableStringLiteral(propertyInfo.LoadMethodName)},");
        source.AppendLine($"        UpdateMethodName = {ToNullableStringLiteral(propertyInfo.UpdateMethodName)}");
        source.AppendLine("      },");
      }

      source.AppendLine("    });");
    }

    source.AppendLine("  }");
    source.AppendLine();
    source.AppendLine("  private static void RegisterForType(global::System.Type modelType, string? xmlRootName, string? xmlRootNamespace, string? loadMethodName, string? updateMethodName, bool hasDirectAccess, bool isLazyLoad, int openXmlItemAttributeCount, global::System.Type? openXmlItemType, Dictionary<string, GeneratedPropertyFlags> flagsByName)");
    source.AppendLine("  {");
    source.AppendLine("    var reflectionProperties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);");
    source.AppendLine("    var modelProperties = new List<global::DocumentModel.ModelPropertyInfo>(reflectionProperties.Length);");
    source.AppendLine("    foreach (var reflectionProperty in reflectionProperties)");
    source.AppendLine("    {");
    source.AppendLine("      var modelPropertyInfo = new global::DocumentModel.ModelPropertyInfo(reflectionProperty);");
    source.AppendLine("      if (flagsByName.TryGetValue(reflectionProperty.Name, out var flags))");
    source.AppendLine("      {");
    source.AppendLine("        modelPropertyInfo.IsSerializable = flags.IsSerializable;");
    source.AppendLine("        modelPropertyInfo.IsDataMember = flags.IsDataMember;");
    source.AppendLine("        modelPropertyInfo.IsXmlAttribute = flags.IsXmlAttribute;");
    source.AppendLine("        modelPropertyInfo.IsXmlElement = flags.IsXmlElement;");
    source.AppendLine("        modelPropertyInfo.IsXmlIgnore = flags.IsXmlIgnore;");
    source.AppendLine("        modelPropertyInfo.IsXmlArray = flags.IsXmlArray;");
    source.AppendLine("        modelPropertyInfo.IsContentProperty = flags.IsContentProperty;");
    source.AppendLine("        modelPropertyInfo.IsNotMapped = flags.IsNotMapped;");
    source.AppendLine("        modelPropertyInfo.OpenXmlPropertyName = flags.OpenXmlPropertyName;");
    source.AppendLine("        modelPropertyInfo.OpenXmlPropertyDirectAccess = flags.OpenXmlPropertyDirectAccess;");
    source.AppendLine("        modelPropertyInfo.OpenXmlElementType = flags.OpenXmlElementType;");
    source.AppendLine("        modelPropertyInfo.OpenXmlElementCollectionType = flags.OpenXmlElementCollectionType;");
    source.AppendLine("        modelPropertyInfo.OpenXmlItemType = flags.OpenXmlItemType;");
    source.AppendLine("        modelPropertyInfo.XmlName = flags.XmlName;");
    source.AppendLine("        if (flags.MeasureUnitValue.HasValue)");
    source.AppendLine("          modelPropertyInfo.MeasureUnit = (global::DocumentModel.MeasureUnit)flags.MeasureUnitValue.Value;");
    source.AppendLine("        if (flags.LoadMethodName != null)");
    source.AppendLine("        {");
    source.AppendLine("          modelPropertyInfo.LoadMethod = modelType.GetMethod(flags.LoadMethodName,");
    source.AppendLine("            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);");
    source.AppendLine("        }");
    source.AppendLine("        if (flags.UpdateMethodName != null)");
    source.AppendLine("        {");
    source.AppendLine("          modelPropertyInfo.UpdateMethod = modelType.GetMethod(flags.UpdateMethodName,");
    source.AppendLine("            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);");
    source.AppendLine("        }");
    source.AppendLine("      }");
    source.AppendLine("      modelProperties.Add(modelPropertyInfo);");
    source.AppendLine("    }");
    source.AppendLine();
    source.AppendLine("    global::DocumentModel.ModelTypeRegistry.Register(modelType, modelProperties.ToArray(), xmlRootName, xmlRootNamespace, loadMethodName, updateMethodName, hasDirectAccess, isLazyLoad, openXmlItemAttributeCount, openXmlItemType);");
    source.AppendLine("  }");
    source.AppendLine();
    source.AppendLine("  private sealed class GeneratedPropertyFlags");
    source.AppendLine("  {");
    source.AppendLine("    public bool IsSerializable { get; init; }");
    source.AppendLine("    public bool IsDataMember { get; init; }");
    source.AppendLine("    public bool IsXmlAttribute { get; init; }");
    source.AppendLine("    public bool IsXmlElement { get; init; }");
    source.AppendLine("    public bool IsXmlIgnore { get; init; }");
    source.AppendLine("    public bool IsXmlArray { get; init; }");
    source.AppendLine("    public bool IsContentProperty { get; init; }");
    source.AppendLine("    public bool IsNotMapped { get; init; }");
    source.AppendLine("    public string? OpenXmlPropertyName { get; init; }");
    source.AppendLine("    public bool OpenXmlPropertyDirectAccess { get; init; }");
    source.AppendLine("    public global::System.Type? OpenXmlElementType { get; init; }");
    source.AppendLine("    public global::System.Type? OpenXmlElementCollectionType { get; init; }");
    source.AppendLine("    public global::System.Type? OpenXmlItemType { get; init; }");
    source.AppendLine("    public string? XmlName { get; init; }");
    source.AppendLine("    public int? MeasureUnitValue { get; init; }");
    source.AppendLine("    public string? LoadMethodName { get; init; }");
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

      generated.IsNotMapped = HasPropertyAttribute(property, "System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute");
      generated.IsXmlIgnore = HasPropertyAttribute(property, "System.Xml.Serialization.XmlIgnoreAttribute");
      generated.IsDataMember = HasPropertyAttribute(property, "System.Runtime.Serialization.DataMemberAttribute");
      var (openXmlPropertyName, openXmlPropertyDirectAccess) = GetOpenXmlPropertyInfo(property);
      generated.OpenXmlPropertyName = openXmlPropertyName;
      generated.OpenXmlPropertyDirectAccess = openXmlPropertyDirectAccess;
      generated.OpenXmlElementCollectionTypeName = GetOpenXmlElementCollectionTypeName(property);
      generated.OpenXmlItemTypeName = GetOpenXmlItemTypeName(property);

      var isSerializable = IsSerializableProperty(property, generated.IsXmlIgnore, generated.IsDataMember);
      if (contentPropertyName is not null && property.Name == contentPropertyName)
      {
        generated.IsContentProperty = true;
        isSerializable = true;
      }

      generated.IsSerializable = isSerializable;

      if (generated.IsSerializable && !generated.IsXmlIgnore && !generated.IsContentProperty)
      {
        generated.MeasureUnitValue = GetMeasureUnitValue(property);
        generated.LoadMethodName = GetLoadMethodName(property);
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

  private static bool IsSerializableProperty(IPropertySymbol property, bool hasXmlIgnore, bool hasDataMember)
  {
    var canRead = property.GetMethod is not null;
    var canWrite = property.SetMethod is not null;
    var isIndexer = property.Parameters.Length > 0;
    var isEnumerable = IsEnumerable(property.Type);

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

  private static string? GetLoadMethodName(IPropertySymbol property)
  {
    if (!TryFindPropertyAttribute(property, "DocumentModel.OpenXmlLoadDataAttribute", out var loadMethodAttribute) ||
        loadMethodAttribute is null || loadMethodAttribute.ConstructorArguments.Length == 0)
      return null;

    return loadMethodAttribute.ConstructorArguments[0].Value as string;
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
      if (IsAttributeMatch(attribute, attributeMetadataName))
        return true;
    }

    return false;
  }

  private static bool HasPropertyAttribute(IPropertySymbol property, string attributeMetadataName)
    => TryFindPropertyAttribute(property, attributeMetadataName, out _);

  private static bool TryFindPropertyAttribute(IPropertySymbol property, string attributeMetadataName, out AttributeData? attribute)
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

  private static bool IsAttributeMatch(AttributeData attribute, string attributeMetadataName)
  {
    var attributeClass = attribute.AttributeClass;
    if (attributeClass is null)
      return false;

    if (attributeClass.ToDisplayString() == attributeMetadataName)
      return true;

    if (attributeClass.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) == $"global::{attributeMetadataName}")
      return true;

    var lastDot = attributeMetadataName.LastIndexOf('.');
    var expectedNamespace = lastDot >= 0 ? attributeMetadataName.Substring(0, lastDot) : string.Empty;
    var expectedName = lastDot >= 0 ? attributeMetadataName.Substring(lastDot + 1) : attributeMetadataName;

    return attributeClass.Name == expectedName &&
           attributeClass.ContainingNamespace?.ToDisplayString() == expectedNamespace;
  }

  private static bool TryGetXmlAttributeName(IPropertySymbol property, out string? xmlName)
    => TryGetXmlName(property, "System.Xml.Serialization.XmlAttributeAttribute", "AttributeName", out xmlName);

  private static bool TryGetXmlElementName(IPropertySymbol property, out string? xmlName)
    => TryGetXmlName(property, "System.Xml.Serialization.XmlElementAttribute", "ElementName", out xmlName);

  private static string? GetOpenXmlElementTypeName(IPropertySymbol property)
  {
    if (!TryFindPropertyAttribute(property, "DocumentModel.OpenXmlElementAttribute", out var attribute) ||
        attribute is null || attribute.ConstructorArguments.Length == 0)
      return null;

    if (attribute.ConstructorArguments[0].Value is ITypeSymbol typeSymbol)
      return typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    return null;
  }

  private static (string? ElementName, string? Namespace) GetTypeXmlRootInfo(INamedTypeSymbol typeSymbol)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      var xmlRootAttribute = current.GetAttributes()
        .FirstOrDefault(item => IsAttributeMatch(item, "System.Xml.Serialization.XmlRootAttribute"));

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
          if (argument.Key == "ElementName" && argument.Value.Value is string namedElementName &&
              !string.IsNullOrEmpty(namedElementName))
            elementName = namedElementName;
          else if (argument.Key == "Namespace" && argument.Value.Value is string namedNamespace &&
                   !string.IsNullOrEmpty(namedNamespace))
            xmlNamespace = namedNamespace;
        }

        return (elementName, xmlNamespace);
      }

      current = current.BaseType;
    }

    return (null, null);
  }

  private static string? GetTypeLoadMethodName(INamedTypeSymbol typeSymbol)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      var loadMethodAttribute = current.GetAttributes()
        .FirstOrDefault(item => IsAttributeMatch(item, "DocumentModel.OpenXmlLoadDataAttribute"));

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

  private static bool GetTypeAttributeEnabled(INamedTypeSymbol typeSymbol, string attributeMetadataName)
  {
    var current = typeSymbol;
    while (current is not null)
    {
      foreach (var attribute in current.GetAttributes())
      {
        if (!IsAttributeMatch(attribute, attributeMetadataName))
          continue;

        if (attribute.ConstructorArguments.Length > 0 && attribute.ConstructorArguments[0].Value is bool constructorBool)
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

  private static string? GetOpenXmlElementCollectionTypeName(IPropertySymbol property)
  {
    if (!TryFindPropertyAttribute(property, "DocumentModel.OpenXmlElementCollectionAttribute", out var attribute) ||
        attribute is null || attribute.ConstructorArguments.Length == 0)
      return null;

    if (attribute.ConstructorArguments[0].Value is ITypeSymbol typeSymbol)
      return typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    return null;
  }

  private static string? GetOpenXmlItemTypeName(IPropertySymbol property)
  {
    var propertyType = property.Type as INamedTypeSymbol;
    if (propertyType is null)
      return null;

    var (_, typeName) = GetTypeOpenXmlItemInfo(propertyType);
    return typeName;
  }

  private static (string? PropertyName, bool DirectAccess) GetOpenXmlPropertyInfo(IPropertySymbol property)
  {
    if (!TryFindPropertyAttribute(property, "DocumentModel.OpenXmlPropertyAttribute", out var attribute) ||
        attribute is null)
      return (null, false);

    string? propertyName = null;
    if (attribute.ConstructorArguments.Length == 1 && attribute.ConstructorArguments[0].Value is string oneArgName)
      propertyName = oneArgName;
    else if (attribute.ConstructorArguments.Length >= 2 && attribute.ConstructorArguments[1].Value is string twoArgName)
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

  private static (int Count, string? OpenXmlItemTypeName) GetTypeOpenXmlItemInfo(INamedTypeSymbol typeSymbol)
  {
    var attrs = typeSymbol.GetAttributes()
      .Where(item => item.AttributeClass?.ToDisplayString() == "DocumentModel.OpenXmlItemAttribute")
      .ToArray();

    if (attrs.Length == 0)
      return (0, null);

    string? typeName = null;
    if (attrs[0].ConstructorArguments.Length > 0 && attrs[0].ConstructorArguments[0].Value is ITypeSymbol itemType)
      typeName = itemType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    return (attrs.Length, typeName);
  }

  private static bool TryGetXmlArrayName(IPropertySymbol property, out string? xmlName)
    => TryGetXmlName(property, "System.Xml.Serialization.XmlArrayAttribute", "ElementName", out xmlName);

  private static bool TryGetXmlName(IPropertySymbol property, string attributeMetadataName, string xmlNamePropertyName, out string? xmlName)
  {
    xmlName = null;

    if (!TryFindPropertyAttribute(property, attributeMetadataName, out var attribute) || attribute is null)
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
    public bool IsDataMember { get; set; }
    public bool IsXmlAttribute { get; set; }
    public bool IsXmlElement { get; set; }
    public bool IsXmlIgnore { get; set; }
    public bool IsXmlArray { get; set; }
    public bool IsContentProperty { get; set; }
    public bool IsNotMapped { get; set; }
    public string? OpenXmlPropertyName { get; set; }
    public bool OpenXmlPropertyDirectAccess { get; set; }
    public string? OpenXmlElementTypeName { get; set; }
    public string? OpenXmlElementCollectionTypeName { get; set; }
    public string? OpenXmlItemTypeName { get; set; }
    public string? XmlName { get; set; }
    public int? MeasureUnitValue { get; set; }
    public string? LoadMethodName { get; set; }
    public string? UpdateMethodName { get; set; }
  }
}
