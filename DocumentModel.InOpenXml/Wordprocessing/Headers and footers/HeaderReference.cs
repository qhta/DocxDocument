namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a reference to a section header in a WordprocessingML document.
/// This class extends <see cref = "HeaderFooterReferenceType"/> and is used to associate a section with a specific header, enabling advanced management and referencing of headers for different sections and page types.
/// </summary>
[OpenXmlType(typeof(DXW.HeaderReference))]
[DataContract]
[XmlRoot("HeaderReference", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(SectionProperties))]
public partial class HeaderReference : HeaderFooterReference
{
  /// <summary>
  /// Gets the specific OpenXml element type associated with this header reference, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public override Type BackstageObjectType => typeof(DXW.HeaderReference);
}