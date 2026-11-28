using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

using DocumentModel;
using DocumentModel.InOpenXml.Generators;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

internal static class DataContractFlagRegression
{
  public static void Run()
  {
    const string source = """
      using System.Runtime.Serialization;
      [DataContract] public class Contract
      {
        [DataMember] public virtual string Member { get; set; } = "";
        public string Other { get; set; } = "";
      }
      public class InheritedMember : Contract { }
      public class OverrideMember : Contract { public override string Member { get; set; } = ""; }
      [DataContract] public class EmptyContract { }
      [DataContract] public class GenericContract<T> : Contract { }
      public class GenericNonContract<T> : Contract { }
      [DataContract] public struct ContractStruct { }
      [DataContract] public enum ContractEnum { A }
      """;
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
      .Split(Path.PathSeparator)
      .Concat(new[] { typeof(ModelTypeInfo).Assembly.Location, typeof(OpenXmlTypeAttribute).Assembly.Location })
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("DataContractFlagRegressionInput",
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
    RuntimeHelpers.RunModuleConstructor(assembly.ManifestModule.ModuleHandle);
    var names = new[] { "Contract", "InheritedMember", "OverrideMember", "EmptyContract", "ContractStruct", "ContractEnum" };
    var types = names.Select(name => assembly.GetType(name, true)!).Concat(new[]
    {
      assembly.GetType("GenericContract`1", true)!.MakeGenericType(typeof(int)),
      assembly.GetType("GenericNonContract`1", true)!.MakeGenericType(typeof(int))
    });
    foreach (var type in types)
    {
      var expected = type.GetCustomAttribute<DataContractAttribute>(inherit: true) != null;
      if (type.IsDataContract() != expected || type.GetModelTypeInfo().IsDataContract != expected)
        throw new InvalidOperationException($"Incorrect DataContract metadata for {type}.");
      if (!type.IsGenericType && type.IsClass &&
          (!ModelTypeRegistry.TryGet(type, out var generated) || generated.IsDataContract != expected))
        throw new InvalidOperationException($"DataContract flag was not generated for {type}.");
      foreach (var name in new[] { "Member", "Other" })
      {
        var property = type.GetProperty(name);
        if (property == null)
          continue;
        var metadata = type.GetModelPropertyInfo(name);
        var isDataMember = property.GetCustomAttribute<DataMemberAttribute>(inherit: false) != null;
        if (metadata == null || metadata.IsDataMember != isDataMember)
          throw new InvalidOperationException($"Incorrect DataMember metadata for {type}.{name}.");
      }
    }

    ModelTypeRegistry.Register(typeof(LegacyContract), [], null, null, null, null,
      false, false, false, [], 0, null, null);
    if (!ModelTypeRegistry.TryGet(typeof(LegacyContract), out var legacy) || legacy.IsDataContract != null ||
        !typeof(LegacyContract).IsDataContract() || !typeof(LegacyContract).GetModelTypeInfo().IsDataContract)
      throw new InvalidOperationException("Legacy registrar DataContract fallback failed.");
    Console.WriteLine("DataContract and DataMember flag regression checks passed.");
  }

  [DataContract]
  private sealed class LegacyContract { }
}
