namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Point List.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Point</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.PointList))]
[DataContract]
[XmlRoot("PointList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DataModel))]
[ChildOf(typeof(DataModelRoot))]
public partial class PointList : ModelElementCollection<Point, DXDD.PointList, DXDD.Point>
{
}
