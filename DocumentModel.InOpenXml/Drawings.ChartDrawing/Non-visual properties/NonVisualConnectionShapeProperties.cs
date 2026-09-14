namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a connection shape in chart drawings, including shape locks and connection endpoints.
/// </summary>
[OpenXmlType(typeof(DXDCD.NonVisualConnectionShapeProperties))]
[DataContract]
[XmlRoot("NonVisualConnectionShapeProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(NonVisualConnectorShapeDrawingProperties))]
public partial class
  NonVisualConnectionShapeProperties: ModelElement<DXDCD.NonVisualConnectionShapeProperties> //
{
  /// <summary>
  /// Specifies locking options that restrict editing or manipulation of the connection shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualConnectionShapeProperties.ConnectionShapeLocks))]
  public ConnectionShapeLocks? ConnectionShapeLocks
  {
    get => GetProperty<ConnectionShapeLocks>(ref _ConnectionShapeLocks, GetBackstageObject()?.ConnectionShapeLocks);
    set => SetProperty(ref _ConnectionShapeLocks, value);
  }
  private ConnectionShapeLocks? _ConnectionShapeLocks;

  /// <summary>
  /// Defines the starting connection point for the connection shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualConnectionShapeProperties.StartConnection))]
  public ConnectionType? StartConnection
  {
    get => GetProperty<ConnectionType>(ref _StartConnection, GetBackstageObject()?.StartConnection);
    set => SetProperty(ref _StartConnection, value);
  }
  private ConnectionType? _StartConnection;

  /// <summary>
  /// Defines the ending connection point for the connection shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualConnectionShapeProperties.EndConnection))]
  public ConnectionType? EndConnection
  {
    get => GetProperty<ConnectionType>(ref _EndConnection, GetBackstageObject()?.EndConnection);
    set => SetProperty(ref _EndConnection, value);
  }
  private ConnectionType? _EndConnection;
}