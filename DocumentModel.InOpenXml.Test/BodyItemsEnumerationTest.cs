namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Tests enumerating the document body items;
/// </summary>
public class BodyItemsEnumerationTest : _AbstractTestClass
{
  private const string SampleFilePath = @"D:\OneDrive\VS\Projects\DocxDocument\Samples\_Jakość oprogramowania2.zip";

  /// <summary>
  /// Runs all body read tests.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  public override bool Run(bool verbose)
  {
    var t0 = DateTime.Now;
    if (!TestCountBodyItems(verbose)) return false;

    if (!TestCheckBodyEmpty(verbose)) return false;

    if (!TestEnumerateBodyItems(false)) return false;


    var t1 = DateTime.Now;
    TotalLoadFromOpenXml += (t1 - t0).TotalMilliseconds;

    return true;
  }

  /// <summary>
  /// Tests checking document body items count.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  private bool TestCountBodyItems(bool verbose)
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


    var openXmlCount = openXmlBody.ChildElements.Count;
    var t2 = DateTime.Now;
    if (verbose)
      Console.WriteLine($"OpenXml body elements count: {openXmlCount}");
    //Console.WriteLine($"Get OpenXml body elements count duration: {(t2 - t1).TotalMilliseconds} ms");

    Body modelBody = new DocumentModel.Wordprocessing.Body(openXmlBody);
    var t3 = DateTime.Now;
    //Console.WriteLine($"TryLoadData duration: {(t3 - t2).TotalMilliseconds} ms");
    var modelCount = modelBody.Items.Count;
    var t4 = DateTime.Now;
    if (verbose)
      Console.WriteLine($"Model body elements count: {modelCount}");
    //Console.WriteLine($"Get Model items elements count duration: {(t4 - t3).TotalMilliseconds} ms");
    t3 = t4;
    if (modelCount != openXmlCount)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} items count mismatch: model={modelCount}, openXml={openXmlCount}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }

  /// <summary>
  /// Tests checking if the document body is empty.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  private bool TestCheckBodyEmpty(bool verbose)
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
    // Console.WriteLine($"Open OpenXml file duration: {(t1 - t0).TotalMilliseconds} ms");

    var openXmlBody = wordDoc.MainDocumentPart?.Document?.Body;
    if (openXmlBody == null)
    {
      Console.WriteLine("✗ OpenXml body not found");
      return false;
    }


    var openXmlIsEmpty = !openXmlBody.ChildElements.Any();
    var t2 = DateTime.Now;
    if (verbose)
      Console.WriteLine($"OpenXml body is empty: {openXmlIsEmpty}");
    //Console.WriteLine($"Check OpenXml body elements is empty duration: {(t2 - t1).TotalMilliseconds} ms");

    Body modelBody = new DocumentModel.Wordprocessing.Body(openXmlBody);
    var t3 = DateTime.Now;
    //Console.WriteLine($"TryLoadData duration: {(t3 - t2).TotalMilliseconds} ms");
    var modelCountIsEmpty = modelBody.Items.IsEmpty();
    var t4 = DateTime.Now;
    if (verbose)
      Console.WriteLine($"Model body is empty: {modelCountIsEmpty}");
    //Console.WriteLine($"Get Model items is empty duration: {(t4 - t3).TotalMilliseconds} ms");
    t3 = t4;
    if (modelCountIsEmpty != openXmlIsEmpty)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} items count mismatch: model={modelCountIsEmpty}, openXml={openXmlIsEmpty}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }


  /// <summary>
  /// Tests enumerating the document body items (shallow enumeration).
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  private bool TestEnumerateBodyItems(bool verbose)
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
    //Console.WriteLine($"TryLoadData duration: {(t3 - t2).TotalMilliseconds} ms");
    var itemsCount = 0;
    if (verbose)
      Console.WriteLine("-------------------------------------------------");
    int itemIndex = 0;
    foreach (var item in modelBody.Items)
    {
      if (verbose)
        Console.WriteLine($"{itemIndex}: {item.GetType().Name}");
      itemIndex++;
    }
    Console.WriteLine($"Enumerated: {itemIndex} items");
    itemsCount = itemIndex;
    
    var t4 = DateTime.Now;
    //Console.WriteLine($"Get Model items duration: {(t4 - t3).TotalMilliseconds} ms");
    t3 = t4;
    if (verbose)
      Console.WriteLine("-------------------------------------------------");

    if (itemsCount == 0)
    {
      Console.WriteLine($"✗ Body items count is zero");
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }

}
