using System.Globalization;

namespace DocumentModel.InOpenXml.Test;

internal class Program
{
  public static void Main(string[] args)
  {
    if (args.Length == 1 && args[0] == "--serialization-benchmark")
    {
      SerializationTimingTest.Benchmark();
      return;
    }

    if (args.Length == 1 && args[0] == "--serialization-timing-test")
    {
      SerializationTimingTest.Run();
      ReportSerializationTimings();
      return;
    }

    bool passed = false;
    try
    {
      passed = RunTests();
    }
    finally
    {

      if (passed)
      {
        ReportTotalTestTimings();
        ReportGetCustomAttributeCounters();
        //ReportDirectCallCounters();
        ReportConverterTimings();
        ReportSerializationTimings();
        Console.WriteLine();
        Console.WriteLine("All tests passed.");
      }

    }
  }

  private static void ReportGetCustomAttributeCounters()
  {
    Console.WriteLine();
    foreach (var kvp in Qhta.DiagnosticTools.DiagnosticTools.GetCustomAttributeCounts.OrderByDescending(kvp => kvp.Value.Count))
    {
      Console.WriteLine($"GetCustomAttributeDiag<{kvp.Key.Name}> called {kvp.Value.Count} times.");
      foreach (var callerKvp in kvp.Value.SubCounters.OrderByDescending(callerKvp => callerKvp.Value))
      {
        Console.WriteLine($"  {callerKvp.Key} called it {callerKvp.Value} times.");
      }
    }
  }

  private static void ReportTotalTestTimings()
  {
    Console.WriteLine();
    Console.WriteLine($"Total JSON Serialization Time:    {(int)(_AbstractTestClass.TotalJsonSerialization),6} ms");
    Console.WriteLine($"Total JSON Deserialization Time:  {(int)(_AbstractTestClass.TotalJsonDeserialization),6} ms");
    Console.WriteLine($"Total XML Serialization Time:     {(int)(_AbstractTestClass.TotalXmlSerialization),6} ms");
    Console.WriteLine($"Total XML Deserialization Time:   {(int)(_AbstractTestClass.TotalXmlDeserialization),6} ms");
    Console.WriteLine($"Total Load From OpenXml Time:     {(int)(_AbstractTestClass.TotalLoadFromOpenXml),6} ms");
    Console.WriteLine($"Total Store In OpenXml Time:      {(int)(_AbstractTestClass.TotalStoreInOpenXml),6} ms");
    Console.WriteLine($"Total Update In OpenXml Time:     {(int)(_AbstractTestClass.TotalUpdateInOpenXml),6} ms");
    Console.WriteLine($"Total Validate In OpenXml Time:   {(int)(_AbstractTestClass.TotalValidateInOpenXml),6} ms");
  }

  private static void ReportDirectCallCounters()
  {
    Console.WriteLine();
    foreach (var kvp in Qhta.DiagnosticTools.DiagnosticTools.DirectCallCounters.OrderByDescending(kvp => kvp.Value.Count))
    {
      Console.WriteLine($"DirectCallCounters<{kvp.Key}> called {kvp.Value.Count} times.");
      var subCounters = kvp.Value.SubCounters.OrderByDescending(item => item.Value).ToList();
      if (subCounters.Count() > 1)
        foreach (var subcountKvp in subCounters)
        {
          Console.WriteLine($"  {subcountKvp.Key} counted {subcountKvp.Value.Count} times.");
        }
    }
  }

  private static void ReportConverterTimings()
  {
    var keys = new[]
    {
      "EnumTypeConverter.GetEnumValue",
      "EnumTypeConverter.TryConvertFrom",
      "EnumTypeConverter.TryConvertTo",
      "EnumTypeConverter.ConvertFrom",
      "EnumTypeConverter.ConvertTo",
      "OpenXmlModelConverter.TryUpdateModelProperty",
    };
    lock (Qhta.DiagnosticTools.DiagnosticTools.DirectCallCounters)
    {
      Console.WriteLine();
      foreach (var key in keys)
      {
        if (!Qhta.DiagnosticTools.DiagnosticTools.DirectCallCounters.TryGetValue(key, out var counter))
        {
          Console.WriteLine($"{key}: 0 calls, 0.000 ms.");
          continue;
        }
        var count = counter.Count;
        var time = counter.Time * 1000.0 / Stopwatch.Frequency;
        var mTime = time / count;
        Console.WriteLine($"{key}: {count:N0} calls, {time:F3} ms total, {mTime:F3} ms mean time.");
        foreach (var item in counter.SubCounters.Where(item => item.Key.Length > 0).OrderByDescending(item => item.Value.Time))
        {
          var totalCount = item.Value.Count;
          var totalTime = item.Value.Time * 1000.0 / Stopwatch.Frequency;
          var meanTime = totalTime / totalCount;
          Console.WriteLine(
            $"  {item.Key}: {totalCount:N0} calls, {totalTime:F3} ms total, {meanTime:F3} ms mean time.");
        }

      }
    }
  }

