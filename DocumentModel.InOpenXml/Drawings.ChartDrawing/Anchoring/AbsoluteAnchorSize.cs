namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes the size and positioning of a shape anchored absolutely within a chart drawing, including anchor points, extent, and contained graphical elements.
/// </summary>
[OpenXmlType(typeof(DXDCD.AbsoluteAnchorSize))]
[DataContract]
[XmlRoot("AbsoluteAnchorSize", Namespace = "DocumentModel.Drawings.ChartDrawing")]
public partial class AbsoluteAnchorSize : ModelElement<DXDCD.AbsoluteAnchorSize>
{
  /// <summary>
  /// Starting anchor point for the shape within the drawing canvas.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.FromAnchor))]
  public FromAnchor? FromAnchor
  {
    get => GetElement<FromAnchor, DXDCD.FromAnchor>(ref _FromAnchor, GetBackstageElement());
    set => UpdateField(ref _FromAnchor, value, nameof(FromAnchor));
  }
  private FromAnchor? _FromAnchor;

  /// <summary>
  /// Extent specifying the width and height of the anchored shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Extent))]
  public Extent? Extent
  {
    get => GetElement<Extent, DXDCD.Extent>(ref _Extent, GetBackstageElement());
    set => UpdateField(ref _Extent, value, nameof(Extent));
  }
  private Extent? _Extent;

  /// <summary>
  /// Shape element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Shape))]
  public Shape? Shape
  {
    get => GetElement<Shape, DXDCD.Shape>(ref _Shape, GetBackstageElement());
    set => UpdateField(ref _Shape, value, nameof(Shape));
  }
  private Shape? _Shape;

  /// <summary>
  /// Group shape element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.GroupShape))]
  public GroupShape? GroupShape
  {
    get => GetElement<GroupShape, DXDCD.GroupShape>(ref _GroupShape, GetBackstageElement());
    set => UpdateField(ref _GroupShape, value, nameof(GroupShape));
  }
  private GroupShape? _GroupShape;

  /// <summary>
  /// Graphic frame element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.GraphicFrame))]
  public GraphicFrame? GraphicFrame
  {
    get => GetElement<GraphicFrame, DXDCD.GraphicFrame>(ref _GraphicFrame, GetBackstageElement());
    set => UpdateField(ref _GraphicFrame, value, nameof(GraphicFrame));
  }
  private GraphicFrame? _GraphicFrame;

  /// <summary>
  /// Connection shape element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.ConnectionShape))]
  public ConnectionShape? ConnectionShape
  {
    get => GetElement<ConnectionShape, DXDCD.ConnectionShape>(ref _ConnectionShape, GetBackstageElement());
    set => UpdateField(ref _ConnectionShape, value, nameof(ConnectionShape));
  }
  private ConnectionShape? _ConnectionShape;

  /// <summary>
  /// Picture element contained within the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Picture))]
  public Picture? Picture
  {
    get => GetElement<Picture, DXDCD.Picture>(ref _Picture, GetBackstageElement());
    set => UpdateField(ref _Picture, value, nameof(Picture));
  }
  private Picture? _Picture;
}