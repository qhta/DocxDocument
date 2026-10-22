namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for Styles DocDefaults DefaultRunProperties.
/// </summary>
public class StyleDocDefaultsRunPropertiesTest : _AbstractModelTestClass<Styles>
{
  private new readonly string TestFileName = Path.Combine(TestFileDir, "StyleDocDefaultsRunPropertiesTest.docx");

  /// <summary>
  /// Runs all Styles DocDefaults DefaultRunProperties tests.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    whichTests &= WhichTest.XmlSerialization | WhichTest.JsonSerialization | WhichTest.StoreInOpenXml |
                  WhichTest.ValidateInOpenXml;
    return base.Run(whichTests, verbose);
  }

  /// <summary>
  /// Tests XML serialization and deserialization of Styles DocDefaults DefaultRunProperties.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  protected override bool TestXmlSerialization(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");

    var testData = CreateSampleData();
    var xmlSerializer = new XmlSerializer(typeof(Styles));
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, testData);
      xmlString = stringWriter.ToString();
    }
    if (verbose)
      Console.WriteLine("Serialized XML:\n" + xmlString);

    Styles? deserialized;
    using (var stringReader = new StringReader(xmlString))
    {
      deserialized = (Styles?)xmlSerializer.Deserialize(stringReader);
    }
    if (deserialized == null)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} XML Deserialization returned null");
      return false;
    }
    if (!TestHelper.CompareTestData(testData, deserialized, "testData", "deserialized", out var message))
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} test FAILED: {message}");
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }

  /// <summary>
  /// Tests JSON serialization and deserialization of Styles DocDefaults DefaultRunProperties.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  protected override bool TestJsonSerialization(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var testData = CreateSampleData();
    var jsonOptions = JsonConfig.Options;
    string jsonString = JsonSerializer.Serialize(testData, jsonOptions);
    if (verbose)
      Console.WriteLine("Serialized JSON:\n" + jsonString);

    var deserialized = JsonSerializer.Deserialize<Styles>(jsonString, jsonOptions);
    if (deserialized == null)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} JSON Deserialization returned null");
      return false;
    }
    if (!TestHelper.CompareTestData(testData, deserialized, "testData", "deserialized", out var message))
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} test FAILED: {message}");
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }

  /// <summary>
  /// Tests setting sample Styles to a new document and outputs the result to the console.
  /// </summary>
  /// <returns>true if the document Styles are successfully stored and verified; otherwise, false.</returns>
  protected override bool TestStoreDataInOpenXmlDocument(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    Styles testData = CreateSampleData();
    using (var document = Document.Open(TestFileName, FileMode.CreateNew))
    {
      document.Styles = testData;
    }

    Styles storedData;
    using (var document = Document.Open(TestFileName))
    {
      storedData = document.Styles ?? throw new InvalidOperationException("Styles not found.");
    }

    var xmlSerializer = new XmlSerializer(typeof(Styles));
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, storedData);
      xmlString = stringWriter.ToString();
    }
    if (verbose)
      Console.WriteLine("Styles reloaded from document:\n" + xmlString);

    if (!TestHelper.CompareTestData(testData, storedData, "testData", "storedData", out var message))
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} test FAILED: {message}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }

  /// <summary>
  /// Tests updating the Styles of a document and outputs the result to the console.
  /// </summary>
  /// <returns>true if the document Styles are successfully updated and verified; otherwise, false.</returns>
  protected override bool TestUpdateDataInOpenXmlDocument(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    Styles testData = CreateSampleData();
    using (var document = Document.Open(TestFileName, FileMode.CreateNew))
    {
      document.Styles = testData;
    }

    testData.DocDefaults = CreateSampleDocDefaults(isUpdated: true);

    Styles? storedData;
    using (var document = Document.Open(TestFileName))
    {
      storedData = document.Styles;
      if (storedData?.DocDefaults != null)
      {
        TestHelper.CopyTestData(testData.DocDefaults, storedData.DocDefaults);
      }
    }

    var xmlSerializer = new XmlSerializer(typeof(Styles));
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, storedData);
      xmlString = stringWriter.ToString();
    }
    if (verbose)
      Console.WriteLine($"Updated document doc defaults run properties:\n{xmlString}");

    if (storedData == null)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} XML Deserialization returned null");
      return false;
    }

    if (!TestHelper.CompareTestData(testData, storedData, "testData", "storedData", out var message))
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} test FAILED: {message}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
    return true;
  }

  /// <summary>
  /// Tests validating the OpenXml generated from the document containing sample Styles against the OpenXml schema.
  /// </summary>
  /// <returns>true if the OpenXml is valid according to the schema; otherwise, false.</returns>
  protected override bool TestValidateOpenXml(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    {
      Styles testData = CreateSampleData();
      using (var document = Document.Open(TestFileName, FileMode.CreateNew))
      {
        document.Styles = testData;
      }

      using (var document = Document.Open(TestFileName))
      {
        var openXml = document.WordprocessingDocument!.MainDocumentPart!.StyleDefinitionsPart!.Styles!.OuterXml;
        var formattedOpenXml = openXml.FormatXml(true);
        if (verbose)
          Console.WriteLine(formattedOpenXml);
        var validationResult = OpenXmlSchemaValidator.ValidateXml(formattedOpenXml);
        if (!validationResult.IsValid)
        {
          Console.WriteLine($"✗ {TestName} {testMethodName} testFAILED - issues found:");
          foreach (var message in validationResult.Messages)
          {
            Console.WriteLine($" {message}");
          }
          return false;
        }
      }

      Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
      return true;
    }
  }

  /// <summary>
  /// Creates a sample Styles object with DocDefaults DefaultRunProperties.
  /// </summary>
  /// <returns>A populated Styles object.</returns>
  protected override Styles CreateSampleData()
  {
    var styles = StyleDefinitionsTest.CreateSampleStyles();
    styles.LatentStyles = LatentStylesTest.CreateSampleLatentStyles();
    styles.DocDefaults = CreateSampleDocDefaults();
    return styles;
  }

  private DocDefaults CreateSampleDocDefaults(bool isUpdated = false)
  {
    return new DocDefaults
    {
      DefaultRunProperties = BaseRunPropertiesTest.CreateSampleRunProperties(isUpdated)
    };
  }


  /// <summary>
  /// Serializes a Styles object to an XML string.
  /// </summary>
  /// <param name="props">The Styles object to serialize.</param>
  /// <returns>The serialized XML string.</returns>
  private string SerializeToXml(Styles props)
  {
    var xmlSerializer = new XmlSerializer(typeof(Styles));
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, props);
      return stringWriter.ToString();
    }
  }

}