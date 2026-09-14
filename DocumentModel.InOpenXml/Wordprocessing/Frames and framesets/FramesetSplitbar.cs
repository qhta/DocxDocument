namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the properties for a frameset splitter in a WordprocessingML document.
/// This class provides properties for splitter width, color, border visibility, and border style, enabling advanced customization of the appearance and behavior of frameset splitters within document layouts.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.WordColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.FramesetSplitbar))]
[DataContract]
[XmlRoot("FramesetSplitbar", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Frameset))]
public partial class FramesetSplitbar: ModelElement<DXW.FramesetSplitbar>
{
  /// <summary>
  /// Width of the frameset splitter, specified in twips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FramesetSplitbar.Width))]
  public Twips? Width
  {
    get => GetProperty<Twips>(ref _Width, GetBackstageObject()?.Width);
    set => SetProperty(ref _Width, value);
  }
  private Twips? _Width;

  /// <summary>
  /// Color of the frameset splitter, specified as an abstract color value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FramesetSplitbar.Color))]
  public DocumentModel.AnyColor? Color
  {
    get => GetProperty<DocumentModel.AnyColor>(ref _Color, GetBackstageObject()?.Color);
    set => SetProperty(ref _Color, value);
  }
  private DocumentModel.AnyColor? _Color;

  /// <summary>
  /// Indicates whether frameset splitters should not be displayed (no border).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FramesetSplitbar.NoBorder))]
  public bool? NoBorder
  {
    get => GetProperty<bool>(ref _NoBorder, GetBackstageObject()?.NoBorder);
    set => SetProperty(ref _NoBorder, value);
  }
  private bool? _NoBorder;

  /// <summary>
  /// Indicates whether the frameset splitter uses a flat border style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FramesetSplitbar.FlatBorders))]
  public bool? FlatBorders
  {
    get => GetProperty<bool>(ref _FlatBorders, GetBackstageObject()?.FlatBorders);
    set => SetProperty(ref _FlatBorders, value);
  }
  private bool? _FlatBorders;
}
