namespace DocumentModel.Drawings;

/// <summary>
/// Represents a connection type for connectors, defining an identifier and index for the connection.
/// </summary>
[OpenXmlType(typeof(DXD.ConnectionType))]
[DataContract]
[XmlRoot("ConnectionType", Namespace = "DocumentModel.Drawings")]
public partial class ConnectionType: ModelElement<DXD.ConnectionType>
{
  /// <summary>
  /// Unique identifier for the connection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionType.Id))]
  public UInt32? Id
  {
    get => _Id ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }

  private UInt32? _Id;

  /// <summary>
  /// Index of the connection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionType.Index))]
  public UInt32? Index
  {
    get => _Index ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value, nameof(Index));
  }

  private UInt32? _Index;
}