namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Specifies the types of tests that can be run in the test suite. Each flag represents a specific test category, allowing for flexible test execution by combining multiple flags as needed.
/// </summary>
[Flags]
public enum WhichTest
{
  /// <summary>
  /// Test for JSON serialization and deserialization of the model collection.
  /// </summary>
  JsonSerialization = 1 << 0,
  /// <summary>
  /// Test for XML serialization and deserialization of the model collection.
  /// </summary>
  XmlSerialization = 1 << 1,
  /// <summary>
  /// Test for edge cases, such as empty model collections or other special scenarios that may arise during testing.
  /// </summary>
  EdgeCases = 1 << 2,
  /// <summary>
  /// Test for storing the model collection data in an OpenXml document and verifying its correctness.
  /// </summary>
  StoreInOpenXml = 1 << 3,
  /// <summary>
  /// Test for updating the model collection data in an OpenXml document and verifying its correctness.
  /// </summary>
  UpdateInOpenXml = 1 << 4,
  /// <summary>
  /// Test for validating the model collection data in an OpenXml document.
  /// </summary>
  ValidateInOpenXml = 1 << 5,
  /// <summary>
  /// Test for all aspects of the model collection, including serialization, edge cases, and OpenXml document interactions.
  /// </summary>
  All = 0xFF,
}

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
  /// Runs all tests and reports the results. verbose parameter is currently unused but may be used in future implementations to control output formatting or verbosity.
  /// </summary>
  /// <param name="verbose">A boolean flag indicating whether to run the tests in verbose mode. Currently unused.</param>
  /// <returns>true if all tests pass; otherwise, false.</returns>
  public override bool Run(bool verbose) => Run(WhichTest.All, verbose);

  /// <summary>
  /// Runs the specified tests and reports the results. verbose parameter is currently unused but may be used in future implementations to control output formatting or verbosity.
  /// </summary>
  /// <param name="whichTests">A bitwise combination of WhichTest values indicating which tests to run.</param>
  /// <param name="verbose">A boolean flag indicating whether to run the tests in verbose mode. Currently unused.</param>
  /// <returns>true if all specified tests pass; otherwise, false.</returns>
  public virtual bool Run(WhichTest whichTests, bool verbose)
  {
    if (whichTests.HasFlag(WhichTest.JsonSerialization))
      if (!TestJsonSerialization(verbose)) return false;
    if (whichTests.HasFlag(WhichTest.XmlSerialization))
      if (!TestXmlSerialization(verbose)) return false;
    if (whichTests.HasFlag(WhichTest.EdgeCases))
      if (!TestEdgeCases(verbose)) return false;
    if (whichTests.HasFlag(WhichTest.StoreInOpenXml))
      if (!TestStoreDataInOpenXmlDocument(verbose)) return false;
    if (whichTests.HasFlag(WhichTest.UpdateInOpenXml))
      if (!TestUpdateDataInOpenXmlDocument(verbose)) return false;
    if (whichTests.HasFlag(WhichTest.ValidateInOpenXml))
      if (!TestValidateOpenXml(verbose)) return false;
    return true;
  }

  /// <summary>
  /// Tests XML serialization and deserialization of the model collection.
  /// </summary>
  /// <returns>True if the test passes; otherwise, false.</returns>
  protected virtual bool TestXmlSerialization(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var testData = CreateSampleData();
    var t0 = DateTime.Now;
    var xmlSerializer = XmlSerializationHelper.CreateXmlSerializer(testData);
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, testData, XmlSerializationHelper.Namespaces);
      xmlString = stringWriter.ToString();
    }
    TotalXmlSerialization += (DateTime.Now - t0).TotalMilliseconds;
    if (verbose)
      Console.WriteLine($"{TestName} Serialized XML:\n" + xmlString);
    var t1 = DateTime.Now;
    ModelDataType? deserialized;
    using (var stringReader = new StringReader(xmlString))
    {
      deserialized = (ModelDataType?)xmlSerializer.Deserialize(stringReader);
    }
    TotalXmlDeserialization += (DateTime.Now - t1).TotalMilliseconds;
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
  protected virtual bool TestJsonSerialization(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var testData = CreateSampleData();
    var t0 = DateTime.Now;
    string jsonString = SerializeToJson(testData);
    TotalJsonSerialization += (DateTime.Now - t0).TotalMilliseconds;
    if (verbose)
      Console.WriteLine($"{TestName} Serialized JSON:\n" + jsonString);
    var t1 = DateTime.Now;
    var deserialized = DeserializeFromJson<ModelDataType>(jsonString);
    TotalJsonDeserialization += (DateTime.Now - t1).TotalMilliseconds;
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
  protected virtual bool TestEdgeCases(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    var empty = new ModelDataType();
    var t0 = DateTime.Now;
    string xml = SerializeToXml(empty);
    TotalXmlSerialization += (DateTime.Now - t0).TotalMilliseconds;
    if (verbose)
      Console.WriteLine($"{TestName} Serialized XML of empty object:\n" + xml);
    var t1 = DateTime.Now;
    var xmlDeserialized = DeserializeFromXml<ModelDataType>(xml);
    TotalXmlDeserialization += (DateTime.Now - t1).TotalMilliseconds;
    if (xmlDeserialized == null)
    {
      Console.WriteLine($"✗ {TestName} {testMethodName}: XML deserialization of empty object failed");
      return false;
    }
    var t2 = DateTime.Now;
    string json = SerializeToJson(empty);
    TotalJsonSerialization += (DateTime.Now - t2).TotalMilliseconds;
    if (verbose)
      Console.WriteLine($"{TestName} Serialized JSON of empty object:\n" + json);
    var t3 = DateTime.Now;
    var jsonDeserialized = DeserializeFromJson<ModelDataType>(json);
    TotalJsonDeserialization += (DateTime.Now - t3).TotalMilliseconds;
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
  protected virtual bool TestStoreDataInOpenXmlDocument(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    ModelDataType testData = CreateSampleData();
    var t0 = DateTime.Now;
    using (var document = Document.Open(TestFileName, FileMode.CreateNew))
    {
      SetDataToDocument(document, testData);
    }
    TotalStoreInOpenXml += (DateTime.Now - t0).TotalMilliseconds;
    testData.Detach();

    using (var document = Document.Open(TestFileName))
    {
      var t1 = DateTime.Now;
      var openXml = GetOpenXmlFromDocument(document);
      TotalLoadFromOpenXml += (DateTime.Now - t1).TotalMilliseconds;
      if (openXml != null)
      {
        var formattedOpenXml = openXml.FormatXml(true);
        if (verbose)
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

    var t2 = DateTime.Now;
    var xmlSerializer = XmlSerializationHelper.CreateXmlSerializer(typeof(ModelDataType));
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, storedData, XmlSerializationHelper.Namespaces);
      xmlString = stringWriter.ToString();
    }
    TotalXmlSerialization += (DateTime.Now - t2).TotalMilliseconds;
    if (verbose)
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
  protected virtual bool TestUpdateDataInOpenXmlDocument(bool verbose)
  {
    var testMethodName = GetInvokingMethodName();
    Console.WriteLine($"--- {TestName} {testMethodName} ---");
    ModelDataType testData = CreateSampleData();
    ModelDataType updatedData;
    using (var document = Document.Open(TestFileName, FileMode.CreateNew))
    {
      var t0 = DateTime.Now;
      var storedData = SetDataToDocument(document, testData);
      TotalStoreInOpenXml += (DateTime.Now - t0).TotalMilliseconds;
      var t1 = DateTime.Now;
      updatedData = UpdateDataInDocument(document, storedData);
      TotalUpdateInOpenXml += (DateTime.Now - t1).TotalMilliseconds;
    }
    using (var document = Document.Open(TestFileName))
    {
      var t2 = DateTime.Now;
      var openXml = GetOpenXmlFromDocument(document);
      TotalLoadFromOpenXml += (DateTime.Now - t2).TotalMilliseconds;
      if (openXml != null)
      {
        var formattedOpenXml = openXml.FormatXml(true);
        if (verbose)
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
      var t2 = DateTime.Now;
      restoredData = GetDataFromDocument(document) ?? throw new InvalidOperationException($"{typeof(ModelDataType).Name} not found."); 
      TotalLoadFromOpenXml += (DateTime.Now - t2).TotalMilliseconds;
    }

    var t3 = DateTime.Now;

    var xmlSerializer = XmlSerializationHelper.CreateXmlSerializer(typeof(ModelDataType));
    string xmlString;
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, restoredData, XmlSerializationHelper.Namespaces);
      xmlString = stringWriter.ToString();
    }
    TotalXmlSerialization += (DateTime.Now - t3).TotalMilliseconds;

    if (verbose)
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
  /// Tests validating the OpenXml representation of the model collection in the document.
  /// Not implemented in the base class; derived classes can override this method to provide specific validation logic.
  /// </summary>
  /// <returns></returns>
  protected virtual bool TestValidateOpenXml(bool verbose)
  {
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
  protected virtual ModelDataType UpdateDataInDocument(Document document, ModelDataType data)
  {
    TestHelper.UpdateTestData(data);
    return data;
  }

  /// <summary>
  /// Gets the OpenXml representation of the model collection from the specified document.
  /// </summary>
  /// <param name="document">The document from which to retrieve the OpenXml representation.</param>
  /// <returns>The OpenXml representation of the model collection.</returns>
  protected virtual string? GetOpenXmlFromDocument(Document document) => null;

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