namespace DocumentModel.Drawings;
/// <summary>
///   List of Shape Paths.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Path</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.PathList))]
[DataContract]
[XmlRoot("PathList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(CustomGeometry))]
public partial class PathList : ModelElementCollection<Path, DXD.PathList, DXD.Path>
{
}
