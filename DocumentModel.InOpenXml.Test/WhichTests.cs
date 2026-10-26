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
  /// Test for validating the model collection data in an OpenXml document.
  /// </summary>
  LoadFromInOpenXml = 1 << 3,
  /// <summary>
  /// Test for storing the model collection data in an OpenXml document and verifying its correctness.
  /// </summary>
  StoreInOpenXml = 1 << 4,
  /// <summary>
  /// Test for updating the model collection data in an OpenXml document and verifying its correctness.
  /// </summary>
  UpdateInOpenXml = 1 << 5,
  /// <summary>
  /// Test for validating the model collection data in an OpenXml document.
  /// </summary>
  ValidateInOpenXml = 1 << 6,
  /// <summary>
  /// Other tests.
  /// </summary>
  OtherTests = 1 << 7,

  /// <summary>
  /// Test for all aspects of the model collection, including serialization, edge cases, and OpenXml document interactions.
  /// </summary>
  All = 0xFF,
}