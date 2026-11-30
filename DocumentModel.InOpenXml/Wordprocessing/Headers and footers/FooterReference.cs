namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a reference to a section footer in a WordprocessingML document.
/// This class extends <see cref = "HeaderFooterReferenceType"/> and is used to associate a section with a specific footer, enabling advanced management and referencing of footers for different sections and page types.
/// </summary>
[OpenXmlType(typeof(DXW.FooterReference))]
[DataContract]
[XmlRoot("FooterReference", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(SectionProperties))]
public partial class FooterReference : HeaderFooterReference
{
  /// <summary>
  /// Gets the specific OpenXml element type associated with this footer reference, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  public override Type BackstageObjectType => typeof(DXW.FooterReference);
}