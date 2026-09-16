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
    get => GetElement(ref _NonVisualGroupShapeProperties, GetBackstageObject(), typeof(DXDCD.NonVisualGroupShapeProperties));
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
    get => GetElement(ref _GroupShapeProperties, GetBackstageObject(), typeof(DXDCD.GroupShapeProperties));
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
    get => GetElement(ref _Shape, GetBackstageObject(), typeof(DXDCD.Shape));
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
    get => GetElement(ref _ChildGroupShape, GetBackstageObject(), typeof(DXDCD.GroupShape));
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
    get => GetElement(ref _GraphicFrame, GetBackstageObject(), typeof(DXDCD.GraphicFrame));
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
    get => GetElement(ref _ConnectionShape, GetBackstageObject(), typeof(DXDCD.ConnectionShape));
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
    get => GetElement(ref _Picture, GetBackstageObject(), typeof(DXDCD.Picture));
    set => SetProperty(ref _Picture, value);
  }
  private Picture? _Picture;
}
