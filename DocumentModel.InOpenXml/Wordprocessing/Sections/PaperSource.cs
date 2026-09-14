namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the paper source settings for a section in a Wordprocessing document.
/// This class provides properties for specifying printer tray codes for the first page and non-first pages, enabling advanced configuration of paper source selection during printing.
/// </summary>
[OpenXmlType(typeof(DXW.PaperSource))]
[DataContract]
[XmlRoot("PaperSource", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(PreviousSectionProperties))]
[ChildOf(typeof(SectionProperties))]
public partial class PaperSource: ModelElement<DXW.PaperSource>, ISectionPropertiesContent
{
  /// <summary>
  /// Printer tray code for the first page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PaperSource.First))]
  public UInt16? First
  {
    get => GetProperty<UInt16>(ref _First, GetBackstageObject()?.First);
    set => SetProperty(ref _First, value);
  }
  private UInt16? _First;

  /// <summary>
  /// Printer tray code for non-first pages.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PaperSource.Other))]
  public UInt16? Other
  {
    get => GetProperty<UInt16>(ref _Other, GetBackstageObject()?.Other);
    set => SetProperty(ref _Other, value);
  }
  private UInt16? _Other;
}