namespace DocumentModel.Drawings;
/// <summary>
/// Represents a collection of shape connection sites, each defining a position and angle where connectors can attach to a shape.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Position</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ConnectionSiteList))]
[DataContract]
[XmlRoot("ConnectionSiteList", Namespace = "DocumentModel.Drawings")]
public partial class ConnectionSiteList : ModelElementCollection<ConnectionSite, DXD.ConnectionSiteList, DXD.ConnectionSite>
{
}
