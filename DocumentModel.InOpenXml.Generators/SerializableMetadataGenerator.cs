using System.Collections.Generic;
using System.Linq;
using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DocumentModel.InOpenXml.Generators;

[Generator]
public sealed class SerializableMetadataGenerator : IIncrementalGenerator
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
    source.AppendLine("using System.Runtime.CompilerServices;");
    source.AppendLine();
    source.AppendLine("namespace DocumentModel.Generated;");
    source.AppendLine();
    source.AppendLine("internal static class GeneratedSerializableMetadataRegistrar");
    source.AppendLine("{");
    source.AppendLine("  [ModuleInitializer]");
    source.AppendLine("  internal static void Register()");
    source.AppendLine("  {");

    foreach (var typeSymbol in uniqueSymbols.OrderBy(item => item.ToDisplayString()))
    {
      if (typeSymbol.TypeKind != TypeKind.Class)
        continue;

      if (typeSymbol.IsGenericType || ContainsTypeParameter(typeSymbol))
        continue;

      var contentPropertyName = GetContentPropertyName(typeSymbol);
      var serializableProperties = GetSerializableProperties(typeSymbol, contentPropertyName).ToArray();
      if (serializableProperties.Length == 0)
        continue;

      var attributePropertyNames = new List<string>();
      var elementPropertyNames = new List<string>();

      foreach (var property in serializableProperties)
      {
        if (contentPropertyName is not null && property.Name == contentPropertyName)
          continue;

        if (HasAttribute(property, "System.Xml.Serialization.XmlAttributeAttribute"))
        {
          attributePropertyNames.Add(property.Name);
          continue;
        }

        // Preserve current runtime behavior from OpenXmlTypeMap.
        if (HasAttribute(property, "System.Xml.Serialization.XmlElementAttribute"))
        {
          attributePropertyNames.Add(property.Name);
          continue;
        }

        if (IsSimpleType(property.Type))
          attributePropertyNames.Add(property.Name);
        else
          elementPropertyNames.Add(property.Name);
      }

      var fullyQualifiedTypeName = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
      source.AppendLine($"    global::DocumentModel.OpenXmlSerializableRegistry.Register(typeof({fullyQualifiedTypeName}),");
      source.AppendLine($"      {ToStringArrayExpression(serializableProperties.Select(item => item.Name))},");
      source.AppendLine($"      {ToStringArrayExpression(attributePropertyNames)},");
      source.AppendLine($"      {ToStringArrayExpression(elementPropertyNames)},");
      source.AppendLine(contentPropertyName is null
        ? "      null);"
        : $"      \"{Escape(contentPropertyName)}\");");
    }

    source.AppendLine("  }");
    source.AppendLine("}");

    context.AddSource("GeneratedSerializableMetadataRegistrar.g.cs", source.ToString());
  }

  private static IEnumerable<IPropertySymbol> GetSerializableProperties(INamedTypeSymbol typeSymbol, string? contentPropertyName)
  {
    foreach (var property in typeSymbol.GetMembers().OfType<IPropertySymbol>())
    {
      var canRead = property.GetMethod is not null;
      var canWrite = property.SetMethod is not null;
      var isIndexer = property.Parameters.Length > 0;
      var isEnumerable = IsEnumerable(property.Type);
      var hasIgnore = HasAttribute(property, "System.Xml.Serialization.XmlIgnoreAttribute");
      var hasDataMember = HasAttribute(property, "System.Runtime.Serialization.DataMemberAttribute");
      var isContentProperty = contentPropertyName is not null && property.Name == contentPropertyName;

      if (canRead && (canWrite || isEnumerable) && !isIndexer && !hasIgnore && (hasDataMember || isContentProperty))
        yield return property;
    }
  }

  private static string? GetContentPropertyName(INamedTypeSymbol typeSymbol)
  {
    var contentPropertyAttribute = typeSymbol.GetAttributes()
      .FirstOrDefault(item => item.AttributeClass?.ToDisplayString() == "DocumentModel.Attributes.ContentPropertyAttribute");

    if (contentPropertyAttribute is null)
      return null;

    foreach (var argument in contentPropertyAttribute.NamedArguments)
    {
      if (argument.Key == "PropertyName" && argument.Value.Value is string propertyName)
        return propertyName;
    }

    if (contentPropertyAttribute.ConstructorArguments.Length > 0
        && contentPropertyAttribute.ConstructorArguments[0].Value is string constructorPropertyName)
      return constructorPropertyName;

    return null;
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

  private static bool ContainsTypeParameter(INamedTypeSymbol type)
  {
    if (type.ContainingType is null)
      return false;

    if (type.ContainingType.IsGenericType)
      return true;

    return ContainsTypeParameter(type.ContainingType);
  }

  private static string ToStringArrayExpression(IEnumerable<string> values)
  {
    var list = values.ToArray();
    if (list.Length == 0)
      return "System.Array.Empty<string>()";

    return $"new string[] {{ {JoinAsQuotedStrings(list)} }}";
  }

  private static string JoinAsQuotedStrings(IEnumerable<string> values)
    => string.Join(", ", values.Select(item => $"\"{Escape(item)}\""));

  private static string Escape(string value)
    => value.Replace("\\", "\\\\").Replace("\"", "\\\"");
}
