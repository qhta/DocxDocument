using DocumentModel.DocumentProperties;

namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Provides comprehensive serialization tests for <see cref="ContentProperties"/>.
/// </summary>
public class ContentPropertiesTest : _AbstractModelTestClass<ContentProperties>
{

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