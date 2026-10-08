namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents revision information for section properties in a Wordprocessing document.
/// This class provides properties for author, date, annotation identifier, and previous section properties, enabling tracking and management of section property revisions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.PreviousSectionProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.SectionPropertiesChange))]
[DataContract]
[XmlRoot("SectionPropertiesChange", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(SectionProperties))]
public partial class SectionPropertiesChange : IdentifiedChange<DXW.SectionPropertiesChange>
{
  /// <summary>
  /// Previous section properties before the change, enabling comparison and tracking of revisions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PreviousSectionProperties), Order = 0)]
  public PreviousSectionProperties? PreviousSectionProperties {[DebuggerStepThrough]
    get; [DebuggerStepThrough]
    set; }
}