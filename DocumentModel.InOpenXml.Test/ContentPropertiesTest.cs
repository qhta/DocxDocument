using DocumentModel.DocumentProperties;

namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Provides comprehensive serialization tests for <see cref="ContentProperties"/>.
/// </summary>
public class ContentPropertiesTest : _AbstractModelTestClass<ContentProperties>
{

  /// <summary>
  /// Runs all tests and reports the results. verbose parameter is currently unused but may be used in future implementations to control output formatting or verbosity.
  /// </summary>
  /// <param name="verbose">A boolean flag indicating whether to run the tests in verbose mode. Currently unused.</param>
  /// <returns>true if all tests pass; otherwise, false.</returns>
  public override bool Run(bool verbose) => Run(WhichTest.All, verbose);



  /// <summary>
  /// Retrieves the XML markup representing the extended file properties from the specified Wordprocessing document.
  /// </summary>
  /// <param name="document">The document from which to extract the extended file properties as XML. Must not be null and must contain a valid
  /// WordprocessingDocument with an ExtendedFilePropertiesPart.</param>
  /// <returns>A string containing the XML markup of the extended file properties for the specified document.</returns>
  protected override string? GetOpenXmlFromDocument(Document document)
  {
    return document.WordprocessingDocument?.ExtendedFilePropertiesPart?.Properties?.OuterXml;
  }
}