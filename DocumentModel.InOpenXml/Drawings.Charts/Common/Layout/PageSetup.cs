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
    get => _PaperSize ??= GetValueProperty<uint>(GetBackstageElement()?.PaperSize);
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
    get => _FirstPageNumber ??= GetValueProperty<int>(GetBackstageElement()?.FirstPageNumber);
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
    get => _Orientation ??= GetValueProperty<PageSetupOrientation>(GetBackstageElement()?.Orientation);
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
    get => _BlackAndWhite ??= GetValueProperty<bool>(GetBackstageElement()?.BlackAndWhite);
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
    get => _Draft ??= GetValueProperty<bool>(GetBackstageElement()?.Draft);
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
    get => _UseFirstPageNumber ??= GetValueProperty<bool>(GetBackstageElement()?.UseFirstPageNumber);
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
    get => _HorizontalDpi ??= GetValueProperty<int>(GetBackstageElement()?.HorizontalDpi);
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
    get => _VerticalDpi ??= GetValueProperty<int>(GetBackstageElement()?.VerticalDpi);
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
    get => _Copies ??= GetValueProperty<uint>(GetBackstageElement()?.Copies);
    set => UpdateField(ref _Copies, value);
  }

  private UInt32? _Copies;
}