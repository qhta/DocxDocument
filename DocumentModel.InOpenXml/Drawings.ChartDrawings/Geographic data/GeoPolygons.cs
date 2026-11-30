namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents a collection of polygons that define the complete geographic boundaries of an entity.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoPolygon</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoPolygons))]
[DataContract]
[XmlRoot("GeoPolygons", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(GeoData))]
public partial class GeoPolygons : ModelElementCollection<GeoPolygon, DXO16DCD.GeoPolygons, DXO16DCD.GeoPolygon>
{
}
