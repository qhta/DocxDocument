using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;

namespace DocumentModel.GenerateEnumValuesMapping;

[Generator]
public sealed class EnumValuesMappingGenerator : IIncrementalGenerator
{
  public void Initialize(IncrementalGeneratorInitializationContext context)
  {
    context.RegisterSourceOutput(context.CompilationProvider, static (sourceContext, compilation) =>
      sourceContext.AddSource("GeneratedEnumValuesMapping.g.cs", BuildGeneratedEnumValuesMappingSource(compilation)));
  }

  private static string BuildGeneratedEnumValuesMappingSource(Compilation compilation)
  {
    if (compilation.GetTypeByMetadataName("DocumentModel.OpenXml.EnumTypeConverter") is null)
      return "// EnumTypeConverter not present in this compilation.";

    var mappings = GetGeneratedEnumValuesMappings(compilation);

    var source = new StringBuilder();
    source.AppendLine("#nullable enable");
    source.AppendLine("#pragma warning disable CS0612, CS0618");
    source.AppendLine();
    source.AppendLine("namespace DocumentModel.OpenXml;");
    source.AppendLine();
    source.AppendLine("public static partial class EnumTypeConverter");
    source.AppendLine("{");
    source.AppendLine("  private static partial void RegisterGeneratedEnumValues()");
    source.AppendLine("  {");

    var assemblies = new List<IAssemblySymbol> { compilation.Assembly };
    assemblies.AddRange(compilation.SourceModule.ReferencedAssemblySymbols.Where(item => item.Name.StartsWith("DocumentModel", StringComparison.Ordinal)));
    foreach (var assembly in assemblies)
    {
      var representative = EnumerateEnumSymbols(assembly.GlobalNamespace)
        .FirstOrDefault(symbol => compilation.IsSymbolAccessibleWithin(symbol, compilation.Assembly) && !HasGenericContainingType(symbol));
      if (representative != null)
        source.AppendLine($"    RegisterEnumAssembly(typeof({representative.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}).Assembly);");
    }

    foreach (var grouped in mappings.GroupBy(item => new { item.ModelEnumTypeName, item.OpenXmlEnumTypeName }))
    {
      source.AppendLine("    {");
      source.AppendLine("      var enumValuesMap = new EnumValuesMap();");
      foreach (var item in grouped)
      {
        source.AppendLine($"      enumValuesMap.Add({item.ModelEnumValueLiteral}, {item.OpenXmlEnumValueLiteral});");
        if (item.IsDefault)
        {
          source.AppendLine($"      enumValuesMap.DefaultModelEnumValue = {item.ModelEnumValueLiteral};");
          source.AppendLine($"      enumValuesMap.DefaultOpenXmlEnumValue = {item.OpenXmlEnumValueLiteral};");
        }
      }

      source.AppendLine($"      mappingEnumValues[(typeof({grouped.Key.ModelEnumTypeName}), typeof({grouped.Key.OpenXmlEnumTypeName}))] = enumValuesMap;");
      source.AppendLine("    }");
    }

    source.AppendLine("  }");
    source.AppendLine("}");
    return source.ToString();
  }

  private static bool HasGenericContainingType(INamedTypeSymbol symbol)
  {
    for (var containingType = symbol.ContainingType; containingType != null; containingType = containingType.ContainingType)
    {
      if (containingType.IsGenericType)
        return true;
    }
    return false;
  }

