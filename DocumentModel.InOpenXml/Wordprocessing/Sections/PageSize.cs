namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the page size settings for a section in a Wordprocessing document.
/// This class provides properties for page width, height, orientation, printer paper code, and paper size, enabling advanced configuration of page layout and printing options.
/// </summary>
[OpenXmlType(typeof(DXW.PageSize))]
[DataContract]
[XmlRoot("PageSize", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(PreviousSectionProperties))]
[ChildOf(typeof(SectionProperties))]
public partial class PageSize: ModelElement<DXW.PageSize>, ISectionPropertiesContent
{
  /// <summary>
  /// Page width, specified in twips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageSize.Width))]
  public Twips? Width
  {
    get => GetProperty(ref _Width, GetBackstageObject()?.Width);
    set => SetProperty(ref _Width, value);
  }
  private Twips? _Width;

  /// <summary>
  /// Page height, specified in twips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageSize.Height))]
  public Twips? Height
  {
    get => GetProperty(ref _Height, GetBackstageObject()?.Height);
    set => SetProperty(ref _Height, value);
  }
  private Twips? _Height;

  /// <summary>
  /// Page orientation, such as portrait or landscape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageSize.Orient))]
  public PageOrientation? Orient
  {
    get => GetProperty(ref _Orient, GetBackstageObject()?.Orient);
    set => SetProperty(ref _Orient, value);
  }
  private PageOrientation? _Orient;

  /// <summary>
  /// Printer paper size, mapped from the printer paper code.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageSize.Code))]
  public PaperSize? PaperSize
  {
    get => GetProperty<PaperSize>(ref _PaperSize, GetBackstageObject()?.Code);
    set => SetProperty(ref _PaperSize, value);
  }
  private PaperSize? _PaperSize;
}