  private static void ReportSerializationTimings()
  {
    lock (Qhta.DiagnosticTools.DiagnosticTools.DirectCallCounters)
    {
      Console.WriteLine();
      Console.WriteLine("ModelElement XML timings (inclusive of nested elements):");
      foreach (var method in new[] { nameof(ModelElement.WriteXml), nameof(ModelElement.ReadXml) })
      {
        var key = $"{nameof(ModelElement)}.{method}";
        if (!Qhta.DiagnosticTools.DiagnosticTools.DirectCallCounters.TryGetValue(key, out var counter))
          continue;
        foreach (var item in counter.SubCounters.OrderByDescending(item => item.Value.Time))
        {
          var milliseconds = item.Value.Time * 1000.0 / Stopwatch.Frequency;
          Console.WriteLine($"  {method} {item.Key}: {item.Value.Count:N0} calls, {milliseconds:F3} ms total, {milliseconds / item.Value.Count:F3} ms mean.");
        }
      }
    }
  }

  private static bool RunTests()
  {
    SerializationTimingTest.Run();
    // Ensure Unicode characters display correctly
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
    bool verbose = true;
    Console.WriteLine("╔═════════════════════════════════════════════╗");
    Console.WriteLine("║   DocumentModel InOpenXml Test Suite        ║");
    Console.WriteLine("╚═════════════════════════════════════════════╝");
    Console.WriteLine();
    if (!Exec(new ElementCollectionTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new CorePropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new ContentPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new StatisticPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BuiltInPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new CustomPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new DocumentPropertiesTest(), WhichTest.All, verbose)) return false;

    if (!Exec(new RsidsTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new DocumentVariablesTestClass(), WhichTest.All, verbose)) return false;
    if (!Exec(new DocumentSettingsTest(), WhichTest.All, verbose)) return false;

    if (!Exec(new FontTableTestClass(), WhichTest.All, verbose)) return false;
    if (!Exec(new FontEmbeddingTestClass(), WhichTest.All, verbose)) return false;

    if (!Exec(new ColorTypesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new ColorTransformationsTest(), WhichTest.All, verbose)) return false;

    if (!Exec(new ThemeTest(), WhichTest.All, verbose)) return false;


    if (!Exec(new BaseRunPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BaseParagraphPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BaseTableCellPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BaseTableRowPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BaseTablePropertiesTest(), WhichTest.All, verbose)) return false;

    if (!Exec(new LatentStylesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new StyleDefinitionsTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new StyleDocDefaultsRunPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new StyleDocDefaultsParagraphPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new AbstractNumberingsTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new NumberingInstancesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new SectionPropertiesTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BodyItemsEnumerationTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BodyParagraphsEnumerationTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BodySectionsEnumerationTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BodyParagraphsItemsEnumerationTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BodyRunItemsEnumerationTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BodyRunTextModificationTest(), WhichTest.All, verbose)) return false;
    if (!Exec(new BodySerializationTest(), WhichTest.All, false)) return false;

    return true;
  }

  /// <summary>
  /// Runs the specified test method and reports the result to the console.
  /// </summary>
  /// <param name="test">Test to run</param>
  /// <param name="whichTests"></param>
  /// <param name="verbose">Whether to run the test in verbose mode</param>
  /// <returns>True if the test passed; otherwise, false.</returns>
  private static bool Exec(_AbstractTestClass test, WhichTest whichTests, bool verbose = false)
  {
    if (!test.Execute(whichTests, verbose))
    {
      Console.WriteLine("\nSome tests failed.");
      return false;
    }
    Console.WriteLine();
    Console.WriteLine("═══════════════════════════════════════════════════════════");
    Console.WriteLine();
    return true;
  }
}

