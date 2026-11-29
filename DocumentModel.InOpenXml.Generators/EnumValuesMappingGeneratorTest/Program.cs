using System.Reflection;

using DocumentModel;
using DocumentModel.GenerateEnumValuesMapping;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var source = """
  using System;
  using System.Collections.Generic;
  using DocumentModel;

  namespace OpenXmlFixture
  {
    public sealed class SampleValues
    {
      public static readonly object Alpha = "alpha";
      public static readonly object Beta = "beta";
    }
  }

  namespace DocumentModel.OpenXml
  {
    public static partial class EnumTypeConverter
    {
      public sealed class EnumValuesMap
      {
        private readonly Dictionary<object, object> values = new();
        public object? DefaultModelEnumValue { get; set; }
        public object? DefaultOpenXmlEnumValue { get; set; }
        public int Count => values.Count;
        public void Add(object modelValue, object openXmlValue) => values.Add(modelValue, openXmlValue);
        public bool TryGetValue(object modelValue, out object? openXmlValue) => values.TryGetValue(modelValue, out openXmlValue);
      }

      private static readonly Dictionary<(Type, Type), EnumValuesMap> mappingEnumValues = new();
      private static void RegisterEnumAssembly(System.Reflection.Assembly assembly) { }
      private static partial void RegisterGeneratedEnumValues();
      public static EnumValuesMap GetMap(Type modelType, Type openXmlType)
      {
        RegisterGeneratedEnumValues();
        return mappingEnumValues[(modelType, openXmlType)];
      }
    }
  }

  namespace Fixture
  {
    [OpenXmlEnumType(typeof(OpenXmlFixture.SampleValues))]
    public enum SampleEnum
    {
      [OpenXmlEnumValue("Alpha", IsDefault = true)] First,
      [OpenXmlEnumValue(typeof(OpenXmlFixture.SampleValues), "Beta")] Second,
      [OpenXmlEnumValue("Missing")] Unmapped
    }
  }
  """;

var trustedAssemblies = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
  .Split(Path.PathSeparator);
var references = trustedAssemblies
  .Where(path => !Path.GetFileName(path).StartsWith("DocumentModel", StringComparison.OrdinalIgnoreCase))
  .Concat(new[] { typeof(OpenXmlEnumTypeAttribute).Assembly.Location })
  .Distinct(StringComparer.OrdinalIgnoreCase)
  .Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("EnumValuesMappingGeneratorTestInput",
  [CSharpSyntaxTree.ParseText(source)], references,
  new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
GeneratorDriver driver = CSharpGeneratorDriver.Create(new EnumValuesMappingGenerator().AsSourceGenerator());
driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics);

var runResult = driver.GetRunResult();
var generatedSource = runResult.Results
  .SelectMany(result => result.GeneratedSources)
  .FirstOrDefault(item => item.HintName == "GeneratedEnumValuesMapping.g.cs")
  .SourceText
  ?.ToString();
if (string.IsNullOrEmpty(generatedSource))
  throw new InvalidOperationException("GeneratedEnumValuesMapping.g.cs was not produced.");

if (!generatedSource.Contains("enumValuesMap.DefaultModelEnumValue = global::Fixture.SampleEnum.First;", StringComparison.Ordinal) ||
    !generatedSource.Contains("enumValuesMap.DefaultOpenXmlEnumValue = global::OpenXmlFixture.SampleValues.Alpha;", StringComparison.Ordinal) ||
    generatedSource.Contains("SampleEnum.Unmapped", StringComparison.Ordinal))
  throw new InvalidOperationException("Generated enum mappings do not contain the expected entries and default values.");

using var stream = new MemoryStream();
var emitResult = output.Emit(stream);
var errors = diagnostics.Concat(emitResult.Diagnostics)
  .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
  .ToArray();
if (errors.Length != 0)
  throw new InvalidOperationException(string.Join(Environment.NewLine, errors.Select(error => error.ToString())));

