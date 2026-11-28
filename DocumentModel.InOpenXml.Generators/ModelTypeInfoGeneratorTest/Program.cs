using System.Reflection;

using DocumentModel.InOpenXml.Generators;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

if (args.Length == 1 && args[0] == "--verify-mapping-attributes")
{
  MappingAttributeRegression.Run();
  return 0;
}

if (args.Length == 1 && args[0] == "--verify-collection-item-types")
{
  CollectionItemTypeRegression.Run();
  return 0;
}

if (args.Length == 1 && args[0] == "--verify-data-contract-flags")
{
  DataContractFlagRegression.Run();
  return 0;
}

if (args.Length == 1 && (args[0] == "--verify-document-model-mapping" ||
                         args[0] == "--verify-document-model-mappings" ||
                         args[0] == "--verify-mapping-generation"))
{
  DocumentModel2OpenXmlMappingRegression.Run();
  return 0;
}

const string defaultOutputPath = @"D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml\obj\Generated\DocumentModel.InOpenXml.Generators\DocumentModel.InOpenXml.Generators.ModelTypeInfoGenerator\GeneratedModelTypeInfoRegistrar.g.cs";

var outputPath = args.Length > 0 ? args[0] : defaultOutputPath;

var source = """
namespace Demo;

public class SampleModel
{
  public string Name { get; set; } = string.Empty;
}
""";

var syntaxTree = CSharpSyntaxTree.ParseText(source);
var compilation = CSharpCompilation.Create(
  assemblyName: "GeneratorInput",
  syntaxTrees: [syntaxTree],
  references: GetMetadataReferences(),
  options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

var generator = new ModelTypeInfoGenerator().AsSourceGenerator();
GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);
driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out _, out var diagnostics);

if (diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error))
{
  Console.Error.WriteLine("Generator diagnostics contain errors:");
  foreach (var diagnostic in diagnostics.Where(item => item.Severity == DiagnosticSeverity.Error))
    Console.Error.WriteLine(diagnostic.ToString());

  return 1;
}

var runResult = driver.GetRunResult();
var generatedSource = runResult.Results
  .SelectMany(result => result.GeneratedSources)
  .FirstOrDefault(item => item.HintName == "GeneratedModelTypeInfoRegistrar.g.cs")
  .SourceText
  ?.ToString();

if (string.IsNullOrEmpty(generatedSource))
{
  Console.Error.WriteLine("GeneratedModelTypeInfoRegistrar.g.cs was not generated.");
  return 1;
}

var directory = Path.GetDirectoryName(outputPath);
if (!string.IsNullOrEmpty(directory))
  Directory.CreateDirectory(directory);

File.WriteAllText(outputPath, generatedSource);
Console.WriteLine($"Generated file written to: {outputPath}");
return 0;

static IEnumerable<MetadataReference> GetMetadataReferences()
{
  var assemblies = AppDomain.CurrentDomain.GetAssemblies()
    .Where(assembly => !assembly.IsDynamic && !string.IsNullOrWhiteSpace(assembly.Location))
    .GroupBy(assembly => assembly.Location, StringComparer.OrdinalIgnoreCase)
    .Select(group => group.First())
    .ToList();

  var requiredAssemblies = new[]
  {
    typeof(object).Assembly,
    typeof(Enumerable).Assembly,
    typeof(Attribute).Assembly,
    typeof(System.Runtime.Serialization.DataMemberAttribute).Assembly,
  };

  foreach (var assembly in requiredAssemblies)
  {
    if (assemblies.All(item => !string.Equals(item.Location, assembly.Location, StringComparison.OrdinalIgnoreCase)))
      assemblies.Add(assembly);
  }

  return assemblies.Select(assembly => MetadataReference.CreateFromFile(assembly.Location));
}
