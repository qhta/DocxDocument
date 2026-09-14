namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes the size and positioning of a shape anchored absolutely within a chart drawing, including anchor points, extent, and contained graphical elements.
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
/// <item><description>DocumentModel.Drawings.ChartDrawings.ContentPart</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.AbsoluteAnchorSize))]
[DataContract]
[XmlRoot("AbsoluteAnchorSize", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(DMD.Charts.UserShapes))]
public partial class AbsoluteAnchorSize : ModelElement<DXDCD.AbsoluteAnchorSize>
{
  /// <summary>
  /// Starting anchor point for the shape within the drawing canvas.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.FromAnchor))]
  public FromAnchor? FromAnchor
  {
    get => GetElement<FromAnchor, DXDCD.FromAnchor>(ref _FromAnchor, GetBackstageObject());
    set => SetProperty(ref _FromAnchor, value);
  }
  private FromAnchor? _FromAnchor;

  /// <summary>
  /// Extent specifying the width and height of the anchored shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Extent))]
  public Extent? Extent
  {
    get => GetElement<Extent, DXDCD.Extent>(ref _Extent, GetBackstageObject());
    set => SetProperty(ref _Extent, value);
  }
  private Extent? _Extent;

  /// <summary>
  /// Shape element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Shape))]
  public Shape? Shape
  {
    get => GetElement<Shape, DXDCD.Shape>(ref _Shape, GetBackstageObject());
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
    get => GetElement<GroupShape, DXDCD.GroupShape>(ref _GroupShape, GetBackstageObject());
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
    get => GetElement<GraphicFrame, DXDCD.GraphicFrame>(ref _GraphicFrame, GetBackstageObject());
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
    get => GetElement<ConnectionShape, DXDCD.ConnectionShape>(ref _ConnectionShape, GetBackstageObject());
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
    get => GetElement<Picture, DXDCD.Picture>(ref _Picture, GetBackstageObject());
    set => SetProperty(ref _Picture, value);
  }
  private Picture? _Picture;
}
