namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for Styles DocDefaults DefaultParagraphProperties.
/// </summary>
public class StyleDocDefaultsParagraphPropertiesTest : _AbstractModelTestClass<Styles>
{
  private new readonly string TestFileName = Path.Combine(TestFileDir, "StyleDocDefaultsParagraphPropertiesTest.docx");


  ///// <summary>
  ///// Tests setting sample Styles to a new document and outputs the result to the console.
  ///// </summary>
  ///// <returns>true if the document Styles are successfully stored and verified; otherwise, false.</returns>
  //protected override bool TestStoreDataInOpenXmlDocument(bool verbose)
  //{
  //  var testMethodName = GetInvokingMethodName();
  //  Console.WriteLine($"--- {TestName} {testMethodName} ---");
  //  var testData = CreateSampleData();
  //  using (var document = Document.Open(TestFileName, FileMode.CreateNew))
  //  {
  //    document.Styles = testData;
  //  }

  //  Styles storedData;
  //  using (var document = Document.Open(TestFileName))
  //  {
  //    storedData = document.Styles ?? throw new InvalidOperationException("Styles not found.");
  //  }

  //  var xmlSerializer = new XmlSerializer(typeof(Styles));
  //  string xmlString;
  //  using (var stringWriter = new StringWriter())
  //  using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
  //  {
  //    xmlSerializer.Serialize(xmlWriter, storedData);
  //    xmlString = stringWriter.ToString();
  //  }
  //  if (verbose)
  //    Console.WriteLine("Styles reloaded from document:\n" + xmlString);

  //  if (!TestHelper.CompareTestData(testData, storedData, "testData", "storedData", out var message))
  //  {
  //    Console.WriteLine($"✗ {TestName} {testMethodName} test FAILED: {message}");
  //    return false;
  //  }

  //  Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
  //  return true;
  //}

  ///// <summary>
  ///// Tests updating the Styles of a document and outputs the result to the console.
  ///// </summary>
  ///// <returns>true if the document Styles are successfully updated and verified; otherwise, false.</returns>
  //protected override bool TestUpdateDataInOpenXmlDocument(bool verbose)
  //{
  //  var testMethodName = GetInvokingMethodName();
  //  Console.WriteLine($"--- {TestName} {testMethodName} ---");
  //  var testData = CreateSampleData();
  //  using (var document = Document.Open(TestFileName, FileMode.CreateNew))
  //  {
  //    document.Styles = testData;
  //  }

  //  testData.DocDefaults = CreateSampleDocDefaults(isUpdated: true);

  //  Styles? storedData;
  //  using (var document = Document.Open(TestFileName))
  //  {
  //    storedData = document.Styles;
  //    if (storedData?.DocDefaults != null)
  //    {
  //      TestHelper.CopyTestData(testData.DocDefaults, storedData.DocDefaults);
  //    }
  //  }

  //  var xmlSerializer = new XmlSerializer(typeof(Styles));
  //  string xmlString;
  //  using (var stringWriter = new StringWriter())
  //  using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
  //  {
  //    xmlSerializer.Serialize(xmlWriter, storedData);
  //    xmlString = stringWriter.ToString();
  //  }
  //  if (verbose)
  //    Console.WriteLine($"Updated document doc defaults Paragraph properties:\n" + xmlString);

  //  if (storedData == null)
  //  {
  //    Console.WriteLine($"✗ {TestName} {testMethodName} XML Deserialization returned null");
  //    return false;
  //  }

  //  if (!TestHelper.CompareTestData(testData, storedData, "testData", "storedData", out var message))
  //  {
  //    Console.WriteLine($"✗ {TestName} {testMethodName} test FAILED: {message}");
  //    return false;
  //  }

  //  Console.WriteLine($"✓ {TestName} {testMethodName} test passed\n");
  //  return true;
  //}

  /// <summary>
  /// Tests validating the OpenXml generated from the document containing sample Styles against the OpenXml schema.
  /// </summary>
  /// <returns>true if the OpenXml is valid according to the schema; otherwise, false.</returns>
  protected override bool TestValidateOpenXml(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var testData = CreateSampleData();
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
        Console.WriteLine($"✗ {TestName} {testMethodName} test FAILED - issues found:");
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

  /// <summary>
  /// Creates a sample Styles object with DocDefaults DefaultParagraphProperties.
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
      DefaultParagraphProperties = BaseParagraphPropertiesTest.CreateSampleParagraphProperties(isUpdated)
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

  /// <summary>
  /// Deserializes a Styles object from an XML string.
  /// </summary>
  /// <param name="xml">The XML string to deserialize.</param>
  /// <returns>The deserialized Styles object, or null if deserialization fails.</returns>
  private Styles? DeserializeFromXml(string xml)
  {
    var xmlSerializer = new XmlSerializer(typeof(Styles));
    using (var stringReader = new StringReader(xml))
    {
      return (Styles?)xmlSerializer.Deserialize(stringReader);
    }
  }

  /// <summary>
  /// Serializes a Styles object to a JSON string.
  /// </summary>
  /// <param name="props">The Styles object to serialize.</param>
  /// <returns>The serialized JSON string.</returns>
  private string SerializeToJson(Styles props)
  {
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    return JsonSerializer.Serialize(props, jsonOptions);
  }

  /// <summary>
  /// Deserializes a Styles object from a JSON string.
  /// </summary>
  /// <param name="json">The JSON string to deserialize.</param>
  /// <returns>The deserialized Styles object, or null if deserialization fails.</returns>
  private Styles? DeserializeFromJson(string json)
  {
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    return JsonSerializer.Deserialize<Styles>(json, jsonOptions);
  }


  /// <summary>
  /// Gets the OpenXml representation of the model collection from the specified document.
  /// </summary>
  /// <param name="document">The document from which to retrieve the OpenXml representation.</param>
  /// <returns>The OpenXml representation of the model collection.</returns>
  protected override string GetOpenXmlFromDocument(Document document)
  {
    return document.WordprocessingDocument!.MainDocumentPart!.StyleDefinitionsPart!.Styles!.OuterXml;
  }
}