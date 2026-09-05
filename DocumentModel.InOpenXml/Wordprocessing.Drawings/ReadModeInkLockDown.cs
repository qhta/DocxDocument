namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents settings for freezing the document layout in read mode for ink content in a Wordprocessing document.
/// This class provides properties for controlling page usage, virtual page dimensions, and font size scaling, enabling consistent rendering and layout preservation when displaying ink annotations or drawings.
/// </summary>
[OpenXmlType(typeof(DXW.ReadModeInkLockDown))]
[DataContract]
[XmlRoot("ReadModeInkLockDown", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class ReadModeInkLockDown: ModelElement<DXW.ReadModeInkLockDown>
{
  /// <summary>
  /// Indicates whether actual pages are used instead of virtual pages for layout, affecting how ink content is rendered and paginated.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ReadModeInkLockDown.UseActualPages))]
  public bool? UseActualPages
  {
    get => GetValueProperty<bool>(ref _UseActualPages, GetBackstageElement()?.UseActualPages);
    set => UpdateField(ref _UseActualPages, value);
  }

  private bool? _UseActualPages;

  /// <summary>
  /// The width of the virtual page, specified in units relevant to the document, used for layout calculations in read mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ReadModeInkLockDown.Width))]
  public PixelsMeasure? Width
  {
    get => GetProperty<PixelsMeasure>(ref _Width, GetBackstageElement()?.Width);
    set => UpdateField(ref _Width, value);
  }

  private PixelsMeasure? _Width;

  /// <summary>
  /// The height of the virtual page, specified in units relevant to the document, used for layout calculations in read mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ReadModeInkLockDown.Height))]
  public PixelsMeasure? Height
  {
    get => GetProperty<PixelsMeasure>(ref _Height, GetBackstageElement()?.Height);
    set => UpdateField(ref _Height, value);
  }

  private PixelsMeasure? _Height;

  /// <summary>
  /// The scaling factor for font size, specified as a string, used to adjust text size for consistent appearance in read mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ReadModeInkLockDown.FontSize))]
  public Percentage? FontSize
  {
    get => GetValueProperty<Percentage>(ref _FontSize, GetBackstageElement()?.FontSize);
    set => UpdateField(ref _FontSize, value);
  }

  private Percentage? _FontSize;
}