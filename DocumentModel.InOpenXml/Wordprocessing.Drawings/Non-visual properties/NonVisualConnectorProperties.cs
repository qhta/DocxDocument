using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
///   Represents non-visual properties for connector shapes in a WordprocessingML document.
///   Provides access to connection locks, start and end connection information, and extension data for connectors, as defined in DrawingML and WordprocessingML schemas.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ConnectionShapeLocks</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDS.NonVisualConnectorProperties))]
[DataContract]
[XmlRoot("NonVisualConnectorProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordprocessingShape))]
public partial class NonVisualConnectorProperties: ModelElement<DXO10WDS.NonVisualConnectorProperties>
{
  /// <summary>
  ///   The set of locks applied to the connector shape, restricting certain types of modifications or interactions (e.g., moving, resizing, or editing the connector).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.NonVisualConnectorProperties.ConnectionShapeLocks))]
  public ConnectionShapeLocks? ConnectionShapeLocks
  {
    get => GetProperty<ConnectionShapeLocks>(ref _ConnectionShapeLocks, GetBackstageObject()?.ConnectionShapeLocks);
    set => SetProperty(ref _ConnectionShapeLocks, value);
  }
  private ConnectionShapeLocks? _ConnectionShapeLocks;

  /// <summary>
  ///   The definition of the starting connection point for the connector, specifying how it attaches to the starting shape or anchor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.NonVisualConnectorProperties.StartConnection))]
  public ConnectionType? StartConnection
  {
    get => GetProperty<ConnectionType>(ref _StartConnection, GetBackstageObject()?.StartConnection);
    set => SetProperty(ref _StartConnection, value);
  }
  private ConnectionType? _StartConnection;

  /// <summary>
  ///   The definition of the ending connection point for the connector, specifying how it attaches to the ending shape or anchor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.NonVisualConnectorProperties.EndConnection))]
  public ConnectionType? EndConnection
  {
    get => GetProperty<ConnectionType>(ref _EndConnection, GetBackstageObject()?.EndConnection);
    set => SetProperty(ref _EndConnection, value);
  }
  private ConnectionType? _EndConnection;

  /// <summary>
  ///   The list of extension elements for the connector, allowing for future extensibility and application-specific data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.NonVisualConnectorProperties.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
