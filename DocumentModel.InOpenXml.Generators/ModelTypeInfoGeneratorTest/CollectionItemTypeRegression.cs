using System.Collections;
using System.Reflection;

using DocumentFormat.OpenXml.Wordprocessing;
using DocumentModel;
using DocumentModel.InOpenXml.Generators;
using DocumentModel.OpenXml;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

internal static class CollectionItemTypeRegression
{
  public static void Run()
  {
    const string source = """
      using System.Collections.Generic;
      using DocumentFormat.OpenXml.Wordprocessing;
      public class GeneratedRuns : List<Run> { }
      public class GeneratedDerivedRuns : GeneratedRuns { }
      public class GenericRuns<T> : List<T> { }
      public class MultipleCollections : List<int>, ICollection<string>
      {
        void ICollection<string>.Add(string item) { }
        bool ICollection<string>.Contains(string item) => false;
        void ICollection<string>.CopyTo(string[] array, int index) { }
        bool ICollection<string>.Remove(string item) => false;
        bool ICollection<string>.IsReadOnly => false;
        IEnumerator<string> IEnumerable<string>.GetEnumerator() => ((IEnumerable<string>)new List<string>()).GetEnumerator();
      }
      public class NotACollection { public string Name { get; set; } = ""; }
      public class Holder { public GeneratedRuns Items { get; set; } = new(); }
      public class GenericHolder { public GenericRuns<Run> Items { get; set; } = new(); }
      public class PolymorphicHolder { public List<Run> Items { get; set; } = new GeneratedRuns(); }
      """;
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
      .Split(Path.PathSeparator)
      .Concat(new[] { typeof(ModelTypeInfo).Assembly.Location, typeof(OpenXmlTypeAttribute).Assembly.Location,
        typeof(Run).Assembly.Location, typeof(DocumentFormat.OpenXml.OpenXmlElement).Assembly.Location })
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("CollectionItemTypeRegressionInput",
      [CSharpSyntaxTree.ParseText(source)], references,
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    GeneratorDriver driver = CSharpGeneratorDriver.Create(new ModelTypeInfoGenerator().AsSourceGenerator());
    driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics);
    using var stream = new MemoryStream();
    var result = output.Emit(stream);
    var errors = diagnostics.Concat(result.Diagnostics).Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
    if (errors.Length != 0)
      throw new InvalidOperationException(string.Join(Environment.NewLine, errors.Select(error => error.ToString())));

    var assembly = Assembly.Load(stream.ToArray());
    System.Runtime.CompilerServices.RuntimeHelpers.RunModuleConstructor(assembly.ManifestModule.ModuleHandle);
    foreach (var name in new[] { "GeneratedRuns", "GeneratedDerivedRuns" })
    {
      var type = assembly.GetType(name, true)!;
      if (!ModelTypeRegistry.TryGet(type, out var generated) || !generated.ModelItemTypeInitialized ||
          generated.ModelItemType != typeof(Run) || type.GetModelTypeInfo().ModelItemType != typeof(Run))
        throw new InvalidOperationException($"Generated item metadata is incorrect for {type}.");
    }

    var genericType = assembly.GetType("GenericRuns`1", true)!.MakeGenericType(typeof(Run));
    if (ModelTypeRegistry.TryGet(genericType, out _) || genericType.GetModelTypeInfo().ModelItemType != typeof(Run))
      throw new InvalidOperationException("Generic collection fallback is incorrect.");
    if (assembly.GetType("NotACollection", true)!.GetModelTypeInfo().ModelItemType != null)
      throw new InvalidOperationException("Non-collection has an item type.");
    var multipleType = assembly.GetType("MultipleCollections", true)!;
    var expectedItemType = multipleType.GetInterfaces().First(i =>
      i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICollection<>)).GetGenericArguments()[0];
    if (!ModelTypeRegistry.TryGet(multipleType, out var multiple) || multiple.ModelItemTypeInitialized ||
        multipleType.GetModelTypeInfo().ModelItemType != expectedItemType)
      throw new InvalidOperationException("Multiple collection interface fallback is incorrect.");
    ModelTypeRegistry.Register(typeof(LegacyCollection), [], null, null, null, null,
      false, false, false, [], 0, null, null);
    if (typeof(LegacyCollection).GetModelTypeInfo().ModelItemType != typeof(int))
      throw new InvalidOperationException("Legacy registrar fallback is incorrect.");

    foreach (var holderName in new[] { "Holder", "GenericHolder", "PolymorphicHolder" })
    {
      var holderType = assembly.GetType(holderName, true)!;
      var holder = Activator.CreateInstance(holderType)!;
      var property = new ModelPropertyInfo(holderType.GetProperty("Items")!)
      {
        OpenXmlElementCollectionType = typeof(Run)
      };
      var items = (IList)property.GetValue(holder)!;
      items.Add(new Run(new Text("old")));
      var paragraph = new Paragraph(new Run(new Text("first")), new Run(new Text("second")));
      if (!OpenXmlModelConverter.TryLoadProperty(holder, property, paragraph) || items.Count != 2 ||
          ((Run)items[0]!).InnerText != "first" || ((Run)items[1]!).InnerText != "second")
        throw new InvalidOperationException($"Collection loading failed for {holderName}.");
      paragraph = new Paragraph(new Run(new Text("replacement")));
      OpenXmlModelConverter.TryLoadProperty(holder, property, paragraph);
      if (items.Count != 1 || ((Run)items[0]!).InnerText != "replacement")
        throw new InvalidOperationException($"Collection reload failed for {holderName}.");
    }
    Console.WriteLine("Collection item metadata regression checks passed.");
  }

  private sealed class LegacyCollection : List<int> { }
}
