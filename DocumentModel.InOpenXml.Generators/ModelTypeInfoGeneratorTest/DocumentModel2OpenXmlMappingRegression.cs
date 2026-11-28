using System.Reflection;

using DocumentModel;
using DocumentModel.InOpenXml.Generators;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

internal static class DocumentModel2OpenXmlMappingRegression
{
  public static void Run()
  {
    const string source = """
      using DocumentModel;

      public class OpenXmlModelA { }
      public class OpenXmlModelB { }

      [OpenXmlType(typeof(OpenXmlModelA))]
      public class DocumentModelA { }

      [OpenXmlType(typeof(OpenXmlModelB))]
      public class DocumentModelB { }

      public class UnmappedDocumentModel { }
      """;

    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
      .Split(Path.PathSeparator)
      .Concat(new[] { typeof(OpenXmlTypeAttribute).Assembly.Location })
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("DocumentModel2OpenXmlMappingRegressionInput",
      [CSharpSyntaxTree.ParseText(source)], references,
      new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    GeneratorDriver driver = CSharpGeneratorDriver.Create(new ModelTypeInfoGenerator().AsSourceGenerator());
    driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics);

    var runResult = driver.GetRunResult();
    var mappingSource = runResult.Results
      .SelectMany(result => result.GeneratedSources)
      .FirstOrDefault(item => item.HintName == "DocumentModel2OpenXmlMapping.g.cs")
      .SourceText
      ?.ToString();

    if (string.IsNullOrEmpty(mappingSource))
      throw new InvalidOperationException("DocumentModel2OpenXmlMapping.g.cs was not generated.");

    foreach (var expected in new[]
    {
      "(\"global::DocumentModelA\", \"global::OpenXmlModelA\")",
      "(\"global::DocumentModelB\", \"global::OpenXmlModelB\")"
    })
    {
      if (!mappingSource.Contains(expected, StringComparison.Ordinal))
        throw new InvalidOperationException($"Generated mapping source is missing {expected}.");
    }

    using var stream = new MemoryStream();
    var emitResult = output.Emit(stream);
    var errors = diagnostics.Concat(emitResult.Diagnostics)
      .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
      .ToArray();
    if (errors.Length != 0)
      throw new InvalidOperationException(string.Join(Environment.NewLine, errors.Select(error => error.ToString())));

    var assembly = Assembly.Load(stream.ToArray());
    var mappingType = assembly.GetType("DocumentModel.Generated.DocumentModel2OpenXmlMapping", true)!;
    var itemsProperty = mappingType.GetProperty("Items", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!;
    var items = (System.Collections.IEnumerable)itemsProperty.GetValue(null)!;
    var mappings = items.Cast<object>().ToArray();
    if (mappings.Length != 2)
      throw new InvalidOperationException($"Expected 2 generated model-to-Open XML mappings, but found {mappings.Length}.");

    var actualMappings = mappings
      .Select(item =>
      {
        var itemType = item.GetType();
        return (
          DocumentModelType: (string)itemType.GetField("Item1")!.GetValue(item)!,
          OpenXmlType: (string)itemType.GetField("Item2")!.GetValue(item)!);
      })
      .OrderBy(item => item.DocumentModelType)
      .ToArray();

    if (actualMappings[0].DocumentModelType != "global::DocumentModelA" ||
        actualMappings[0].OpenXmlType != "global::OpenXmlModelA" ||
        actualMappings[1].DocumentModelType != "global::DocumentModelB" ||
        actualMappings[1].OpenXmlType != "global::OpenXmlModelB")
      throw new InvalidOperationException("Generated DocumentModel2OpenXmlMapping.Items contains incorrect mappings.");

    Console.WriteLine("DocumentModel2OpenXmlMapping generation regression checks passed.");
  }
}