var assembly = Assembly.Load(stream.ToArray());
var modelEnumType = assembly.GetType("Fixture.SampleEnum", true)!;
var openXmlEnumType = assembly.GetType("OpenXmlFixture.SampleValues", true)!;
var converterType = assembly.GetType("DocumentModel.OpenXml.EnumTypeConverter", true)!;
var map = converterType.GetMethod("GetMap", BindingFlags.Public | BindingFlags.Static)!
  .Invoke(null, [modelEnumType, openXmlEnumType])!;
var mapType = map.GetType();
var firstValue = Enum.Parse(modelEnumType, "First");
var secondValue = Enum.Parse(modelEnumType, "Second");
var alpha = openXmlEnumType.GetField("Alpha")!.GetValue(null);
var beta = openXmlEnumType.GetField("Beta")!.GetValue(null);
var count = (int)mapType.GetProperty("Count")!.GetValue(map)!;
var defaultModelValue = mapType.GetProperty("DefaultModelEnumValue")!.GetValue(map);
var defaultOpenXmlValue = mapType.GetProperty("DefaultOpenXmlEnumValue")!.GetValue(map);
var tryGetValue = mapType.GetMethod("TryGetValue")!;
var firstArguments = new[] { firstValue, null };
var secondArguments = new[] { secondValue, null };

if (count != 2 || !Equals(defaultModelValue, firstValue) || !Equals(defaultOpenXmlValue, alpha) ||
    !(bool)tryGetValue.Invoke(map, firstArguments)! || !Equals(firstArguments[1], alpha) ||
    !(bool)tryGetValue.Invoke(map, secondArguments)! || !Equals(secondArguments[1], beta))
  throw new InvalidOperationException("Generated enum mappings were not registered with the expected values.");

var realConverterType = typeof(DocumentModel.OpenXml.EnumTypeConverter);
var mappingField = realConverterType.GetField("mappingEnumValues", BindingFlags.NonPublic | BindingFlags.Static)!;
var registeredMappings = (System.Collections.Concurrent.ConcurrentDictionary<(Type, Type), DocumentModel.OpenXml.EnumTypeConverter.EnumValuesMap>)mappingField.GetValue(null)!;
var key = (typeof(DocumentModel.Drawings.Wordprocessing.VerticalAlignment),
  typeof(DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues));
var fallbackBeforeInit = new DocumentFormat.OpenXml.EnumValue<DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues>(
  DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues.Top);
if (DocumentModel.OpenXml.EnumValueUtils.EnumValueToEnumType<FallbackAlignment, DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues>(fallbackBeforeInit) != FallbackAlignment.Top)
  throw new InvalidOperationException("Name-based enum conversion before initialization failed.");
DocumentModel.OpenXml.EnumTypeConverter.Init();
if (!registeredMappings.ContainsKey(key))
  throw new InvalidOperationException("Real enum mapping was not registered during initialization.");

var width = new DocumentFormat.OpenXml.EnumValue<DocumentFormat.OpenXml.Wordprocessing.TableWidthUnitValues>(
  DocumentFormat.OpenXml.Wordprocessing.TableWidthUnitValues.Dxa);
if (DocumentModel.OpenXml.EnumValueUtils.EnumValueToEnumType<DocumentModel.TableMeasureType, DocumentFormat.OpenXml.Wordprocessing.TableWidthUnitValues>(width) != DocumentModel.TableMeasureType.Absolute ||
    DocumentModel.OpenXml.EnumTypeConverter.GetEnumValue<DocumentFormat.OpenXml.Wordprocessing.TableWidthUnitValues, DocumentModel.TableMeasureType>(width) != DocumentModel.TableMeasureType.Absolute ||
    DocumentModel.OpenXml.EnumTypeConverter.ConvertFrom<DocumentModel.TableMeasureType, DocumentFormat.OpenXml.Wordprocessing.TableWidthUnitValues>(width.Value) != DocumentModel.TableMeasureType.Absolute)
  throw new InvalidOperationException("Generated mapping was not used for generic enum conversion.");
