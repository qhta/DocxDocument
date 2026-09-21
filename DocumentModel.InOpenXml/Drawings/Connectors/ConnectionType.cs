namespace DocumentModel.Drawings;

/// <summary>
/// Represents a connection type for connectors, defining an identifier and index for the connection.
/// </summary>
[OpenXmlType(typeof(DXD.ConnectionType))]
public abstract partial class ConnectionType<T>: ModelElement<T> where T: DXD.ConnectionType
{
  /// <summary>
  /// Unique identifier for the connection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionType.Id))]
  public UInt32? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt32? _Id;

  /// <summary>
  /// Index of the connection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionType.Index))]
  public UInt32? Index
  {
    get => GetProperty(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;
}

