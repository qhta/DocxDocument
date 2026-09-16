namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes the size and positioning of a shape anchored relative to other elements in chart drawings, including anchor points and contained graphical elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.ConnectionShape</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.FromAnchor</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.GraphicFrame</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.GroupShape</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.Picture</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.Shape</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.ToAnchor</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ContentPart</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.RelativeAnchorSize))]
[DataContract]
[XmlRoot("RelativeAnchorSize", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(DMD.Charts.UserShapes))]
public partial class RelativeAnchorSize: ModelElement<DXDCD.RelativeAnchorSize>
{
  /// <summary>
  /// Starting anchor point for the shape within the drawing canvas.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.FromAnchor))]
  public FromAnchor? FromAnchor
  {
    get => GetElement(ref _FromAnchor, GetBackstageObject(), typeof(DXDCD.FromAnchor));
    set => SetProperty(ref _FromAnchor, value);
  }
  private FromAnchor? _FromAnchor;

  /// <summary>
  /// Ending anchor point for the shape within the drawing canvas.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.ToAnchor))]
  public ToAnchor? ToAnchor
  {
    get => GetElement(ref _ToAnchor, GetBackstageObject(), typeof(DXDCD.ToAnchor));
    set => SetProperty(ref _ToAnchor, value);
  }
  private ToAnchor? _ToAnchor;

  /// <summary>
  /// Shape element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Shape))]
  public Shape? Shape
  {
    get => GetElement(ref _Shape, GetBackstageObject(), typeof(DXDCD.Shape));
    set => SetProperty(ref _Shape, value);
  }
  private Shape? _Shape;

  /// <summary>
  /// Group shape element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.GroupShape))]
  public GroupShape? GroupShape
  {
    get => GetElement(ref _GroupShape, GetBackstageObject(), typeof(DXDCD.GroupShape));
    set => SetProperty(ref _GroupShape, value);
  }
  private GroupShape? _GroupShape;

  /// <summary>
  /// Graphic frame element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.GraphicFrame))]
  public GraphicFrame? GraphicFrame
  {
    get => GetElement(ref _GraphicFrame, GetBackstageObject(), typeof(DXDCD.GraphicFrame));
    set => SetProperty(ref _GraphicFrame, value);
  }
  private GraphicFrame? _GraphicFrame;

  /// <summary>
  /// Connection shape element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.ConnectionShape))]
  public ConnectionShape? ConnectionShape
  {
    get => GetElement(ref _ConnectionShape, GetBackstageObject(), typeof(DXDCD.ConnectionShape));
    set => SetProperty(ref _ConnectionShape, value);
  }
  private ConnectionShape? _ConnectionShape;

  /// <summary>
  /// Picture element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Picture))]
  public Picture? Picture
  {
    get => GetElement(ref _Picture, GetBackstageObject(), typeof(DXDCD.Picture));
    set => SetProperty(ref _Picture, value);
  }
  private Picture? _Picture;
}
