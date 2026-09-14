namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes a graphic frame in chart drawings, including macro references, publishing options, non-visual properties, transformation settings, and contained graphical objects.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualGraphicFrameProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.Transform</description></item>
/// <item><description>DocumentModel.Drawings.Graphic</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.GraphicFrame))]
[DataContract]
[XmlRoot("GraphicFrame", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(AbsoluteAnchorSize))]
[ChildOf(typeof(GroupShape))]
[ChildOf(typeof(RelativeAnchorSize))]
public partial class GraphicFrame: ModelElement<DXDCD.GraphicFrame>
{
  /// <summary>
  /// Macro name or reference for custom functionality associated with the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.GraphicFrame.Macro))]
  public string? Macro
  {
    get => GetProperty(ref _Macro, GetBackstageObject()?.Macro);
    set => SetProperty(ref _Macro, value);
  }
  private string? _Macro;

  /// <summary>
  /// Indicates whether the graphic frame should be published to a server or external destination.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.GraphicFrame.Published))]
  public bool? Published
  {
    get => GetProperty<bool>(ref _Published, GetBackstageObject()?.Published);
    set => SetProperty(ref _Published, value);
  }
  private bool? _Published;

  /// <summary>
  /// Non-visual properties for the graphic frame, including identifiers, names, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.NonVisualGraphicFrameProperties))]
  public NonVisualGraphicFrameProperties? NonVisualGraphicFrameProperties
  {
    get => GetElement<NonVisualGraphicFrameProperties, DXDCD.NonVisualGraphicFrameProperties>(
      ref _NonVisualGraphicFrameProperties, GetBackstageObject());
    set => SetProperty(ref _NonVisualGraphicFrameProperties, value);
  }
  private NonVisualGraphicFrameProperties? _NonVisualGraphicFrameProperties;

  /// <summary>
  /// Transformation settings for positioning, scaling, or rotating the graphic frame within the drawing canvas.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Transform))]
  public Transform? Transform
  {
    get => GetElement<Transform, DXDCD.Transform>(ref _Transform, GetBackstageObject());
    set => SetProperty(ref _Transform, value);
  }
  private Transform? _Transform;

  /// <summary>
  /// Graphical object contained within the frame, such as charts, images, or diagrams.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Graphic))]
  public Graphic? Graphic
  {
    get => GetElement<Graphic, DXD.Graphic>(ref _Graphic, GetBackstageObject());
    set => SetProperty(ref _Graphic, value);
  }
  private Graphic? _Graphic;
}
