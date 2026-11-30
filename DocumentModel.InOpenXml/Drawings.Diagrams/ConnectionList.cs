namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Connection List.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Connection</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.ConnectionList))]
[DataContract]
[XmlRoot("ConnectionList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DataModel))]
[ChildOf(typeof(DataModelRoot))]
public partial class ConnectionList : ModelElementCollection<Connection, DXDD.ConnectionList, DXDD.Connection>
{
}
