namespace DocumentModel.Wordprocessing;

/// <summary>
///   Represents a repeated section structured document tag in a Wordprocessing document.
///   This class provides properties for the section title and options to restrict insertion or deletion of sections, enabling advanced configuration and management of repeated sections in structured document tags.
/// </summary>
[OpenXmlType(typeof(DXO13W.SdtRepeatedSection))]
[DataContract]
[XmlRoot("SdtRepeatedSection", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(SdtProperties))]
public partial class SdtRepeatedSection: ModelElement<DXO13W.SdtRepeatedSection>
{
  /// <summary>
  ///   Title of the repeated section, used for identification and display purposes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.SdtRepeatedSection.SectionTitle))]
  public string? SectionTitle
  {
    get => GetProperty(ref _SectionTitle, GetBackstageObject()?.SectionTitle);
    set => SetProperty(ref _SectionTitle, value);
  }
  private string? _SectionTitle;

  /// <summary>
  ///   Indicates whether insertion or deletion of sections is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.SdtRepeatedSection.DoNotAllowInsertDeleteSection))]
  public bool? DoNotAllowInsertDeleteSection
  {
    get => GetProperty<bool>(ref _DoNotAllowInsertDeleteSection, GetBackstageObject()?.DoNotAllowInsertDeleteSection);
    set => SetProperty(ref _DoNotAllowInsertDeleteSection, value);
  }
  private bool? _DoNotAllowInsertDeleteSection;
}