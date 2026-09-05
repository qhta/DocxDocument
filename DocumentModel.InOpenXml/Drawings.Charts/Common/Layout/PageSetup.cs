namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Page Setup.
/// </summary>
[OpenXmlType(typeof(DXDC.PageSetup))]
[DataContract]
[XmlRoot("PageSetup", Namespace = "DocumentModel.Drawings.Charts")]
public partial class PageSetup: ModelElement<DXDC.PageSetup>
{
  /// <summary>
  ///   Page Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.PaperSize))]
  public UInt32? PaperSize
  {
    get => GetValueProperty<uint>(ref _PaperSize, GetBackstageElement()?.PaperSize);
    set => UpdateField(ref _PaperSize, value);
  }

  private UInt32? _PaperSize;

  /// <summary>
  ///   First Page Number
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.FirstPageNumber))]
  public Int32? FirstPageNumber
  {
    get => GetValueProperty<int>(ref _FirstPageNumber, GetBackstageElement()?.FirstPageNumber);
    set => UpdateField(ref _FirstPageNumber, value);
  }

  private Int32? _FirstPageNumber;

  /// <summary>
  ///   Orientation
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.Orientation))]
  public PageSetupOrientation? Orientation
  {
    get => GetValueProperty<PageSetupOrientation>(ref _Orientation, GetBackstageElement()?.Orientation);
    set => UpdateField(ref _Orientation, value);
  }

  private PageSetupOrientation? _Orientation;

  /// <summary>
  ///   Black and White
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.BlackAndWhite))]
  public bool? BlackAndWhite
  {
    get => GetValueProperty<bool>(ref _BlackAndWhite, GetBackstageElement()?.BlackAndWhite);
    set => UpdateField(ref _BlackAndWhite, value);
  }

  private bool? _BlackAndWhite;

  /// <summary>
  ///   Draft
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.Draft))]
  public bool? Draft
  {
    get => GetValueProperty<bool>(ref _Draft, GetBackstageElement()?.Draft);
    set => UpdateField(ref _Draft, value);
  }

  private bool? _Draft;

  /// <summary>
  ///   Use First Page Number
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.UseFirstPageNumber))]
  public bool? UseFirstPageNumber
  {
    get => GetValueProperty<bool>(ref _UseFirstPageNumber, GetBackstageElement()?.UseFirstPageNumber);
    set => UpdateField(ref _UseFirstPageNumber, value);
  }

  private bool? _UseFirstPageNumber;

  /// <summary>
  ///   Horizontal DPI
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.HorizontalDpi))]
  public Int32? HorizontalDpi
  {
    get => GetValueProperty<int>(ref _HorizontalDpi, GetBackstageElement()?.HorizontalDpi);
    set => UpdateField(ref _HorizontalDpi, value);
  }

  private Int32? _HorizontalDpi;

  /// <summary>
  ///   Vertical DPI
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.VerticalDpi))]
  public Int32? VerticalDpi
  {
    get => GetValueProperty<int>(ref _VerticalDpi, GetBackstageElement()?.VerticalDpi);
    set => UpdateField(ref _VerticalDpi, value);
  }

  private Int32? _VerticalDpi;

  /// <summary>
  ///   Copies
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageSetup.Copies))]
  public UInt32? Copies
  {
    get => GetValueProperty<uint>(ref _Copies, GetBackstageElement()?.Copies);
    set => UpdateField(ref _Copies, value);
  }

  private UInt32? _Copies;
}