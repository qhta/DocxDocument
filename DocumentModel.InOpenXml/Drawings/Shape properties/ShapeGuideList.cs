namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of shape guides, each defining a named formula for shape geometry calculations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ShapeGuide</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ShapeGuideList))]
[DataContract]
[XmlRoot("ShapeGuideList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(CustomGeometry))]
public partial class ShapeGuideList : ModelElementCollection<ShapeGuide, DXD.ShapeGuideList, DXD.ShapeGuide>
{
}
