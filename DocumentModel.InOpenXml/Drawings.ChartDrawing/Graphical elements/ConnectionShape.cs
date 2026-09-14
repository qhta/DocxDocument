namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes a connection shape in chart drawings, including macro references, publishing options, non-visual connector properties, shape formatting, and style settings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.NonVisualConnectorShapeDrawingProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.Style</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.ConnectionShape))]
[DataContract]
[XmlRoot("ConnectionShape", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(AbsoluteAnchorSize))]
[ChildOf(typeof(GroupShape))]
[ChildOf(typeof(RelativeAnchorSize))]
public partial class ConnectionShape: ModelElement<DXDCD.ConnectionShape>
{
  /// <summary>
  /// Macro name or reference for custom functionality associated with the connection shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.ConnectionShape.Macro))]
  public string? Macro
  {
    get => GetProperty(ref _Macro, GetBackstageObject()?.Macro);
    set => SetProperty(ref _Macro, value);
  }
  private string? _Macro;

  /// <summary>
  /// Indicates whether the connection shape should be published to a server or external destination.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.ConnectionShape.Published))]
  public bool? Published
  {
    get => GetProperty<bool>(ref _Published, GetBackstageObject()?.Published);
    set => SetProperty(ref _Published, value);
  }
  private bool? _Published;

  /// <summary>
  /// Non-visual properties for the connector shape, including drawing and connection settings.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.NonVisualConnectorShapeDrawingProperties))]
  public NonVisualConnectorShapeDrawingProperties? NonVisualConnectorShapeDrawingProperties
  {
    get => GetElement<NonVisualConnectorShapeDrawingProperties, DXDCD.NonVisualConnectorShapeDrawingProperties>(
      ref _NonVisualConnectorShapeDrawingProperties, GetBackstageObject());
    set => SetProperty(ref _NonVisualConnectorShapeDrawingProperties, value);
  }
  private NonVisualConnectorShapeDrawingProperties? _NonVisualConnectorShapeDrawingProperties;

  /// <summary>
  /// Formatting and visual properties for the connection shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties, DXDCD.ShapeProperties>(ref _ShapeProperties, GetBackstageObject());
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// GroupStyle settings applied to the connection shape for appearance customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Style))]
  public Style? Style
  {
    get => GetElement<Style, DXDCD.Style>(ref _Style, GetBackstageObject());
    set => SetProperty(ref _Style, value);
  }
  private Style? _Style;
}
