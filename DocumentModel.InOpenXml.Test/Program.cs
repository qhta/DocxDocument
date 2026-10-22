namespace DocumentModel.InOpenXml.Test;

internal class Program
{
  public static void Main(string[] args)
  {
    // Ensure Unicode characters display correctly
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    bool verbose = true;
    Console.WriteLine("╔═════════════════════════════════════════════╗");
    Console.WriteLine("║   DocumentModel InOpenXml Test Suite        ║");
    Console.WriteLine("╚═════════════════════════════════════════════╝");
    Console.WriteLine();
    //if (!Exec(new ElementCollectionTest(), verbose)) return;
    //if (!Exec(new CorePropertiesTest(), verbose)) return;
    //if (!Exec(new ContentPropertiesTest(), verbose)) return;
    //if (!Exec(new StatisticPropertiesTest(), verbose)) return;
    //if (!Exec(new BuiltInPropertiesTest(), verbose)) return;
    //if (!Exec(new CustomPropertiesTest(), verbose)) return;
    //if (!Exec(new DocumentPropertiesTest(), verbose)) return;

    //if (!Exec(new RsidsTest(), verbose)) return;
    //if (!Exec(new DocumentVariablesTestClass(), verbose)) return;
    if (!Exec(new DocumentSettingsTest(), verbose)) return;

    //if (!Exec(new FontTableTestClass(), verbose)) return;
    //if (!Exec(new FontEmbeddingTestClass(), verbose)) return;

    //if (!Exec(new ColorTypesTest(), verbose)) return;
    //if (!Exec(new ColorTransformationsTest(), verbose)) return;

    //if (!Exec(new ThemeTest(), verbose)) return;


    //if (!Exec(new BaseRunPropertiesTest(), verbose)) return;
    //if (!Exec(new BaseParagraphPropertiesTest(), verbose)) return;
    ////if (!Exec(new BaseSectionPropertiesTest(), verbose)) return;
    //if (!Exec(new BaseTableCellPropertiesTest(), verbose)) return;
    //if (!Exec(new BaseTableRowPropertiesTest(), verbose)) return;
    //if (!Exec(new BaseTablePropertiesTest(), verbose)) return;

    //if (!Exec(new LatentStylesTest(), verbose)) return;
    //if (!Exec(new StyleDefinitionsTest(), verbose)) return;
    //if (!Exec(new StyleDocDefaultsRunPropertiesTest(), verbose)) return;
    //if (!Exec(new StyleDocDefaultsParagraphPropertiesTest(), verbose)) return;
    //if (!Exec(new AbstractNumberingsTest(), verbose)) return;
    //if (!Exec(new NumberingInstancesTest(), verbose)) return;
    //if (!Exec(new BodyItemsEnumerationTest(), verbose)) return;
    //if (!Exec(new BodyParagraphsEnumerationTest(), verbose)) return;
    //if (!Exec(new BodySectionsEnumerationTest(), verbose)) return;
    //if (!Exec(new BodyParagraphsItemsEnumerationTest(), verbose)) return;
    //if (!Exec(new BodyRunItemsEnumerationTest(), verbose)) return;
    //if (!Exec(new BodyRunTextModificationTest(), verbose)) return;
    //if (!Exec(new BodySerializationTest(), verbose)) return;

    Console.WriteLine("All tests passed.");
    Console.WriteLine();
    Console.WriteLine($"Total JSON Serialization Time:    {(int)(_AbstractTestClass.TotalJsonSerialization),6} ms");
    Console.WriteLine($"Total JSON Deserialization Time:  {(int)(_AbstractTestClass.TotalJsonDeserialization),6} ms");
    Console.WriteLine($"Total XML Serialization Time:     {(int)(_AbstractTestClass.TotalXmlSerialization),6} ms");
    Console.WriteLine($"Total XML Deserialization Time:   {(int)(_AbstractTestClass.TotalXmlDeserialization),6} ms");
    Console.WriteLine($"Total Load From OpenXml Time:     {(int)(_AbstractTestClass.TotalLoadFromOpenXml),6} ms");
    Console.WriteLine($"Total Store In OpenXml Time:      {(int)(_AbstractTestClass.TotalStoreInOpenXml),6} ms");
    Console.WriteLine($"Total Update In OpenXml Time:     {(int)(_AbstractTestClass.TotalUpdateInOpenXml),6} ms");
    Console.WriteLine($"Total Validate In OpenXml Time:   {(int)(_AbstractTestClass.TotalValidateInOpenXml),6} ms");
    //Console.WriteLine();
    //foreach (var kvp in Qhta.DiagnosticTools.DiagnosticTools.GetCustomAttributeCounts.OrderByDescending(kvp => kvp.Value.Count))
    //{
    //  Console.WriteLine($"GetCustomAttributeDiag<{kvp.Key.Name}> called {kvp.Value.Count} times.");
    //  foreach (var callerKvp in kvp.Value.SubCounters.OrderByDescending(callerKvp => callerKvp.Value))
    //  {
    //    Console.WriteLine($"  {callerKvp.Key} called it {callerKvp.Value} times.");
    //  }
    //}
    Console.WriteLine();
    foreach (var kvp in Qhta.DiagnosticTools.DiagnosticTools.DirectCallCounters.OrderByDescending(kvp => kvp.Value.Count))
    {
      Console.WriteLine($"DirectCallCounters<{kvp.Key}> called {kvp.Value.Count} times.");
      foreach (var subcountKvp in kvp.Value.SubCounters.OrderByDescending(item => item.Value))
      {
        Console.WriteLine($"  {subcountKvp.Key} counted {subcountKvp.Value.Count} times.");
      }
    }
  }

  /// <summary>
  /// Runs the specified test method and reports the result to the console.
  /// </summary>
  /// <param name="test">Test to run</param>
  /// <param name="verbose">Whether to run the test in verbose mode</param>
  /// <returns>True if the test passed; otherwise, false.</returns>
  private static bool Exec(_AbstractTestClass test, bool verbose = false)
  {
    if (!test.Execute(verbose))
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