var unmapped = new DocumentFormat.OpenXml.EnumValue<DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues>(
  DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues.Top);
if (DocumentModel.OpenXml.EnumValueUtils.EnumValueToEnumType<FallbackAlignment, DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues>(unmapped) != FallbackAlignment.Top ||
    DocumentModel.OpenXml.EnumValueUtils.EnumValueToEnumType<DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues, DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues>(unmapped) != null)
  throw new InvalidOperationException("Generic enum conversion fallback changed.");

foreach (var value in new[] { DocumentModel.Wordprocessing.CaptionPosition.Above, DocumentModel.Wordprocessing.CaptionPosition.Below })
{
  var openXmlValue = DocumentModel.OpenXml.EnumTypeConverter.ConvertToValueType(value,
    typeof(DocumentFormat.OpenXml.Wordprocessing.CaptionPositionValues));
  var expected = value == DocumentModel.Wordprocessing.CaptionPosition.Above
    ? DocumentFormat.OpenXml.Wordprocessing.CaptionPositionValues.Above
    : DocumentFormat.OpenXml.Wordprocessing.CaptionPositionValues.Below;
  if (!Equals(openXmlValue, expected) ||
      !Equals(DocumentModel.OpenXml.EnumTypeConverter.ConvertFromValueType(openXmlValue, typeof(DocumentModel.Wordprocessing.CaptionPosition)), value))
    throw new InvalidOperationException($"Caption position conversion failed for {value}.");
}

var reflectionFactory = realConverterType.GetMethod("GetEnumValuesMapToEnumValuesType", BindingFlags.NonPublic | BindingFlags.Static)!;
foreach (var entry in registeredMappings.ToArray())
{
  if (!typeof(DocumentFormat.OpenXml.IEnumValue).IsAssignableFrom(entry.Key.Item2))
    continue;
  registeredMappings.TryRemove(entry.Key, out _);
  var reflected = (DocumentModel.OpenXml.EnumTypeConverter.EnumValuesMap)reflectionFactory.Invoke(null, [entry.Key.Item1, entry.Key.Item2])!;
  var generated = entry.Value;
  if (generated.Count != reflected.Count || !Equals(generated.DefaultModelEnumValue, reflected.DefaultModelEnumValue) ||
      !Equals(generated.DefaultOpenXmlEnumValue, reflected.DefaultOpenXmlEnumValue) ||
      generated.Any(pair => !reflected.TryGetValue2(pair.Key, out var value) || !Equals(value, pair.Value) ||
        !Equals(generated.GetValue1(pair.Value), reflected.GetValue1(pair.Value))))
    throw new InvalidOperationException($"Generated and reflection mappings differ for {entry.Key}.");
  registeredMappings[entry.Key] = generated;
}

var converted = DocumentModel.OpenXml.EnumTypeConverter.ConvertTo(
  DocumentModel.Drawings.Wordprocessing.VerticalAlignment.Center,
  typeof(DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues));
if (!Equals(converted, DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues.Center) ||
    !Equals(DocumentModel.OpenXml.EnumTypeConverter.ConvertFrom(converted, key.Item1),
      DocumentModel.Drawings.Wordprocessing.VerticalAlignment.Center))
  throw new InvalidOperationException("Real enum mapping conversion failed.");

var fallbackKey = (typeof(FallbackAlignment), key.Item2);
if (registeredMappings.ContainsKey(fallbackKey))
  throw new InvalidOperationException("Unexpected generated mapping for a runtime-only enum.");