  private static IReadOnlyList<GeneratedEnumValuesMapItem> GetGeneratedEnumValuesMappings(Compilation compilation)
  {
    var assemblies = new List<IAssemblySymbol> { compilation.Assembly };
    assemblies.AddRange(compilation.SourceModule.ReferencedAssemblySymbols.Where(item => item.Name.StartsWith("DocumentModel", StringComparison.Ordinal)));

    var enumSymbols = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
    foreach (var assembly in assemblies)
    {
      foreach (var enumSymbol in EnumerateEnumSymbols(assembly.GlobalNamespace))
        enumSymbols.Add(enumSymbol);
    }

    var result = new Dictionary<(string ModelEnumTypeName, string OpenXmlEnumTypeName, string ModelEnumValueLiteral), GeneratedEnumValuesMapItem>();
    foreach (var enumSymbol in enumSymbols)
    {
      var modelEnumTypeName = enumSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      var openXmlTypes = GetOpenXmlTypesForEnum(enumSymbol);
      if (openXmlTypes.Count == 0)
        continue;

      foreach (var enumField in enumSymbol.GetMembers().OfType<IFieldSymbol>())
      {
        if (!enumField.HasConstantValue)
          continue;

        var modelEnumValueLiteral = $"{modelEnumTypeName}.{enumField.Name}";
        foreach (var openXmlType in openXmlTypes)
        {
          var openXmlEnumValue = ResolveOpenXmlEnumValue(enumField, openXmlType);
          if (openXmlEnumValue is null)
            continue;

          var key = (modelEnumTypeName, openXmlType.TypeName, modelEnumValueLiteral);
          result[key] = new GeneratedEnumValuesMapItem
          {
            ModelEnumTypeName = modelEnumTypeName,
            OpenXmlEnumTypeName = openXmlType.TypeName,
            ModelEnumValueLiteral = modelEnumValueLiteral,
            OpenXmlEnumValueLiteral = openXmlEnumValue.ValueValueLiteral,
            IsDefault = openXmlEnumValue.IsDefault
          };
        }
      }
    }

    return result.Values
      .OrderBy(item => item.ModelEnumTypeName)
      .ThenBy(item => item.OpenXmlEnumTypeName)
      .ThenBy(item => item.ModelEnumValueLiteral)
      .ToList();
  }

  private static IReadOnlyList<GeneratedEnumTypeTarget> GetOpenXmlTypesForEnum(INamedTypeSymbol enumSymbol)
  {
    var result = new List<GeneratedEnumTypeTarget>();
    var seen = new HashSet<string>(StringComparer.Ordinal);

    foreach (var attribute in enumSymbol.GetAttributes())
    {
      if (!IsAttributeMatch(attribute, "DocumentModel.OpenXmlEnumTypeAttribute") 
          &&
          !IsAttributeMatch(attribute, "DocumentModel.OpenXmlTypeAttribute"))
        continue;

      if (attribute.ConstructorArguments.Length == 0)
        continue;
      if (attribute.ConstructorArguments[0].Value is not ITypeSymbol typeSymbol)
        continue;

      var typeName = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      if (!seen.Add(typeName))
        continue;

      result.Add(new GeneratedEnumTypeTarget(typeName, typeSymbol as INamedTypeSymbol));
    }

    return result;
  }

  private static GeneratedEnumValueTarget? ResolveOpenXmlEnumValue(IFieldSymbol enumField, GeneratedEnumTypeTarget openXmlType)
  {
    OpenXmlEnumValueAttributeData? matchedAttribute = null;
    foreach (var attribute in enumField.GetAttributes())
    {
      if (!IsAttributeMatch(attribute, "DocumentModel.OpenXmlEnumValueAttribute"))
        continue;

      var parsed = ParseOpenXmlEnumValueAttribute(attribute);
      if (parsed is null)
        continue;

      if (parsed.EnumTypeName is null || parsed.EnumTypeName == openXmlType.TypeName)
      {
        matchedAttribute = parsed;
        break;
      }
    }

    var mappedName = matchedAttribute?.EnumValueName;
    var isDefault = matchedAttribute?.IsDefault ?? false;
    if (string.IsNullOrEmpty(mappedName))
      mappedName = GetOpenXmlPropertyAttributeName(enumField);
    if (string.IsNullOrEmpty(mappedName))
      mappedName = enumField.Name;
    if (string.IsNullOrEmpty(mappedName))
      return null;

    if (openXmlType.TypeSymbol is null)
      return null;

    var hasMember = openXmlType.TypeSymbol.GetMembers(mappedName!)
      .Any(member => member.IsStatic && (member is IFieldSymbol || member is IPropertySymbol));
    if (!hasMember)
      return null;

    return new GeneratedEnumValueTarget($"{openXmlType.TypeName}.{mappedName}", isDefault);
  }

