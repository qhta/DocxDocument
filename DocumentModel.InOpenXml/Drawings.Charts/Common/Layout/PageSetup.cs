namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Page Setup.
/// </summary>
[OpenXmlType(typeof(DXDC.PageSetup))]
[DataContract]
[XmlRoot("PageSetup", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PrintSettings))]
public partial class PageSetup: ModelElement<DXDC.PageSetup>
{
  /// <summary>
  ///   Page Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.PaperSize))]
  public UInt32? PaperSize
  {
    get => GetProperty<uint>(ref _PaperSize, GetBackstageObject()?.PaperSize);
    set => SetProperty(ref _PaperSize, value);
  }
  private UInt32? _PaperSize;

  /// <summary>
  ///   First Page Number
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.FirstPageNumber))]
  public Int32? FirstPageNumber
  {
    get => GetProperty<int>(ref _FirstPageNumber, GetBackstageObject()?.FirstPageNumber);
    set => SetProperty(ref _FirstPageNumber, value);
  }
  private Int32? _FirstPageNumber;

  /// <summary>
  ///   Orientation
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.Orientation))]
  public PageSetupOrientation? Orientation
  {
    get => GetProperty<PageSetupOrientation>(ref _Orientation, GetBackstageObject()?.Orientation);
    set => SetProperty(ref _Orientation, value);
  }
  private PageSetupOrientation? _Orientation;

  /// <summary>
  ///   Black and White
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.BlackAndWhite))]
  public bool? BlackAndWhite
  {
    get => GetProperty<bool>(ref _BlackAndWhite, GetBackstageObject()?.BlackAndWhite);
    set => SetProperty(ref _BlackAndWhite, value);
  }
  private bool? _BlackAndWhite;

  /// <summary>
  ///   Draft
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.Draft))]
  public bool? Draft
  {
    get => GetProperty<bool>(ref _Draft, GetBackstageObject()?.Draft);
    set => SetProperty(ref _Draft, value);
  }
  private bool? _Draft;

  /// <summary>
  ///   Use First Page Number
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.UseFirstPageNumber))]
  public bool? UseFirstPageNumber
  {
    get => GetProperty<bool>(ref _UseFirstPageNumber, GetBackstageObject()?.UseFirstPageNumber);
    set => SetProperty(ref _UseFirstPageNumber, value);
  }
  private bool? _UseFirstPageNumber;

  /// <summary>
  ///   Horizontal DPI
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.HorizontalDpi))]
  public Int32? HorizontalDpi
  {
    get => GetProperty<int>(ref _HorizontalDpi, GetBackstageObject()?.HorizontalDpi);
    set => SetProperty(ref _HorizontalDpi, value);
  }
  private Int32? _HorizontalDpi;

  /// <summary>
  ///   Vertical DPI
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.VerticalDpi))]
  public Int32? VerticalDpi
  {
    get => GetProperty<int>(ref _VerticalDpi, GetBackstageObject()?.VerticalDpi);
    set => SetProperty(ref _VerticalDpi, value);
  }
  private Int32? _VerticalDpi;

  /// <summary>
  ///   Copies
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.Copies))]
  public UInt32? Copies
  {
    get => GetProperty<uint>(ref _Copies, GetBackstageObject()?.Copies);
    set => SetProperty(ref _Copies, value);
  }
  private UInt32? _Copies;
}