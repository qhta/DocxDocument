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
    get => GetValueProperty<uint>(ref _PaperSize, GetBackstageElement()?.PaperSize);
    set => UpdateField(ref _PaperSize, value);
  }

  private UInt32? _PaperSize;

  /// <summary>
  /// Specifies the first page number.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.FirstPageNumber))]
  public UInt32? FirstPageNumber
  {
    get => GetValueProperty<uint>(ref _FirstPageNumber, GetBackstageElement()?.FirstPageNumber);
    set => UpdateField(ref _FirstPageNumber, value);
  }

  private UInt32? _FirstPageNumber;

  /// <summary>
  /// Specifies the orientation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.Orientation))]
  public PageOrientation? Orientation
  {
    get => GetValueProperty<PageOrientation>(ref _Orientation, GetBackstageElement()?.Orientation);
    set => UpdateField(ref _Orientation, value);
  }

  private PageOrientation? _Orientation;

  /// <summary>
  /// Specifies the black and white.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.BlackAndWhite))]
  public bool? BlackAndWhite
  {
    get => GetValueProperty<bool>(ref _BlackAndWhite, GetBackstageElement()?.BlackAndWhite);
    set => UpdateField(ref _BlackAndWhite, value);
  }

  private bool? _BlackAndWhite;

  /// <summary>
  /// Specifies the draft.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.Draft))]
  public bool? Draft
  {
    get => GetValueProperty<bool>(ref _Draft, GetBackstageElement()?.Draft);
    set => UpdateField(ref _Draft, value);
  }

  private bool? _Draft;

  /// <summary>
  /// Specifies the use first page number.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.UseFirstPageNumber))]
  public bool? UseFirstPageNumber
  {
    get => GetValueProperty<bool>(ref _UseFirstPageNumber, GetBackstageElement()?.UseFirstPageNumber);
    set => UpdateField(ref _UseFirstPageNumber, value);
  }

  private bool? _UseFirstPageNumber;

  /// <summary>
  /// Specifies the horizontal dpi.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.HorizontalDpi))]
  public Int32? HorizontalDpi
  {
    get => GetValueProperty<int>(ref _HorizontalDpi, GetBackstageElement()?.HorizontalDpi);
    set => UpdateField(ref _HorizontalDpi, value);
  }

  private Int32? _HorizontalDpi;

  /// <summary>
  /// Specifies the vertical dpi.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.VerticalDpi))]
  public Int32? VerticalDpi
  {
    get => GetValueProperty<int>(ref _VerticalDpi, GetBackstageElement()?.VerticalDpi);
    set => UpdateField(ref _VerticalDpi, value);
  }

  private Int32? _VerticalDpi;

  /// <summary>
  /// Specifies the copies.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.Copies))]
  public UInt32? Copies
  {
    get => GetValueProperty<uint>(ref _Copies, GetBackstageElement()?.Copies);
    set => UpdateField(ref _Copies, value);
  }

  private UInt32? _Copies;
}