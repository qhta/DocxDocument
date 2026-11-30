namespace DocumentModel.Drawings;

/// <summary>
/// Represents a starting connection point for connectors in drawing elements. This class provides properties to define the unique identifier and index of the connection, allowing for precise control over connector placement and behavior in drawings.
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXD.StartConnection))]
[XmlRoot("StartConnection", Namespace = "DocumentModel.Drawings")]
public partial class StartConnection: ConnectionType<DXD.StartConnection>
{
  
}