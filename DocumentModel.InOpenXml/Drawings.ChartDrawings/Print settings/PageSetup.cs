using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the PageSetup Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.PageSetup))]
[DataContract]
[XmlRoot("PageSetup", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(PrintSettings))]
public partial class PageSetup: ModelElement<DXO16DCD.PageSetup>
{
  /// <summary>
  /// Specifies the paper size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.PaperSize))]
  public UInt32? PaperSize
  {
    get => GetProperty<uint>(ref _PaperSize, GetBackstageObject()?.PaperSize);
    set => SetProperty(ref _PaperSize, value);
  }
  private UInt32? _PaperSize;

  /// <summary>
  /// Specifies the first page number.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.FirstPageNumber))]
  public UInt32? FirstPageNumber
  {
    get => GetProperty<uint>(ref _FirstPageNumber, GetBackstageObject()?.FirstPageNumber);
    set => SetProperty(ref _FirstPageNumber, value);
  }
  private UInt32? _FirstPageNumber;

  /// <summary>
  /// Specifies the orientation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.Orientation))]
  public PageOrientation? Orientation
  {
    get => GetProperty<PageOrientation>(ref _Orientation, GetBackstageObject()?.Orientation);
    set => SetProperty(ref _Orientation, value);
  }
  private PageOrientation? _Orientation;

  /// <summary>
  /// Specifies the black and white.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.BlackAndWhite))]
  public bool? BlackAndWhite
  {
    get => GetProperty<bool>(ref _BlackAndWhite, GetBackstageObject()?.BlackAndWhite);
    set => SetProperty(ref _BlackAndWhite, value);
  }
  private bool? _BlackAndWhite;

  /// <summary>
  /// Specifies the draft.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.Draft))]
  public bool? Draft
  {
    get => GetProperty<bool>(ref _Draft, GetBackstageObject()?.Draft);
    set => SetProperty(ref _Draft, value);
  }
  private bool? _Draft;

  /// <summary>
  /// Specifies the use first page number.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.UseFirstPageNumber))]
  public bool? UseFirstPageNumber
  {
    get => GetProperty<bool>(ref _UseFirstPageNumber, GetBackstageObject()?.UseFirstPageNumber);
    set => SetProperty(ref _UseFirstPageNumber, value);
  }
  private bool? _UseFirstPageNumber;

  /// <summary>
  /// Specifies the horizontal dpi.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.HorizontalDpi))]
  public Int32? HorizontalDpi
  {
    get => GetProperty<int>(ref _HorizontalDpi, GetBackstageObject()?.HorizontalDpi);
    set => SetProperty(ref _HorizontalDpi, value);
  }
  private Int32? _HorizontalDpi;

  /// <summary>
  /// Specifies the vertical dpi.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.VerticalDpi))]
  public Int32? VerticalDpi
  {
    get => GetProperty<int>(ref _VerticalDpi, GetBackstageObject()?.VerticalDpi);
    set => SetProperty(ref _VerticalDpi, value);
  }
  private Int32? _VerticalDpi;

  /// <summary>
  /// Specifies the copies.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageSetup.Copies))]
  public UInt32? Copies
  {
    get => GetProperty<uint>(ref _Copies, GetBackstageObject()?.Copies);
    set => SetProperty(ref _Copies, value);
  }
  private UInt32? _Copies;
}