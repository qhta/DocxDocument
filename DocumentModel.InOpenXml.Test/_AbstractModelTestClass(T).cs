namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for DocumentModel.Numbering.
/// </summary>
public abstract class _AbstractModelTestClass<ModelDataType> : _AbstractTestClass
  where ModelDataType : DM.ModelElement, new()
{


  /// <summary>
  /// Test file name for storing the document during tests.
  /// </summary>
  protected string TestFileName => Path.Combine(TestFileDir, $"{TestName}Test.docx");

  /// <summary>
  /// Runs all tests.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  public override bool Run()
  {
    Console.WriteLine($"=== {TestName} test ===\n");
    var t0 = DateTime.Now;
    if (!TestJsonSerialization()) return false;
    var t1 = DateTime.Now;
    TotalJsonSerialization += (t1 - t0).TotalMilliseconds;
    if (!TestXmlSerialization()) return false;
    var t2 = DateTime.Now;
    TotalXmlSerialization += (t2 - t1).TotalMilliseconds;
    if (!TestEdgeCases()) return false;
    var t3 = DateTime.Now;
    TotalEdgeCases += (t3 - t2).TotalMilliseconds;
    if (!TestStoreDataInOpenXmlDocument()) return false;
    var t4 = DateTime.Now;
    TotalStoreInOpenXml += (t4 - t3).TotalMilliseconds;
    if (!TestUpdateDataInOpenXmlDocument()) return false;
    var t5 = DateTime.Now;
    TotalUpdateInOpenXml += (t5 - t4).TotalMilliseconds;
    //if (!TestStoreDataInXmlDocument()) return false;
    Console.WriteLine($"All {TestName} tests passed.\n");
    return true;
  }

  /// <summary>
  /// Tests XML serialization and deserialization of the model collection.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  protected virtual bool TestXmlSerialization()
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var testData = CreateSampleData();
    var xmlSerializer = XmlSerializationHelper.CreateXmlSerializer(testData);
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, testData, XmlSerializationHelper.Namespaces);
      xmlString = stringWriter.ToString();
    }
    Console.WriteLine($"{TestName} Serialized XML:\n" + xmlString);

    ModelDataType? deserialized;
    using (var stringReader = new StringReader(xmlString))
    {
      deserialized = (ModelDataType?)xmlSerializer.Deserialize(stringReader);
    }
    if (deserialized == null)
    {
      Console.WriteLine($"✗ {TestName} XML Deserialization returned null");
      return false;
    }
    if (!CompareTestData(typeof(ModelDataType), testData, deserialized, "testData", "deserialized", out var message))
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} FAILED: {message}");
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;
  }

  /// <summary>
  /// Tests JSON serialization and deserialization of the model collection.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  protected virtual bool TestJsonSerialization()
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var testData = CreateSampleData();
    string jsonString = SerializeToJson(testData);
    Console.WriteLine($"{TestName} Serialized JSON:\n" + jsonString);
    var deserialized = DeserializeFromJson<ModelDataType>(jsonString);
    if (deserialized == null)
    {
      Console.WriteLine($"✗ {TestName} JSON Deserialization returned null");
      return false;
    }
    if (!CompareTestData(typeof(ModelDataType), testData, deserialized, "testData", "deserialized", out var message))
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} FAILED: {message}");
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;
  }

  /// <summary>
  /// Tests edge cases like empty model collection.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  protected virtual bool TestEdgeCases()
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var empty = new ModelDataType();
    string xml = SerializeToXml(empty);
    var xmlDeserialized = DeserializeFromXml<ModelDataType>(xml);
    if (xmlDeserialized == null)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName}: XML deserialization of empty object failed");
      return false;
    }
    string json = SerializeToJson(empty);
    var jsonDeserialized = DeserializeFromJson<ModelDataType>(json);
    if (jsonDeserialized == null)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName}: JSON deserialization of empty object failed");
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;
  }


  /// <summary>
  /// Tests setting sample model collection to a new OpenXml document and outputs the result to the console.
  /// </summary>
  /// <remarks>This method is intended for use in test scenarios to verify that OpenXml document model collection can
  /// be set and serialized correctly. It writes status messages and the serialized properties to the console for
  /// inspection.</remarks>
  /// <returns>true if the OpenXml document model collection is successfully stored and verified; otherwise, false.</returns>
  protected virtual bool TestStoreDataInXmlDocument()
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    ModelDataType testData = CreateSampleData();
    string xmlString;
    using (var document = Document.Open(TestFileName, FileMode.CreateNew))
    {
      SetDataToDocument(document, testData);
      xmlString = document.GetModelXml();
    }


    Console.WriteLine($"{TestName} {testMethodName} Xml data is:\n" + xmlString);
    //    Debug.WriteLine($"XmlLength: {xmlString.Length}");
    if (xmlString.Length < 500)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} failed: XML data is too short\n");
      return false;
    }
    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;
  }

  /// <summary>
  /// Tests setting sample model collection to a new OpenXml document and outputs the result to the console.
  /// </summary>
  /// <remarks>This method is intended for use in test scenarios to verify that OpenXml document model collection can
  /// be set and serialized correctly. It writes status messages and the serialized properties to the console for
  /// inspection.</remarks>
  /// <returns>true if the OpenXml document model collection is successfully stored and verified; otherwise, false.</returns>
  protected virtual bool TestStoreDataInOpenXmlDocument()
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    ModelDataType testData = CreateSampleData();
    using (var document = Document.Open(TestFileName, FileMode.CreateNew))
    {
      SetDataToDocument(document, testData);
    }

    using (var document = Document.Open(TestFileName))
    {
      var openXml = GetOpenXmlFromDocument(document);
      if (openXml != null)
      {
        var formattedOpenXml = openXml.FormatXmlWithLineNumbers();
        Console.WriteLine(formattedOpenXml);
        var validationResult = OpenXmlSchemaValidator.ValidateXml(formattedOpenXml);
        if (!validationResult.IsValid)
        {
          Console.WriteLine($"✗ {TestName} {testMethodName} OpenXml schema validation FAILED - issues found:");
          foreach (var msg in validationResult.Messages) Console.WriteLine($" {msg}");
          return false;
        }
      }
    }

    ModelDataType storedData;
    using (var document = Document.Open(TestFileName))
    {
      storedData = GetDataFromDocument(document) ?? throw new InvalidOperationException($"{typeof(ModelDataType).Name} not found.");
    }

    var xmlSerializer = XmlSerializationHelper.CreateXmlSerializer(typeof(ModelDataType));
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, storedData, XmlSerializationHelper.Namespaces);
      xmlString = stringWriter.ToString();
    }
    Console.WriteLine($"{TestName} {testMethodName} reloaded data is:\n" + xmlString);

    if (!CompareTestData(testData, storedData, "testData", "storedData", out var message))
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} FAILED: {message}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;
  }

  /// <summary>
  /// Tests updating the sample collection in a document and outputs the result to the console.
  /// </summary>
  /// <remarks>This method is intended for use in test scenarios to verify that document Numbering can
  /// be set and serialized correctly. It writes status messages and the serialized properties to the console for
  /// inspection.</remarks>
  /// <returns>true if the document Numbering are successfully updated and verified; otherwise, false.</returns>
  protected virtual bool TestUpdateDataInOpenXmlDocument()
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    ModelDataType testData = CreateSampleData();
    ModelDataType updatedData;
    using (var document = Document.Open(TestFileName, FileMode.CreateNew))
    {
      var storedData = SetDataToDocument(document, testData);
      updatedData = UpdateDataInDocument(document, storedData);
      //if (CompareTestData(testData, updatedData, "storedData", "updatedData", out _))
      //{
      //  Console.WriteLine($"✗ {TestName} {testMethodName} failed: updated data was not changed.");
      //  return false;
      //}
    }
    using (var document = Document.Open(TestFileName))
    {
      var openXml = GetOpenXmlFromDocument(document);
      if (openXml != null)
      {
        var formattedOpenXml = openXml.FormatXmlWithLineNumbers();
        Console.WriteLine(formattedOpenXml);
        var validationResult = OpenXmlSchemaValidator.ValidateXml(formattedOpenXml);
        if (!validationResult.IsValid)
        {
          Console.WriteLine($"✗ {TestName} {testMethodName} OpenXml schema validation FAILED - issues found:");
          foreach (var msg in validationResult.Messages) Console.WriteLine($" {msg}");
          return false;
        }
      }
    }

    ModelDataType restoredData;
    using (var document = Document.Open(TestFileName))
    {
      restoredData = GetDataFromDocument(document) ?? throw new InvalidOperationException($"{typeof(ModelDataType).Name} not found."); ;
    }

    var xmlSerializer = XmlSerializationHelper.CreateXmlSerializer(typeof(ModelDataType));
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, restoredData, XmlSerializationHelper.Namespaces);
      xmlString = stringWriter.ToString();
    }
    Console.WriteLine($"{TestName} {testMethodName} updated data is:\n" + xmlString);

    if (!CompareTestData(updatedData, restoredData, "storedData", "updatedData", out var message))
    {
      Console.WriteLine($"✗ {TestName} {testMethodName} FAILED: {message}");
      return false;
    }

    Console.WriteLine($"✓ {TestName} {testMethodName} passed\n");
    return true;
  }

  /// <summary>
  /// Creates a sample model collection object with various items.
  /// </summary>
  /// <returns>A populated sample model collection object.</returns>
  protected virtual ModelDataType CreateSampleData()
  {
    var result = new ModelDataType();
    TestHelper.PopulateTestData(result);
    return result;
  }

  /// <summary>
  /// Gets the model collection data from the specified document.
  /// </summary>
  /// <param name="document">The document from which the data is to be retrieved.</param>
  /// <returns>The model data from the document.</returns>
  protected virtual ModelDataType GetDataFromDocument(Document document)
  {
    var property = typeof(Document).GetProperties().FirstOrDefault(p => p.PropertyType == typeof(ModelDataType));
    if (property == null) throw new InvalidOperationException($"Type {typeof(ModelDataType).Name} not found.");
    var result = (ModelDataType)property.GetValue(document)!;
    (result as ILoadable)?.LoadBackstageData("GetDataFromDocument");
    return result;
  }

  /// <summary>
  /// Sets the specified document property for the given model collection element.
  /// </summary>
  /// <param name="document">The document in which the data is to be set.</param>
  /// <param name="data">The model data for which the document property is to be set.</param>
  protected virtual ModelDataType SetDataToDocument(Document document, ModelDataType data)
  {
    var property = typeof(Document).GetProperties().FirstOrDefault(p => p.PropertyType == typeof(ModelDataType));
    if (property == null) throw new InvalidOperationException($"Type {typeof(ModelDataType).Name} not found.");
    property.SetValue(document, data);
    return (ModelDataType)property.GetValue(document)!;
  }

  /// <summary>
  /// Updates the specified document for the given model data.
  /// </summary>
  /// <param name="document">The document in which the data is to be set.</param>
  /// <param name="data">The model data for which the document property is to be set.</param>
  protected abstract ModelDataType UpdateDataInDocument(Document document, ModelDataType data);

  /// <summary>
  /// Gets the OpenXml representation of the model collection from the specified document.
  /// </summary>
  /// <param name="document">The document from which to retrieve the OpenXml representation.</param>
  /// <returns>The OpenXml representation of the model collection.</returns>
  protected abstract string? GetOpenXmlFromDocument(Document document);

  /// <summary>
  /// Compares two objects of type T and returns a boolean indicating whether they are equal, along with an optional message describing the comparison result.
  /// </summary>
  /// <typeparam name="T">The type of the objects to compare.</typeparam>
  /// <param name="obj1">The first object to compare.</param>
  /// <param name="obj2">The second object to compare.</param>
  /// <param name="firstName">The name of the first object.</param>
  /// <param name="secondName">The name of the second object.</param>
  /// <param name="message">An optional message describing the comparison result.</param>
  /// <returns>A boolean indicating whether the objects are equal.</returns>
  protected virtual bool CompareTestData<T>(T obj1, T obj2, string firstName, string secondName, out string? message)
  {
    return TestHelper.CompareTestData(obj1, obj2, firstName, secondName, out message);
  }

  /// <summary>
  /// Compares two objects of type T and returns a boolean indicating whether they are equal, along with an optional message describing the comparison result.
  /// </summary>
  /// <typeparam name="T">The type of the objects to compare.</typeparam>
  /// <param name="comparedType">The type to use for comparison.</param>
  /// <param name="obj1">The first object to compare.</param>
  /// <param name="obj2">The second object to compare.</param>
  /// <param name="firstName">The name of the first object.</param>
  /// <param name="secondName">The name of the second object.</param>
  /// <param name="message">An optional message describing the comparison result.</param>
  /// <returns>A boolean indicating whether the objects are equal.</returns>
  protected virtual bool CompareTestData<T>
    (Type comparedType, T obj1, T obj2, string firstName, string secondName, out string? message)
  {
    return TestHelper.CompareTestData(comparedType, obj1, obj2, firstName, secondName, out message);
  }
}