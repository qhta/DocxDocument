namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for DocumentModel.CoreProperties.
/// </summary>
public class CorePropertiesTest : _AbstractModelTestClass<DMDPR.CoreProperties>
{

  /// <summary>
  /// Retrieves the XML markup of the core file properties part from the specified WordprocessingML document.
  /// </summary>
  /// <remarks>The returned XML represents the metadata properties of the WordprocessingML document, such as
  /// title, author, and subject. This method assumes that the document contains a CoreFilePropertiesPart; otherwise, a
  /// NullReferenceException may occur.</remarks>
  /// <param name="document">The document from which to extract the core file properties XML. Must not be null and must contain a valid
  /// WordprocessingDocument with a CoreFilePropertiesPart.</param>
  /// <returns>A string containing the outer XML of the core file properties part of the document.</returns>
  protected override string? GetOpenXmlFromDocument(Document document)
  {
    var corePart = document.WordprocessingDocument!.CoreFilePropertiesPart;
    if (corePart == null)
      return null;
    using (var stream = corePart.GetStream())
    using (var reader = new StreamReader(stream))
      return reader.ReadToEnd();
  }
}