namespace DocumentModel.InOpenXml.Test;

internal class Program
{
  public static void Main(string[] args)
  {
    // Ensure Unicode characters display correctly
    Console.OutputEncoding = System.Text.Encoding.UTF8;

    Console.WriteLine("╔═════════════════════════════════════════════╗");
    Console.WriteLine("║   DocumentModel InOpenXml Test Suite        ║");
    Console.WriteLine("╚═════════════════════════════════════════════╝");
    Console.WriteLine();
    //if (!Exec(new ElementCollectionTest())) return;
    //if (!Exec(new CorePropertiesTest())) return;
    //if (!Exec(new ContentPropertiesTest())) return;
    //if (!Exec(new StatisticPropertiesTest())) return;
    //if (!Exec(new BuiltInPropertiesTest())) return;
    //if (!Exec(new CustomPropertiesTest())) return;
    //if (!Exec(new DocumentPropertiesTest())) return;

    //if (!Exec(new RsidsTest())) return;
    //if (!Exec(new DocumentVariablesTestClass())) return;
    //if (!Exec(new DocumentSettingsTest())) return;

    //if (!Exec(new FontTableTestClass())) return;
    //if (!Exec(new FontEmbeddingTestClass())) return;

    //if (!Exec(new ColorTypesTest())) return;
    //if (!Exec(new ColorTransformationsTest())) return;

    //if (!Exec(new ThemeTest())) return;


    //if (!Exec(new BaseRunPropertiesTest())) return;
    //if (!Exec(new BaseParagraphPropertiesTest())) return;
    //if (!Exec(new BaseSectionPropertiesTest())) return;
    //if (!Exec(new BaseTableCellPropertiesTest())) return;
    //if (!Exec(new BaseTableRowPropertiesTest())) return;
    //if (!Exec(new BaseTablePropertiesTest())) return;

    //if (!Exec(new LatentStylesTest())) return;
    //if (!Exec(new StyleDefinitionsTest())) return;
    //if (!Exec(new StyleDocDefaultsRunPropertiesTest())) return;
    //if (!Exec(new StyleDocDefaultsParagraphPropertiesTest())) return;
    //if (!Exec(new AbstractNumberingsTest())) return;
    //if (!Exec(new NumberingInstancesTest())) return;
    //if (!Exec(new BodyItemsEnumerationTest())) return;
    //if (!Exec(new BodyParagraphsEnumerationTest())) return;
    //if (!Exec(new BodySectionsEnumerationTest())) return;
    //if (!Exec(new BodyParagraphsItemsEnumerationTest())) return;
    //if (!Exec(new BodyRunItemsEnumerationTest())) return;
    //if (!Exec(new BodyRunTextModificationTest())) return;
    if (!Exec(new BodySerializationTest())) return;

    Console.WriteLine("All tests passed.");
    Console.WriteLine();
    Console.WriteLine($"Total JSON Serialization Time:  {(int)(_AbstractTestClass.TotalJsonSerialization),6} ms");
    Console.WriteLine($"Total XML Serialization Time:   {(int)(_AbstractTestClass.TotalXmlSerialization),6} ms");
    Console.WriteLine($"Total XML Deserialization Time: {(int)(_AbstractTestClass.TotalXmlDeserialization),6} ms");
    Console.WriteLine($"Total Load From OpenXml Time:   {(int)(_AbstractTestClass.TotalLoadFromOpenXml),6} ms");
    Console.WriteLine($"Total Store In OpenXml Time:    {(int)(_AbstractTestClass.TotalStoreInOpenXml),6} ms");
    Console.WriteLine($"Total Update In OpenXml Time:   {(int)(_AbstractTestClass.TotalUpdateInOpenXml),6} ms");
    Console.WriteLine($"Total Validate In OpenXml Time: {(int)(_AbstractTestClass.TotalValidateInOpenXml),6} ms");
    Console.WriteLine($"Total Edge Cases Time:          {(int)(_AbstractTestClass.TotalEdgeCases),6} ms");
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
  ///new ()s the specified test method and reports the result to the console.
  /// </summary>
  /// <param name="test"></param>
  /// <returns></returns>
  private static bool Exec(_AbstractTestClass test)
  {
    if (!test.Run())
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

