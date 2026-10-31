namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for DocumentModel.Numbering.
/// </summary>
public class AbstractNumberingsTest : _AbstractModelTestClass<Numbering>
{

  /// <summary>
  /// Runs all tests and reports the results.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    whichTests &= WhichTest.StoreInOpenXml | WhichTest.UpdateInOpenXml | WhichTest.ValidateInOpenXml;
    return base.Run(whichTests, verbose);
  }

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
    var initialCount = testData.AbstractNumberings.Count;
    using (var document = Document.Open(TestFileName, FileMode.CreateNew))
    {
      document.Numbering = testData;
      document.Numbering.AbstractNumberings.Add(new AbstractNumbering()
      {
        Name = "New numbering",
      });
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
      Console.WriteLine("✓ AbstractNumberings Test: Updated document abstract Numbering:\n" + xmlString);

    var storedCount = storedData.AbstractNumberings.Count;
    if (storedCount != initialCount + 1)
    {
      Console.WriteLine($"✗ {TestName} {GetInvokingMethodName()} test FAILED  - new property count is {storedCount}, expected {initialCount + 1}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {GetInvokingMethodName()} test passed\n");
    return true;
  }

  /// <summary>
  /// Tests validating the OpenXml generated from the document containing sample Numbering against the OpenXml schema.
  /// </summary>
  /// <remarks>This method is intended for use in test scenarios to verify that the OpenXml generated from the document
  /// containing sample Numbering adheres to the OpenXml schema. It writes status messages and the serialized properties to the console for
  /// inspection.</remarks>
  /// <returns>true if the OpenXml is valid according to the schema; otherwise, false.</returns>
  protected override bool TestValidateOpenXml(bool verbose)
  {
    Console.WriteLine($"--- {TestName} {GetInvokingMethodName()} ---");
    {
      Numbering testData = CreateSampleData();
      using (var document = Document.Open(TestFileName, FileMode.CreateNew))
      {
        document.Numbering = testData;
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
          Console.WriteLine($"✗ {TestName} {GetInvokingMethodName()} test FAILED - OpenXml schema validation issues found:");
          foreach (var message in validationResult.Messages)
          {
            Console.WriteLine($" {message}");
          }
          return false;
        }
      }

      Console.WriteLine($"✓ {TestName} {GetInvokingMethodName()} test passed\n");
      return true;
    }
  }

  /// <summary>
  /// Creates a sample Numbering object with various property types.
  /// </summary>
  /// <returns>A populated Numbering object.</returns>
  protected override Numbering CreateSampleData()
  {
    var Numbering = new Numbering
    {
      AbstractNumberings = CreateSampleAbstractNumberings(),
    };
    return Numbering;
  }

  /// <summary>
  /// Creates a collection of sample abstract numbering for use in document formatting.
  /// </summary>
  /// <remarks>This method initializes several abstract numbering with specific properties, such as primary
  /// status and UI priority, to facilitate consistent document styling.</remarks>
  /// <returns>A AbstractNumberings object containing predefined abstract numbering, including primary numbering and annotations.</returns>
  private AbstractNumberings CreateSampleAbstractNumberings()
  {
    var abstractNumberings = new AbstractNumberings();
    abstractNumberings.Add(new AbstractNumbering()
    {
      Name = "Normal",
      NsId = 1,
      AbstractNumId = 1,
      MultiLevelType = MultiLevel.SingleLevel,
      TemplateCode = 101,
      Levels = new NumberingLevels
      {
        new NumberingLevel
        {
          LevelIndex = 0,
          StartNumberingValue = 1,
          NumberingFormat = new NumberingFormat { Type = NumberFormat.Decimal },
          LevelText = new NumberingLevelText { Text = "%1." },
          LevelSuffix = LevelSuffix.Space,
          Justification = LevelJustification.Left,
        }
      },
    });

    abstractNumberings.Add(new AbstractNumbering()
    {
      Name = "Outline",
      NsId = 2,
      AbstractNumId = 2,
      MultiLevelType = MultiLevel.Multilevel,
      TemplateCode = 202,
      StyleLink = "Heading1",
      Levels = new NumberingLevels
      {
        new NumberingLevel
        {
          LevelIndex = 0,
          StartNumberingValue = 1,
          NumberingFormat = new NumberingFormat { Type = NumberFormat.UpperRoman },
          LevelText = new NumberingLevelText { Text = "%1." },
          LevelSuffix = LevelSuffix.Tab,
          Justification = LevelJustification.Left,
          IsLegalNumberingStyle = true,
        },
        new NumberingLevel
        {
          LevelIndex = NumLevel.Level2,
          StartNumberingValue = 1,
          NumberingFormat = new NumberingFormat { Type = NumberFormat.Decimal },
          LevelText = new NumberingLevelText { Text = "%1.%2." },
          LevelSuffix = LevelSuffix.Space,
          Justification = LevelJustification.Left,
        }
      },
    });

    abstractNumberings.Add(new AbstractNumbering()
    {
      Name = "Bullet",
      NsId = 3,
      AbstractNumId = 3,
      MultiLevelType = MultiLevel.HybridMultilevel,
      TemplateCode = 303,
      NumberingStyleLink = "ListBullet",
      Levels = new NumberingLevels
      {
        new NumberingLevel
        {
          LevelIndex = 0,
          NumberingFormat = new NumberingFormat { Type = NumberFormat.Bullet },
          LevelText = new NumberingLevelText { Text = "•" },
          LevelSuffix = LevelSuffix.Space,
          Justification = LevelJustification.Left,
          ParagraphProperties = new NumberingLevelParagraphProperties()
          {
            Justification = Justification.Both,
          }
        }
      },
    });

    return abstractNumberings;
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