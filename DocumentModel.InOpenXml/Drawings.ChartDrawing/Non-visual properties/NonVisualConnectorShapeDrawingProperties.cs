namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for connector shapes in chart drawings, including general drawing properties and connection-specific settings.
/// </summary>
[OpenXmlType(typeof(DXDCD.NonVisualConnectorShapeDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualConnectorShapeDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(ConnectionShape))]
public partial class
  NonVisualConnectorShapeDrawingProperties: ModelElement<DXDCD.NonVisualConnectorShapeDrawingProperties>
{
  /// <summary>
  /// General non-visual properties for the connector shape, such as ID, name, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualConnectorShapeDrawingProperties.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual properties specific to connection shapes, including locks and connection endpoints.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualConnectorShapeDrawingProperties.NonVisualConnectionShapeProperties))]
  public NonVisualConnectionShapeProperties? NonVisualConnectionShapeProperties
  {
    get => GetProperty<NonVisualConnectionShapeProperties>(ref _NonVisualConnectionShapeProperties, GetBackstageObject()?.NonVisualConnectionShapeProperties);
    set => SetProperty(ref _NonVisualConnectionShapeProperties, value);
  }
  private NonVisualConnectionShapeProperties? _NonVisualConnectionShapeProperties;
}