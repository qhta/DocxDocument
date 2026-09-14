namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes a group shape in chart drawings, including non-visual and visual properties, contained shapes, child groups, graphic frames, connections, and pictures.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.ConnectionShape</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.GraphicFrame</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.GroupShape</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.GroupShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualGroupShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.Picture</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.Shape</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ContentPart</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.GroupShape))]
[DataContract]
[XmlRoot("GroupShape", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(AbsoluteAnchorSize))]
[ChildOf(typeof(GroupShape))]
[ChildOf(typeof(RelativeAnchorSize))]
public partial class GroupShape: ModelElement<DXDCD.GroupShape>
{
  /// <summary>
  /// Non-visual properties for the group shape, such as identifiers, names, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.NonVisualGroupShapeProperties))]
  public NonVisualGroupShapeProperties? NonVisualGroupShapeProperties
  {
    get => GetElement<NonVisualGroupShapeProperties, DXDCD.NonVisualGroupShapeProperties>(
      ref _NonVisualGroupShapeProperties, GetBackstageObject());
    set => SetProperty(ref _NonVisualGroupShapeProperties, value);
  }
  private NonVisualGroupShapeProperties? _NonVisualGroupShapeProperties;

  /// <summary>
  /// Visual properties and formatting for the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.GroupShapeProperties))]
  public GroupShapeProperties? GroupShapeProperties
  {
    get => GetElement<GroupShapeProperties, DXDCD.GroupShapeProperties>(
      ref _GroupShapeProperties, GetBackstageObject());
    set => SetProperty(ref _GroupShapeProperties, value);
  }
  private GroupShapeProperties? _GroupShapeProperties;

  /// <summary>
  /// Shape element contained within the group.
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
  /// Child group shape element for nested grouping.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.GroupShape))]
  public GroupShape? ChildGroupShape
  {
    get => GetElement<GroupShape, DXDCD.GroupShape>(ref _ChildGroupShape, GetBackstageObject());
    set => SetProperty(ref _ChildGroupShape, value);
  }
  private GroupShape? _ChildGroupShape;

  /// <summary>
  /// Graphic frame element contained within the group.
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
  /// Connection shape element contained within the group.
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
  /// Picture element contained within the group.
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
