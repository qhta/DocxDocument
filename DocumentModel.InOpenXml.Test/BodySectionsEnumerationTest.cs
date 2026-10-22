namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Tests reading document sections from a sample file.
/// </summary>
public class BodySectionsEnumerationTest : _AbstractTestClass
{
  private const string SampleFilePath = @"D:\OneDrive\VS\Projects\DocxDocument\Samples\_Jakość oprogramowania2.zip";

  /// <summary>
  /// Runs all body read tests.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    var t0 = DateTime.Now;
    if (!TestEnumerateBodySectionPropertiesRead(false)) return false;

    if (!TestEnumerateBodySectionsRead(false)) return false;
    var t1 = DateTime.Now;
    TotalLoadFromOpenXml += (t1 - t0).TotalMilliseconds;

    return true;
  }


  /// <summary>
  /// Tests enumerating the document body Section Properties data read.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  private bool TestEnumerateBodySectionPropertiesRead(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");

    if (!File.Exists(SampleFilePath))
    {
      Console.WriteLine($"✗ Sample file not found: {SampleFilePath}");
      return false;
    }

    var t0 = DateTime.Now;
    using var wordDoc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(SampleFilePath, false);
    var t1 = DateTime.Now;
    //Console.WriteLine($"Open OpenXml file duration: {(t1 - t0).TotalMilliseconds} ms");

    var openXmlBody = wordDoc.MainDocumentPart?.Document?.Body;
    if (openXmlBody == null)
    {
      Console.WriteLine("✗ OpenXml body not found");
      return false;
    }


    var t2 = DateTime.Now;

    Body modelBody = new DocumentModel.Wordprocessing.Body(openXmlBody);
    var t3 = DateTime.Now;
    //Console.WriteLine($"LoadData duration: {(t3 - t2).TotalMilliseconds} ms");
    if (verbose)
      Console.WriteLine("-------------------------------------------------");
    int paragraphIndex = 0;
    int sectionPropertiesCount = 0;
    List<TimeSpan> paraTimeSpan = new List<TimeSpan>();
    foreach (var item in modelBody.Paragraphs)
    {
      // get shallow data for Paragraph items
      if (item is Paragraph paragraph)
      {
        var paraId = paragraph.ParagraphId;
        var t5 = DateTime.Now;
        var paraProperties = paragraph.ParagraphProperties;
        var t6 = DateTime.Now;
        paraTimeSpan.Add(t6 - t5);
        if (paraProperties?.SectionProperties != null)
        {
          sectionPropertiesCount++;

          if (verbose)
          {
            Console.WriteLine($"Paragraph[{paragraphIndex}]: ID={paraId}");
            {
              string paraPropertiesString = SerializeObjectToXml(paraProperties!, omitXmlDeclaration: true);
              if (paraPropertiesString != string.Empty)
                Console.WriteLine(paraPropertiesString);
            }
          }
          else
            Console.Write(".");
          paragraphIndex++;
        }
      }
    }
    Console.WriteLine($"\nEnumerated: {sectionPropertiesCount} Section Properties");
    if (verbose)
      if (paraTimeSpan.Any())
        Console.WriteLine($"Mean Section Properties read duration: {paraTimeSpan.Average(t => t.TotalMilliseconds)} ms");


    var t4 = DateTime.Now;
    //Console.WriteLine($"Get Model items duration: {(t4 - t3).TotalMilliseconds} ms");
    t3 = t4;
    if (verbose)
      Console.WriteLine("-------------------------------------------------");


    if (sectionPropertiesCount == 0)
    {
      Console.WriteLine($"✗ Body Section Properties count is zero");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }


  /// <summary>
  /// Tests enumerating the document body Sections collection read.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  private bool TestEnumerateBodySectionsRead(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");

    if (!File.Exists(SampleFilePath))
    {
      Console.WriteLine($"✗ Sample file not found: {SampleFilePath}");
      return false;
    }

    var t0 = DateTime.Now;
    using var wordDoc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(SampleFilePath, false);
    var t1 = DateTime.Now;
    //Console.WriteLine($"Open OpenXml file duration: {(t1 - t0).TotalMilliseconds} ms");

    var openXmlBody = wordDoc.MainDocumentPart?.Document?.Body;
    if (openXmlBody == null)
    {
      Console.WriteLine("✗ OpenXml body not found");
      return false;
    }


    var t2 = DateTime.Now;

    Body modelBody = new DocumentModel.Wordprocessing.Body(openXmlBody);
    var t3 = DateTime.Now;
    //Console.WriteLine($"LoadData duration: {(t3 - t2).TotalMilliseconds} ms");
    if (verbose)
      Console.WriteLine("-------------------------------------------------");
    int sectionIndex = 0;
    int sectionsCount = 0;
    int totalRangeItemsCount = 0;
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
        if (section.Paragraph != null)
          Console.WriteLine($"Paragraph ID: {section.Paragraph.ParagraphId}");
        string sectionString = SerializeObjectToXml(section, omitXmlDeclaration: true);
        if (sectionString != string.Empty)
          Console.WriteLine(sectionString);
        Console.WriteLine($"Range: Start={range.Start}, End={range.End}, ItemsCount={rangeItemsCount}");
      }
      else
        Console.Write(".");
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
    var t4 = DateTime.Now;
    //Console.WriteLine($"Get Model items duration: {(t4 - t3).TotalMilliseconds} ms");
    t3 = t4;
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
