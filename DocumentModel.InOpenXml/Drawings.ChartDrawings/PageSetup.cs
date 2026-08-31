using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the PageSetup Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.PageSetup))]
[DataContract]
[XmlRoot("PageSetup", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class PageSetup: ModelElement<DXO16DCD.PageSetup>
{
  /// <summary>
  /// Specifies the paper size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.PaperSize))]
  public UInt32? PaperSize
  {
    get => _PaperSize ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.PaperSize);
    set => UpdateField(ref _PaperSize, value, nameof(PaperSize));
  }

  private UInt32? _PaperSize;

  /// <summary>
  /// Specifies the first page number.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.FirstPageNumber))]
  public UInt32? FirstPageNumber
  {
    get => _FirstPageNumber ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.FirstPageNumber);
    set => UpdateField(ref _FirstPageNumber, value, nameof(FirstPageNumber));
  }

  private UInt32? _FirstPageNumber;

  /// <summary>
  /// Specifies the orientation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.Orientation))]
  public PageOrientation? Orientation
  {
    get => _Orientation ??= (PageOrientation?)GetProperty<PageOrientation?>(GetBackstageElement()?.Orientation);
    set => UpdateField(ref _Orientation, value, nameof(Orientation));
  }

  private PageOrientation? _Orientation;

  /// <summary>
  /// Specifies the black and white.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.BlackAndWhite))]
  public bool? BlackAndWhite
  {
    get => _BlackAndWhite ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.BlackAndWhite);
    set => UpdateField(ref _BlackAndWhite, value, nameof(BlackAndWhite));
  }

  private bool? _BlackAndWhite;

  /// <summary>
  /// Specifies the draft.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.Draft))]
  public bool? Draft
  {
    get => _Draft ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Draft);
    set => UpdateField(ref _Draft, value, nameof(Draft));
  }

  private bool? _Draft;

  /// <summary>
  /// Specifies the use first page number.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.UseFirstPageNumber))]
  public bool? UseFirstPageNumber
  {
    get => _UseFirstPageNumber ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.UseFirstPageNumber);
    set => UpdateField(ref _UseFirstPageNumber, value, nameof(UseFirstPageNumber));
  }

  private bool? _UseFirstPageNumber;

  /// <summary>
  /// Specifies the horizontal dpi.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.HorizontalDpi))]
  public Int32? HorizontalDpi
  {
    get => _HorizontalDpi ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.HorizontalDpi);
    set => UpdateField(ref _HorizontalDpi, value, nameof(HorizontalDpi));
  }

  private Int32? _HorizontalDpi;

  /// <summary>
  /// Specifies the vertical dpi.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.VerticalDpi))]
  public Int32? VerticalDpi
  {
    get => _VerticalDpi ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.VerticalDpi);
    set => UpdateField(ref _VerticalDpi, value, nameof(VerticalDpi));
  }

  private Int32? _VerticalDpi;

  /// <summary>
  /// Specifies the copies.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.Copies))]
  public UInt32? Copies
  {
    get => _Copies ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Copies);
    set => UpdateField(ref _Copies, value, nameof(Copies));
  }

  private UInt32? _Copies;
}