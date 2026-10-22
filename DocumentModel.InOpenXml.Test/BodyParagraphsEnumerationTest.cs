namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Tests enumerating the document body Paragraphs.
/// </summary>
public class BodyParagraphsEnumerationTest : _AbstractTestClass
{
  private const string SampleFilePath = @"D:\OneDrive\VS\Projects\DocxDocument\Samples\_Jakość oprogramowania2.zip";

  /// <summary>
  /// Runs all body read tests.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    var t0 = DateTime.Now;

    if (!TestEnumerateBodyParagraphWithShallowDataRead(false)) return false;

    if (!TestEnumerateBodyParagraphPropertiesRead(false)) return false;
    
    var t1 = DateTime.Now;
    TotalLoadFromOpenXml += (t1 - t0).TotalMilliseconds;

    return true;
  }

  /// <summary>
  /// Tests enumerating the document body Paragraph items with shallow data read (without loading full data for each Paragraph).
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  private bool TestEnumerateBodyParagraphWithShallowDataRead(bool verbose)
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
    if (verbose)
      Console.WriteLine($"Open OpenXml file duration: {(t1 - t0).TotalMilliseconds} ms");

    var openXmlBody = wordDoc.MainDocumentPart?.Document?.Body;
    if (openXmlBody == null)
    {
      Console.WriteLine("✗ OpenXml body not found");
      return false;
    }


    var t2 = DateTime.Now;

    Body modelBody = new DocumentModel.Wordprocessing.Body(openXmlBody);
    var t3 = DateTime.Now;
    if (verbose)
      Console.WriteLine($"LoadData duration: {(t3 - t2).TotalMilliseconds} ms");
    if (verbose)
      Console.WriteLine("-------------------------------------------------");
    int paragraphIndex = 0;
    int paragraphsCount = 0;
    int paraIdsCount = 0;
    int textIdsCount = 0;
    int additionIdsCount = 0;
    int deletionIdsCount = 0;
    int propertiesIdsCount = 0;
    int runAdditionIdsCount = 0;
    int markIdsCount = 0;
    int noSpellErrorsCount = 0;
    List<HexInt> paraIds = new List<HexInt>();
    foreach (var item in modelBody.Paragraphs)
    {
      if (verbose)
      {
        Console.WriteLine($"{paragraphIndex}: {item.GetType().Name}");
      }
      // get shallow data for Paragraph items
      if (item is Paragraph paragraph)
      {
        var paraId = paragraph.ParagraphId;
        if (paraId != null)
          paraIdsCount++;
        var textId = paragraph.TextId;
        if (textId != null)
          textIdsCount++;
        var additionId = paragraph.RsidParagraphAddition;
        if (additionId != null)
          additionIdsCount++;
        var deletionId = paragraph.RsidParagraphDeletion;
        if (deletionId != null)
          deletionIdsCount++;
        var propertiesId = paragraph.RsidParagraphProperties;
        if (propertiesId != null)
          propertiesIdsCount++;
        var runAdditionId = paragraph.RsidRunAdditionDefault;
        if (runAdditionId != null)
          runAdditionIdsCount++;
        var markId = paragraph.RsidParagraphMarkRevision;
        if (markId != null)
          markIdsCount++;
        var noSpellError = paragraph.NoSpellError;
        if (noSpellError != null)
          noSpellErrorsCount++;

        if (verbose)
          Console.WriteLine($"Paragraph: ID={paraId}, TextID={textId}, AddID={additionId}, DelID={deletionId}, PropsID={propertiesId}, RunAddID={runAdditionId}, MarkID={markId}, NoSpellError={noSpellError}");
        if (paraIds.Contains((HexInt)paraId!))
        {
          Console.WriteLine($"✗ Duplicate paragraph ID found: {paraId}");
        }
        else
        {
          paraIds.Add((HexInt)paraId!);
        }
        paragraphIndex++;
      }
    }
    paragraphsCount = paragraphIndex;
    Console.WriteLine($"Enumerated: {paragraphsCount} paragraphs, {paraIdsCount} parIDs, {textIdsCount} textIDs" +
                        $", {additionIdsCount} addIDs, {deletionIdsCount} delIDs, {propertiesIdsCount} propIDs, {runAdditionIdsCount} runAddIDs, {markIdsCount} markIDs, {noSpellErrorsCount} noSpellErrors");

    var t4 = DateTime.Now;
    if (verbose)
      Console.WriteLine($"Get Model items duration: {(t4 - t3).TotalMilliseconds} ms");
    t3 = t4;
    if (verbose)
      Console.WriteLine("-------------------------------------------------");
    if (paragraphsCount == 0)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} Body paragraphs count is zero");
      return false;
    }

    if (paraIdsCount == 0)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} Body paragraph IDs count is zero");
      return false;
    }
    if (paraIdsCount != paragraphsCount)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} Body paragraph IDs count mismatch: {paraIdsCount} vs {paragraphsCount}");
      return false;
    }
    if (textIdsCount == 0)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} Body text IDs count is zero");
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }


  /// <summary>
  /// Tests enumerating the document body Paragraph Properties data read.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  private bool TestEnumerateBodyParagraphPropertiesRead(bool verbose)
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
    Console.WriteLine($"Open OpenXml file duration: {(t1 - t0).TotalMilliseconds} ms");

    var openXmlBody = wordDoc.MainDocumentPart?.Document?.Body;
    if (openXmlBody == null)
    {
      Console.WriteLine("✗ OpenXml body not found");
      return false;
    }


    var t2 = DateTime.Now;

    Body modelBody = new DocumentModel.Wordprocessing.Body(openXmlBody);
    var t3 = DateTime.Now;
    Console.WriteLine($"LoadData duration: {(t3 - t2).TotalMilliseconds} ms");
    if (verbose)
      Console.WriteLine("-------------------------------------------------");
    int paragraphIndex = 0;
    int paragraphsCount = 0;
    int paraPropertiesCount = 0;
    List<TimeSpan> paraTimeSpan = new List<TimeSpan>();
    foreach (var item in modelBody.Paragraphs)
    {
      // get shallow data for Paragraph items
      if (item is Paragraph paragraph)
      {
        var paraId = paragraph.ParagraphId;
        var t5 = DateTime.Now;
        var paraProperties = paragraph.ParagraphProperties;

        if (paraProperties != null)
        {
          paraPropertiesCount++;
        }
        if (verbose)
        {
          Console.WriteLine($"Paragraph[{paragraphIndex}]: ID={paraId}");
          if (paraProperties != null)
          {
            string paraPropertiesString = SerializeObjectToXml(paraProperties!, omitXmlDeclaration: true);
            if (paraPropertiesString != string.Empty)
              Console.WriteLine(paraPropertiesString);
          }
        }
        else
        {
          if (paragraphIndex % 100 == 0)
            Console.Write(".");
        }
        paragraphIndex++;
        var t6 = DateTime.Now;
        paraTimeSpan.Add(t6 - t5);
      }
    }
    paragraphsCount = paragraphIndex;
    Console.WriteLine($"\nEnumerated: {paragraphsCount} paragraphs, {paraPropertiesCount} Paragraph Properties");
    if (verbose)
     if (paraTimeSpan.Any())
       Console.WriteLine($"Mean Paragraph Properties read duration: {paraTimeSpan.Average(t => t.TotalMilliseconds)} ms");

    var t4 = DateTime.Now;
    if (verbose)
      Console.WriteLine($"Get Model items duration: {(t4 - t3).TotalMilliseconds} ms");
    t3 = t4;
    if (verbose)
      Console.WriteLine("-------------------------------------------------");
    if (paragraphsCount == 0)
    {
      Console.WriteLine($"✗ Body paragraphs count is zero");
      return false;
    }

    if (paraPropertiesCount == 0)
    {
      Console.WriteLine($"✗ Body paragraph Properties count is zero");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }


}