try
{
  DocumentModel.OpenXml.EnumTypeConverter.ConvertTo(FallbackAlignment.Center, key.Item2);
  throw new InvalidOperationException("An unregistered enum was accepted.");
}
catch (InvalidOperationException exception) when (exception.Message.Contains("is not registered", StringComparison.Ordinal))
{
}
DocumentModel.OpenXml.EnumTypeConverter.RegisterEnumType(typeof(FallbackAlignment));
var attributeReads = CountingEnumValueAttribute.Constructions;
if (attributeReads != 1)
  throw new InvalidOperationException("Enum attributes were not read during registration.");
DocumentModel.OpenXml.EnumTypeConverter.RegisterEnumType(typeof(FallbackAlignment));
var fallback = DocumentModel.OpenXml.EnumTypeConverter.ConvertTo(FallbackAlignment.Center, key.Item2);
if (!Equals(fallback, DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues.Inside) ||
    !Equals(DocumentModel.OpenXml.EnumTypeConverter.ConvertFrom(fallback, typeof(FallbackAlignment)), FallbackAlignment.Center) ||
    !registeredMappings.ContainsKey(fallbackKey))
  throw new InvalidOperationException("Registered runtime-only enum mapping failed.");
var runtimeValue = new DocumentFormat.OpenXml.EnumValue<DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues>(
  DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues.Inside);
if (DocumentModel.OpenXml.EnumValueUtils.EnumValueToEnumType<FallbackAlignment, DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues>(runtimeValue) != FallbackAlignment.Center)
  throw new InvalidOperationException("Generic conversion did not use a mapping registered after initialization.");
var stringFactory = realConverterType.GetMethod("GetEnumValuesMapToStringType", BindingFlags.NonPublic | BindingFlags.Static)!;
var stringMap = (DocumentModel.OpenXml.EnumTypeConverter.EnumValuesMap)stringFactory.Invoke(null, [typeof(FallbackAlignment)])!;
var nameMethod = realConverterType.GetMethod("GetEnumOpenXmlName", BindingFlags.NonPublic | BindingFlags.Static)!;
if (!Equals(stringMap.GetValue2(FallbackAlignment.Center), "Inside") ||
    !Equals(nameMethod.Invoke(null, [FallbackAlignment.Center, key.Item2]), "Inside") ||
    !Equals(registeredMappings[fallbackKey].DefaultModelEnumValue, FallbackAlignment.Center) ||
    !Equals(registeredMappings[fallbackKey].DefaultOpenXmlEnumValue, DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues.Inside) ||
    CountingEnumValueAttribute.Constructions != attributeReads)
  throw new InvalidOperationException("Enum conversion reread attribute metadata or produced an incorrect name or default.");

var propertyValue = DocumentModel.OpenXml.EnumTypeConverter.ConvertToValueType(FallbackAlignment.Other, key.Item2);
if (!Equals(propertyValue, DocumentFormat.OpenXml.Drawing.Wordprocessing.VerticalAlignmentValues.Outside))
  throw new InvalidOperationException("Registered OpenXmlProperty mapping failed.");

DocumentModel.OpenXml.EnumTypeConverter.RegisterEnumType(typeof(FallbackFlags));
var flagsMap = (DocumentModel.OpenXml.EnumTypeConverter.EnumValuesMap)stringFactory.Invoke(null, [typeof(FallbackFlags)])!;
if (!Equals(flagsMap.GetValue2(FallbackFlags.First | FallbackFlags.Second), "First, Second"))
  throw new InvalidOperationException("Registered flags combination mapping failed.");

Console.WriteLine("Enum values mapping generator checks passed.");

internal enum FallbackAlignment
{
  Top,
  [CountingEnumValue("Inside", IsDefault = true)]
  Center,
  [OpenXmlProperty("Outside")]
  Other
}

[Flags]
internal enum FallbackFlags
{
  First = 1,
  Second = 2
}

internal sealed class CountingEnumValueAttribute : OpenXmlEnumValueAttribute
{
  public static int Constructions { get; private set; }

  public CountingEnumValueAttribute(string name) : base(name)
  {
    Constructions++;
  }
}