  private static string? GetOpenXmlPropertyAttributeName(IFieldSymbol enumField)
  {
    var openXmlPropertyAttribute = enumField.GetAttributes()
      .FirstOrDefault(attribute => IsAttributeMatch(attribute, "DocumentModel.OpenXmlPropertyAttribute"));
    if (openXmlPropertyAttribute is null)
      return null;

    if (openXmlPropertyAttribute.ConstructorArguments.Length == 1 &&
        openXmlPropertyAttribute.ConstructorArguments[0].Value is string propertyName)
      return propertyName;

    if (openXmlPropertyAttribute.ConstructorArguments.Length >= 2 &&
        openXmlPropertyAttribute.ConstructorArguments[1].Value is string typedPropertyName)
      return typedPropertyName;

    return null;
  }

  private static OpenXmlEnumValueAttributeData? ParseOpenXmlEnumValueAttribute(AttributeData attribute)
  {
    string? enumTypeName = null;
    string? enumValueName = null;
    var isDefault = false;

    if (attribute.ConstructorArguments.Length > 0)
    {
      var firstArg = attribute.ConstructorArguments[0];
      if (firstArg.Value is ITypeSymbol enumType)
        enumTypeName = enumType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      else if (firstArg.Value is string firstName)
        enumValueName = firstName;
    }

    if (attribute.ConstructorArguments.Length > 1)
    {
      var secondArg = attribute.ConstructorArguments[1];
      if (secondArg.Value is string secondName)
        enumValueName = secondName;
    }

    foreach (var namedArgument in attribute.NamedArguments)
    {
      if (namedArgument.Key == "EnumType" && namedArgument.Value.Value is ITypeSymbol enumType)
        enumTypeName = enumType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      else if (namedArgument.Key == "EnumValueName" && namedArgument.Value.Value is string namedEnumValue)
        enumValueName = namedEnumValue;
      else if (namedArgument.Key == "IsDefault" && namedArgument.Value.Value is bool namedIsDefault)
        isDefault = namedIsDefault;
    }

    return new OpenXmlEnumValueAttributeData(enumTypeName, enumValueName, isDefault);
  }

  private static IEnumerable<INamedTypeSymbol> EnumerateEnumSymbols(INamespaceSymbol namespaceSymbol)
  {
    foreach (var nestedType in namespaceSymbol.GetTypeMembers())
    {
      foreach (var typeSymbol in EnumerateTypeAndNestedTypes(nestedType))
      {
        if (typeSymbol.TypeKind == TypeKind.Enum)
          yield return typeSymbol;
      }
    }

    foreach (var nestedNamespace in namespaceSymbol.GetNamespaceMembers())
    {
      foreach (var enumSymbol in EnumerateEnumSymbols(nestedNamespace))
        yield return enumSymbol;
    }
  }

  private static IEnumerable<INamedTypeSymbol> EnumerateTypeAndNestedTypes(INamedTypeSymbol typeSymbol)
  {
    yield return typeSymbol;
    foreach (var nestedType in typeSymbol.GetTypeMembers())
    {
      foreach (var item in EnumerateTypeAndNestedTypes(nestedType))
        yield return item;
    }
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

  private sealed class GeneratedEnumValuesMapItem
  {
    public string ModelEnumTypeName { get; set; } = string.Empty;
    public string OpenXmlEnumTypeName { get; set; } = string.Empty;
    public string ModelEnumValueLiteral { get; set; } = string.Empty;
    public string OpenXmlEnumValueLiteral { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
  }

  private sealed record GeneratedEnumTypeTarget(string TypeName, INamedTypeSymbol? TypeSymbol);

  private sealed record GeneratedEnumValueTarget(string ValueValueLiteral, bool IsDefault);

  private sealed record OpenXmlEnumValueAttributeData(string? EnumTypeName, string? EnumValueName, bool IsDefault);
}
