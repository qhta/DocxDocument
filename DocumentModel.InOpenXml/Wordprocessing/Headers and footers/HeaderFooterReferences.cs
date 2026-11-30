namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of header reference elements in a WordprocessingML document.
/// This class provides access to and management of <see cref = "HeaderReference"/> objects, enabling advanced organization and referencing of document headers for different sections and page types.
/// </summary>
[OpenXmlType(typeof(DXW.HeaderFooterReferenceType))]
[DataContract]
[XmlRoot("HeaderFooterReferences", Namespace = "DocumentModel.Wordprocessing")]
public partial class HeaderFooterReferences : ModelElementCollection<HeaderFooterReference, DXW.SectionProperties, DXW.HeaderFooterReferenceType>
{
  /// <summary>
  /// Initializes a new instance of the <see cref = "HeaderFooterReferences"/> class, representing a collection of header and footer reference elements in a WordprocessingML document.
  /// </summary>
  public HeaderFooterReferences(): base() { }
}