using System.Reflection;
using System.Xml;
using System.Xml.Linq;

using DocumentModel;
using DocumentModel.InOpenXml.Generators;
using DocumentModel.OpenXml;
using DocumentModel.XmlSerialization;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

internal static class MappingAttributeRegression
{
  public static void Run()
  {
    if (typeof(OpenXmlModelConverter).GetMethods().Any(method =>
          method.Name == nameof(OpenXmlModelConverter.TryUpdateModelProperty) && method.GetParameters().Length != 3))
      throw new InvalidOperationException("Legacy property update overload could silently accept an Open XML type as a value.");
    const string source = """
      using System.ComponentModel.DataAnnotations.Schema;
      using System.Runtime.Serialization;
      using System.Xml.Serialization;
      using DocumentModel;

      public class GeneratedModel
      {
        [DataMember, NotMapped] public string General { get; set; } = "general";
        [DataMember, OpenXmlNotMapped] public string OpenOnly { get; set; } = "open";
        [DataMember, NotMapped, OpenXmlNotMapped] public string Both { get; set; } = "both";
        [DataMember] public string Normal { get; set; } = "normal";
        [DataMember, XmlIgnore, OpenXmlNotMapped] public string Ignored { get; set; } = "ignored";
        [DataMember, XmlIgnore, OpenXmlLoadData(nameof(Load)), OpenXmlUpdateData(nameof(Update))]
        public string XmlIgnoredMapped { get; set; } = "mapped";
        [DataMember, XmlIgnore, OpenXmlProperty("ActualValue")]
        public string XmlIgnoredProperty { get; set; } = "mapped property";
        [NotMapped] public virtual string InheritedGeneral { get; set; } = "";
        [OpenXmlNotMapped] public virtual string InheritedOpen { get; set; } = "";
        public int Calls;
        public void Update(object target) { Calls++; }
        public void Load(object target) { Calls++; }
      }
      public class GeneratedDerived : GeneratedModel
      {
        public override string InheritedGeneral { get; set; } = "";
        public override string InheritedOpen { get; set; } = "";
      }
      [XmlRoot("ReflectionModel")]
      public class ReflectionModel<T> : GeneratedModel { }
      public class ReflectionDerived<T> : GeneratedModel
      {
        public override string InheritedGeneral { get; set; } = "";
        public override string InheritedOpen { get; set; } = "";
      }
      """;

    var platformAssemblies = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
      .Split(Path.PathSeparator);
    var references = platformAssemblies
      .Concat(new[] { typeof(ModelPropertyInfo).Assembly.Location, typeof(OpenXmlNotMappedAttribute).Assembly.Location })
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("MappingAttributeRegressionInput",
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
    var generatedType = assembly.GetType("GeneratedModel", true)!;
    var reflectedType = assembly.GetType("ReflectionModel`1", true)!.MakeGenericType(typeof(int));
    foreach (var type in new[] { generatedType, reflectedType })
    {
      var info = type.GetModelPropertiesInfo();
      CheckFlags(info, "General", true, false);
      CheckFlags(info, "OpenOnly", false, true);
      CheckFlags(info, "Both", true, true);
      CheckFlags(info, "Normal", false, false);
      CheckFlags(info, "Ignored", false, true);
      var xmlIgnored = info.PropertiesByName["XmlIgnoredMapped"];
      if (!xmlIgnored.IsXmlIgnore || xmlIgnored.IsSerializable || xmlIgnored.LoadMethod == null || xmlIgnored.UpdateMethod == null)
        throw new InvalidOperationException($"XML ignore suppressed Open XML callbacks for {type}.");
      var xmlIgnoredProperty = info.PropertiesByName["XmlIgnoredProperty"];
      if (!xmlIgnoredProperty.IsXmlIgnore || xmlIgnoredProperty.OpenXmlPropertyName != "ActualValue")
        throw new InvalidOperationException($"XML ignore suppressed Open XML property mapping for {type}.");
      var callbackModel = Activator.CreateInstance(type)!;
      if (!OpenXmlModelConverter.TryUpdateModelProperty(callbackModel, xmlIgnored, new object()) ||
          !OpenXmlModelConverter.TryLoadProperty(callbackModel, xmlIgnored, new object()) ||
          (int)type.GetField("Calls")!.GetValue(callbackModel)! != 2)
        throw new InvalidOperationException($"XML-ignored Open XML callbacks failed for {type}.");
      CheckXml(type);
      CheckConversion(type, info);
      CheckRuntimeTargetMapping(type, xmlIgnoredProperty);
    }

    var generatedDerived = assembly.GetType("GeneratedDerived", true)!;
    var reflectedDerived = assembly.GetType("ReflectionDerived`1", true)!.MakeGenericType(typeof(int));
    foreach (var type in new[] { generatedDerived, reflectedDerived })
    {
      var info = type.GetModelPropertiesInfo();
      CheckFlags(info, "InheritedGeneral", true, false);
      CheckFlags(info, "InheritedOpen", false, true);
    }
    Console.WriteLine("Mapping attribute regression checks passed.");
  }

  private static void CheckFlags(ModelPropertiesInfo info, string name, bool notMapped, bool openXmlNotMapped)
  {
    if (!info.PropertiesByName.TryGetValue(name, out var property) ||
        property.IsNotMapped != notMapped || property.IsOpenXmlNotMapped != openXmlNotMapped)
      throw new InvalidOperationException($"Incorrect mapping flags for {name}.");
  }

  private static void CheckXml(Type type)
  {
    var instance = Activator.CreateInstance(type)!;
    using var text = new StringWriter();
    using (var writer = XmlWriter.Create(text))
      new XmlSerializationWriter(writer).Write(instance);
    var xml = XDocument.Parse(text.ToString());
    var root = xml.Root!;
    if ((string?)root.Attribute("OpenOnly") != "open" || (string?)root.Attribute("Normal") != "normal" ||
        root.Attribute("General") != null || root.Attribute("Both") != null || root.Attribute("Ignored") != null ||
        root.Attribute("XmlIgnoredMapped") != null)
      throw new InvalidOperationException($"Incorrect XML output for {type}.");

    root.SetAttributeValue("OpenOnly", "changed");
    root.SetAttributeValue("General", "changed");
    root.SetAttributeValue("Both", "changed");
    using var reader = XmlReader.Create(new StringReader(xml.ToString()));
    var restored = new XmlSerializationReader(reader).Read(type);
    if ((string?)type.GetProperty("OpenOnly")!.GetValue(restored) != "changed" ||
        (string?)type.GetProperty("General")!.GetValue(restored) != "general" ||
        (string?)type.GetProperty("Both")!.GetValue(restored) != "both")
      throw new InvalidOperationException($"Incorrect XML input for {type}.");
  }

  private static void CheckRuntimeTargetMapping(Type type, ModelPropertyInfo property)
  {
    var instance = Activator.CreateInstance(type)!;
    BaseTarget target = new DerivedTarget();
    var derivedTarget = (DerivedTarget)target;
    const string counterName = "OpenXmlModelConverter.TryUpdateModelProperty";
    var counters = Qhta.DiagnosticTools.DiagnosticTools.DirectCallCounters;
    var previousCount = counters.TryGetValue(counterName, out var previousCounter) ? previousCounter.Count : 0;
    if (!OpenXmlModelConverter.TryUpdateModelProperty(instance, property, target) ||
        derivedTarget.ActualValue != "mapped property")
      throw new InvalidOperationException($"Runtime target property mapping failed for {type}.");
    if (!counters.TryGetValue(counterName, out var counter) || counter.Count != previousCount + 1)
      throw new InvalidOperationException("Property update timing counter was not recorded.");
    if (!OpenXmlModelConverter.TryUpdateModelPropertyValue(instance, property, target, "override") ||
        derivedTarget.ActualValue != "override" || (string?)property.GetValue(instance) != "mapped property")
      throw new InvalidOperationException($"Explicit property value mapping failed for {type}.");
    if (!OpenXmlModelConverter.TryUpdateModelPropertyValue(instance, property, target, null) ||
        derivedTarget.ActualValue != null)
      throw new InvalidOperationException($"Explicit null property mapping failed for {type}.");
    if (!OpenXmlModelConverter.TryUpdateModelProperties(instance, type.GetModelTypeInfo(), target) ||
        derivedTarget.ActualValue != "mapped property")
      throw new InvalidOperationException($"Bulk runtime target property mapping failed for {type}.");
  }

  private class BaseTarget { }
  private sealed class DerivedTarget : BaseTarget
  {
    public string? ActualValue { get; set; }
  }

  private static void CheckConversion(Type type, ModelPropertiesInfo info)
  {
    var instance = Activator.CreateInstance(type)!;
    var target = new object();
    foreach (var name in new[] { "General", "OpenOnly", "Both", "Normal" })
    {
      var property = info.PropertiesByName[name];
      property.UpdateMethod = type.GetMethod("Update");
      property.LoadMethod = type.GetMethod("Load");
      var expected = name == "Normal";
      if (OpenXmlModelConverter.TryUpdateModelProperty(instance, property, target) != expected ||
          OpenXmlModelConverter.TryUpdateModelPropertyValue(instance, property, target, "value") != expected ||
          OpenXmlModelConverter.TryLoadProperty(instance, property, target) != expected)
        throw new InvalidOperationException($"Incorrect Open XML conversion for {type}.{name}.");
    }
    if ((int)type.GetField("Calls")!.GetValue(instance)! != 3)
      throw new InvalidOperationException($"Unexpected conversion callbacks for {type}.");
  }
}
