namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for DocumentModel.Numbering.
/// </summary>
public class NumberingInstancesTest : _AbstractModelTestClass<Numbering>
{
  
  /// <summary>
  /// Tests updating the Numbering of a document and outputs the result to the console.
  /// </summary>
  /// <remarks>This method is intended for use in test scenarios to verify that document Numbering can
  /// be set and serialized correctly. It writes status messages and the serialized properties to the console for
  /// inspection.</remarks>
  /// <returns>true if the document Numbering are successfully updated and verified; otherwise, false.</returns>
  protected override bool TestUpdateDataInOpenXmlDocument(bool verbose)
  {
    Console.WriteLine($"--- {TestName} {GetInvokingMethodName()} ---");
    Numbering testData = CreateSampleData();
    var initialCount = testData.NumberingInstances.Count;
    using (var document = Document.Open(TestFileName, FileMode.CreateNew))
    {
      document.Numbering = testData;
      document.Numbering.NumberingInstances.Add(new NumberingInstance()
      {
        AbstractNumId = 1,
        NumberID = 4,
      });
    }
    using (var document = Document.Open(TestFileName))
    {
      var openXml = document.WordprocessingDocument!.MainDocumentPart!.NumberingDefinitionsPart!.Numbering!.OuterXml;
      var formattedOpenXml = openXml.FormatXml(true);
      if (verbose)
        Console.WriteLine(formattedOpenXml);
      var validationResult = OpenXmlSchemaValidator.ValidateXml(formattedOpenXml);
      if (!validationResult.IsValid)
      {
        Console.WriteLine($"✗ {TestName} {GetInvokingMethodName()} schema validation FAILED - issues found:");
        foreach (var msg in validationResult.Messages)
        {
          Console.WriteLine($" {msg}");
        }
        return false;
      }
    }

    Numbering storedData;
    using (var document = Document.Open(TestFileName))
    {
      storedData = document.Numbering ?? throw new InvalidOperationException("Numbering not found.");
    }

    var xmlSerializer = new XmlSerializer(typeof(Numbering));
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, storedData);
      xmlString = stringWriter.ToString();
    }
    if (verbose)
      Console.WriteLine($"Updated document NumberingInstances:\n{xmlString}");

    var storedCount = storedData.NumberingInstances.Count;
    if (storedCount != initialCount + 1)
    {
      Console.WriteLine($"✗ {TestName} {GetInvokingMethodName()} test FAILED  - new property count is {storedCount}, expected {initialCount + 1}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {GetInvokingMethodName()} test passed\n");
    return true;
  }

  /// <summary>
  /// Creates a sample Numbering object with various property types.
  /// </summary>
  /// <returns>A populated Numbering object.</returns>
  protected override Numbering CreateSampleData()
  {
    var Numbering = new Numbering
    {
      NumberingInstances = CreateSampleNumberingInstances(),
    };
    return Numbering;
  }

  /// <summary>
  /// Creates a collection of sample abstract numbering for use in document formatting.
  /// </summary>
  /// <remarks>This method initializes several abstract numbering with specific properties, such as primary
  /// status and UI priority, to facilitate consistent document styling.</remarks>
  /// <returns>A NumberingInstances object containing predefined abstract numbering, including primary numbering and annotations.</returns>
  private NumberingInstances CreateSampleNumberingInstances()
  {
    var NumberingInstances = new NumberingInstances();
    NumberingInstances.Add(new NumberingInstance()
    {

      AbstractNumId = 1,
      NumberID = 1,
      LevelOverrides = new NumberingLevelOverrides()
      {
        new NumberingLevelOverride()
        {
          LevelIndex = NumLevel.Level1,
          StartOverrideNumberingValue = 1,
        },
        new NumberingLevelOverride()
        {
          LevelIndex = NumLevel.Level3,
          Level = new NumberingLevel()
          {
            LevelIndex = NumLevel.Level3,
            LevelRestart = NumLevel.Level2,
          },
        },

      }
    });

    NumberingInstances.Add(new NumberingInstance()
    {
      AbstractNumId = 2,
      NumberID = 2
    });

    NumberingInstances.Add(new NumberingInstance()
    {
      AbstractNumId = 3,
      NumberID = 3,
    });

    return NumberingInstances;
  }

  /// <summary>
  /// Serializes a Numbering object to an XML string.
  /// </summary>
  /// <param name="props">The Numbering object to serialize.</param>
  /// <returns>The serialized XML string.</returns>
  private string SerializeToXml(Numbering props)
  {
    var xmlSerializer = new XmlSerializer(typeof(Numbering));
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, props);
      return stringWriter.ToString();
    }
  }

  /// <summary>
  /// Deserializes a Numbering object from an XML string.
  /// </summary>
  /// <param name="xml">The XML string to deserialize.</param>
  /// <returns>The deserialized Numbering object, or null if deserialization fails.</returns>
  private Numbering? DeserializeFromXml(string xml)
  {
    var xmlSerializer = new XmlSerializer(typeof(Numbering));
    using (var stringReader = new StringReader(xml))
    {
      return (Numbering?)xmlSerializer.Deserialize(stringReader);
    }
  }

  /// <summary>
  /// Serializes a Numbering object to a JSON string.
  /// </summary>
  /// <param name="props">The Numbering object to serialize.</param>
  /// <returns>The serialized JSON string.</returns>
  private string SerializeToJson(Numbering props)
  {
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    return JsonSerializer.Serialize(props, jsonOptions);
  }

  /// <summary>
  /// Deserializes a Numbering object from a JSON string.
  /// </summary>
  /// <param name="json">The JSON string to deserialize.</param>
  /// <returns>The deserialized Numbering object, or null if deserialization fails.</returns>
  private Numbering? DeserializeFromJson(string json)
  {
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    return JsonSerializer.Deserialize<Numbering>(json, jsonOptions);
  }


  /// <summary>
  /// Gets the OpenXml representation of the model collection from the specified document.
  /// </summary>
  /// <param name="document">The document from which to retrieve the OpenXml representation.</param>
  /// <returns>The OpenXml representation of the model collection.</returns>
  protected override string GetOpenXmlFromDocument(Document document)
  {
    return document.WordprocessingDocument!.MainDocumentPart!.NumberingDefinitionsPart!.Numbering!.OuterXml;
  }
}