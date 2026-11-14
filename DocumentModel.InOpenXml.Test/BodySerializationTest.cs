using System.Xml.Linq;
using DocumentFormat.OpenXml.Validation;

using TestHelp;

namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Tests reading document sections from a sample file.
/// </summary>
public class BodySerializationTest : _AbstractTestClass
{
  private const string SampleFilePath = @"D:\OneDrive\VS\Projects\DocxDocument\Samples\_Jakość oprogramowania.zip";

  /// <summary>
  /// Runs all body read tests.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    //PrepareValidFile();
    if (!TestBodyItemsSerialization(verbose)) return false;
    if (!TestBodyItemsDeserialization(verbose)) return false;
    if (!ValidateItemsDeserialization(verbose)) return false;
    //if (!ValidateOpenXmlDocument(verbose)) return false;

    return true;
  }


  /// <summary>
  /// Prepares document xml file with sorted attributes and added xml:space="preserve" attribute (where needed)
  /// </summary>
  private void PrepareValidFile()
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");

    var validFileName = Path.ChangeExtension(SampleFilePath, ".xml");
    var validXml = PrepareValidXml(validFileName);
    using (var writer = File.CreateText(validFileName))
    {
      writer.Write(validXml);
    }
  }

  /// <summary>
  /// Prepares formatted xml text from filename.
  /// </summary>
  /// <param name="filename"></param>
  /// <returns></returns>
  private string PrepareValidXml(string filename)
  {
    var xmlDoc = XDocument.Load(filename);
    xmlDoc.AddSpacePreserveAttributes();
    xmlDoc.MoveNamespacesToRoot();
    xmlDoc.RemoveExcessiveLines();
    xmlDoc.SortAttributes();
    var writerSettings = new XmlWriterSettings
    {
      Indent = true,
      NewLineHandling = NewLineHandling.Replace,
      NewLineChars = Environment.NewLine,
      OmitXmlDeclaration = false
    };

    using var stringWriter = new Utf8StringWriter();
    using (var xmlWriter = XmlWriter.Create(stringWriter, writerSettings))
    {
      xmlDoc.Save(xmlWriter);
    }

    var formattedXml = stringWriter.ToString();
    return formattedXml;
  }

  /// <summary>
  /// Tests body items serialization. Xml output is written to a file named "BodySerializationTestOutput.xml" in the same directory as the sample file.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  private bool TestBodyItemsSerialization(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");

    if (!File.Exists(SampleFilePath))
    {
      Console.WriteLine($"✗ Sample file not found: {SampleFilePath}");
      return false;
    }
    var outputFileName = Path.Combine(Path.GetDirectoryName(SampleFilePath)!, "BodySerializationTestOutput.xml");
    using var outputFile = CreateTextWithRetry(outputFileName);

    var t0 = DateTime.Now;
    using var wordDoc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(SampleFilePath, false);
    //Console.WriteLine($"Open OpenXml file duration: {(t1 - t0).TotalMilliseconds} ms");

    var openXmlBody = wordDoc.MainDocumentPart?.Document?.Body;
    if (openXmlBody == null)
    {
      Console.WriteLine("✗ OpenXml body not found");
      return false;
    }



    Body modelBody = new DocumentModel.Wordprocessing.Body(openXmlBody);
    //Console.WriteLine($"LoadData duration: {(t3 - t2).TotalMilliseconds} ms");
    var totalItemsCount = 0;
    if (verbose)
      Console.WriteLine("-------------------------------------------------");
    int itemIndex = 0;
    var rootStartElementString = XmlSerializationHelper.GetRootStartElementString(modelBody);
    outputFile.WriteLine(rootStartElementString);

    foreach (var item in modelBody.Items)
    {
      if (verbose)
        Console.WriteLine($"Item[{itemIndex}] {item}");
      else
        if (itemIndex % 100 == 0)
          Console.Write(".");
      var t2 = DateTime.Now;
      string itemString = SerializeObjectToXml(item, omitXmlDeclaration: true);
      var t3 = DateTime.Now;
      TotalXmlSerialization += (t3 - t2).TotalMilliseconds;
      if (itemString != string.Empty)
      {
        outputFile.WriteLine(itemString);
        if (verbose)
          Console.WriteLine(itemString);
      }
      itemIndex++;
    }
    outputFile.WriteLine(XmlSerializationHelper.GetRootEndElementString(modelBody));
    Console.WriteLine($"\nEnumerated: {itemIndex} items");
    totalItemsCount = itemIndex;
    var t4 = DateTime.Now;
    Console.WriteLine($"Test duration: {(t4 - t0).TotalMilliseconds} ms");
    if (verbose)
      Console.WriteLine("-------------------------------------------------");

    if (totalItemsCount == 0)
    {
      Console.WriteLine($"✗ Body items count is zero");
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }

  /// <summary>
  /// Creates a StreamWriter for the specified file path with retry logic in case of IOException.
  /// The method will attempt to create the file up to maxAttempts times, with an exponential backoff delay between attempts.
  /// </summary>
  /// <param name="filePath"></param>
  /// <param name="maxAttempts"></param>
  /// <param name="initialDelayMs"></param>
  /// <returns></returns>
  private static StreamWriter CreateTextWithRetry(string filePath, int maxAttempts = 5, int initialDelayMs = 100)
  {
    int delayMs = initialDelayMs;
    IOException? lastIOException = null;

    for (int attempt = 1; attempt <= maxAttempts; attempt++)
    {
      try
      {
        return File.CreateText(filePath);
      }
      catch (IOException ex) when (attempt < maxAttempts)
      {
        lastIOException = ex;
        System.Threading.Thread.Sleep(delayMs);
        delayMs *= 2;
      }
    }

    throw lastIOException ?? new IOException($"Could not create file: {filePath}");
  }



  /// <summary>
  /// Tests body items deserialization. Xml input is read from a file named "BodySerializationTestOutput.xml" in the same directory as the sample file.
  /// A temporary copy of the sample file is created with the deserialized body items.
  /// </summary>
  private bool TestBodyItemsDeserialization(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");

    if (!File.Exists(SampleFilePath))
    {
      Console.WriteLine($"✗ Sample file not found: {SampleFilePath}");
      return false;
    }
    var tempFileName = Path.Combine(Path.GetDirectoryName(SampleFilePath) ?? string.Empty, Path.GetFileNameWithoutExtension(SampleFilePath) + "2" + ".docx" /*Path.GetExtension(SampleFilePath)*/);
    File.Copy(SampleFilePath, tempFileName, true);


    var inputFileName = Path.Combine(Path.GetDirectoryName(SampleFilePath)!, "BodySerializationTestOutput.xml");
    var testFileName = Path.ChangeExtension(tempFileName, ".xml");

    var t0 = DateTime.Now;
    using (var wordDoc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(tempFileName, true))
    {
      //Console.WriteLine($"Open OpenXml file duration: {(t1 - t0).TotalMilliseconds} ms");

      var openXmlBody = wordDoc.MainDocumentPart?.Document?.Body;
      if (openXmlBody == null)
      {
        Console.WriteLine("✗ OpenXml body not found");
        return false;
      }

      Body modelBody = new DocumentModel.Wordprocessing.Body(openXmlBody);

      //Console.WriteLine($"LoadData duration: {(t3 - t2).TotalMilliseconds} ms");
      if (verbose)
        Console.WriteLine("-------------------------------------------------");
      var xDocument = XDocument.Load(inputFileName);
      var root = xDocument.Root;
      if (root == null || root.Name.LocalName != "Body")
      {
        Console.WriteLine($"✗ Invalid root element. It should be 'Body', but was '{root?.Name}'");
        return false;
      }
      var xmlFileItemsCount = root.Elements().Count();
      if (xmlFileItemsCount == 0)
      {
        Console.WriteLine($"✗ Xml file items count is zero");
      }
      modelBody.Clear();
      Console.WriteLine($"Deserializing Body from {inputFileName}");
      int itemIndex = 0;

      foreach (var element in root.Elements())
      {
        //if (verbose)
        //  Console.WriteLine($"Deserializing element: {element.Name}");
        var t1 = DateTime.Now;
        var modelElement = DeserializeModelElement(element)!;
        var t2 = DateTime.Now;
        TotalXmlDeserialization += (t2 - t1).TotalMilliseconds;
        if (verbose)
          Console.WriteLine($"Item[{itemIndex}]: {modelElement}");
        else
        {
          if (itemIndex % 100 == 0)
            Console.Write(".");
        }
        itemIndex++;
        //if (modelElement is DMW.Paragraph paragraph && paragraph.ParagraphId== 0x0FCF5CCA)
        //  Debug.WriteLine($"Deserialized Paragraph {paragraph.ParagraphId}");

        modelBody.Add(modelElement);
      }
      var itemsCount = modelBody.Items.Count();
      Console.WriteLine($"\nDeserialized: {itemsCount} Items. Xml file items count was: {xmlFileItemsCount}");
      var t4 = DateTime.Now;
      if (verbose)
        Console.WriteLine($"Test duration: {(t4 - t0).TotalMilliseconds} ms");

      wordDoc.Save();
    }

    using (var reloaded = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(tempFileName, false))
    {
      // Generate the compare XML from the persisted package state (after Save + reload),
      // not from the in-memory pre-save DOM snapshot.
      var reloadedOpenXml = reloaded.MainDocumentPart?.Document?.OuterXml ?? string.Empty;
      var formattedOpenXml = reloadedOpenXml.FormatXml(false);
      using (var outputXml = File.CreateText(testFileName))
      {
        outputXml.Write(formattedOpenXml);
      }
    }

    if (verbose)
      Console.WriteLine("-------------------------------------------------");

    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;

  }


  /// <summary>
  /// Compares the deserialized body items with the original document body items by comparing the XML files.
  /// </summary>
  /// <param name="verbose"></param>
  /// <returns></returns>
  private bool ValidateItemsDeserialization(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var tempFileName = Path.Combine(Path.GetDirectoryName(SampleFilePath) ?? string.Empty, Path.GetFileNameWithoutExtension(SampleFilePath) + "2" + Path.GetExtension(SampleFilePath));
    File.Copy(SampleFilePath, tempFileName, true);

    var testFileName = Path.ChangeExtension(tempFileName, ".xml");
    var validFileName = Path.ChangeExtension(SampleFilePath, ".xml");

    var diffFileName = Path.ChangeExtension(testFileName, "diff");
    if (File.Exists(diffFileName))
      File.Delete(diffFileName);

    var comparer = new XmlComparer { HeadLevel = 3 };
    var ok = comparer.CompareXmlFiles(testFileName, validFileName, verbose, out var differences);
    Console.WriteLine(); // new line at the end of the progress dots
    if (!ok)
    {
      if (differences != null)
      {
        Console.WriteLine("Generating diff File");
        EmitDiffFile(differences, diffFileName, verbose, 100);

        Console.WriteLine($"  Deserialized body differs from source.");
        Console.WriteLine($"  {differences.Count()} differences found.");
        Console.WriteLine($"  Differences written to {diffFileName}\n");
        Console.WriteLine($"✗ {TestName} {testMethodName} test failed\n");
      }
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }

  private void EmitDiffFile(Differences differences, string diffFileName, bool verbose, int diffLimit = 0)
  {
    var diffCounter = 0;
    using (var diffWriter = File.CreateText(diffFileName))
    {
      var diffs = differences.OrderBy(diff => diff.TestFileLineNumber).ToList();
      //foreach (var diffEntry in differences.OrderBy(diff=>diff.TestFileLineNumber))
      //{
      //  diffWriter.WriteLine($"{diffEntry.TestFileLineNumber}:{diffEntry.Message}");
      //  //diffEntry.WriteDiffEntry(diffWriter);
      //  //diffWriter.WriteLine("--------------------------------");
      //  //diffCounter++;
      //  //if (diffLimit > 0 && diffCounter == diffLimit)
      //  //  break;
      //}
      foreach (var headElement in diffs.GroupBy(de => de.HeadElement))
      {
        if (headElement.Key != null)
          diffWriter.WriteLine($"=== {headElement.Key.GetStartTag()} ===");

        foreach (var groupElement in headElement.GroupBy(de => de.GroupElement))
        {
          foreach (var entry in groupElement)
            entry.AddMessageToTestElement();
          var diffEntry = groupElement.Last();
          if (!verbose)
          {
            if (diffCounter % 10 == 0)
              Console.Write(".");
          }
          diffWriter.WriteLine($"Test file line number: {diffEntry.TestFileLineNumber}");
          diffEntry.WriteDiffEntry(diffWriter);
          diffWriter.WriteLine("--------------------------------");
          diffCounter++;
          if (diffCounter == diffLimit)
            break;
        }
      }
    }
    if (!verbose)
      Console.WriteLine();
  }

  private void AddComment(DiffEntry diffEntry)
  {
    // Implementation for adding a comment based on the diffEntry
  }

  /// <summary>
  /// Validates the OpenXml document using the OpenXmlValidator. It checks for any validation errors and outputs them to the console. Returns true if the document is valid, otherwise false.
  /// </summary>
  /// <param name="verbose"></param>
  /// <returns></returns>
  private bool ValidateOpenXmlDocument(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var testFileName = Path.Combine(Path.GetDirectoryName(SampleFilePath) ?? string.Empty, Path.GetFileNameWithoutExtension(SampleFilePath) + "2" + ".docx");
    // testFileName = SampleFilePath;

    using var doc = DXPP.WordprocessingDocument.Open(testFileName, false);
    var validator = new OpenXmlValidator(DX.FileFormatVersions.Microsoft365);

    bool ok = true;
    foreach (var e in validator.Validate(doc))
    {
      Console.WriteLine(
        $"{e.Description}" +
        $"\nType: {e.ErrorType}\nPart: {e.Part?.Uri}\nPath: {e.Path?.XPath}\nNode: {e.Node?.OuterXml}\n");
      ok = false;
    }
    if (ok)
      Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    else
      Console.WriteLine($"✗ {TestName} {testMethodName} test failed\n");

    return ok;
  }

  /// <summary>
  /// Tests serializing the document body Sections collection.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  private bool TestBodySectionsSerialization(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");

    if (!File.Exists(SampleFilePath))
    {
      Console.WriteLine($"✗ Sample file not found: {SampleFilePath}");
      return false;
    }
    var outputFileName = Path.Combine(Path.GetDirectoryName(SampleFilePath)!, "BodySerializationTestOutput.xml");
    using var outputFile = File.CreateText(outputFileName);

    var t0 = DateTime.Now;

    using var wordDoc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(SampleFilePath, false);
    //Console.WriteLine($"Open OpenXml file duration: {(t1 - t0).TotalMilliseconds} ms");

    var openXmlBody = wordDoc.MainDocumentPart?.Document?.Body;
    if (openXmlBody == null)
    {
      Console.WriteLine("✗ OpenXml body not found");
      return false;
    }

    Body modelBody = new DocumentModel.Wordprocessing.Body(openXmlBody);
    if (verbose)
      Console.WriteLine("-------------------------------------------------");
    int sectionIndex = 0;
    int sectionsCount = 0;
    int totalRangeItemsCount = 0;
    outputFile.WriteLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
    outputFile.WriteLine("<Body>");
    foreach (var section in modelBody.Sections)
    {
      //Debug.WriteLine($"Section {sectionIndex}");
      DMW.Range range = section.Range;
      var rangeItems = range.Items;
      var rangeItemsCount = rangeItems.Count();
      totalRangeItemsCount += rangeItemsCount;
      if (verbose)
      {
        Console.WriteLine($"Section {sectionIndex}");
        Console.WriteLine($"Range: Start={range.Start}, End={range.End}, ItemsCount={rangeItemsCount}");
      }
      else
        Console.Write(".");
      var t2 = DateTime.Now;
      string sectionString = SerializeObjectToXml(section, omitXmlDeclaration: true);
      var t3 = DateTime.Now;
      TotalXmlSerialization += (t3 - t2).TotalMilliseconds;
      if (sectionString != string.Empty)
      {
        outputFile.WriteLine(sectionString);
      }
      sectionIndex++;
      sectionsCount++;

    }
    Console.WriteLine($"\nEnumerated: {sectionsCount} Sections with total {totalRangeItemsCount} Range Items");
    var bodyItemsCount = modelBody.Items.Count();
    if (totalRangeItemsCount != bodyItemsCount)
    {
      Console.WriteLine($"✗ Body items count mismatch: {bodyItemsCount} vs {totalRangeItemsCount}");
      return false;
    }
    outputFile.WriteLine("</Body>");
    var t4 = DateTime.Now;
    Console.WriteLine($"Test duration: {(t4 - t0).TotalMilliseconds} ms");
    if (verbose)
      Console.WriteLine("-------------------------------------------------");


    if (sectionsCount == 0)
    {
      Console.WriteLine($"✗ Body Sections count is zero");
      return false;
    }


    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }


}
