namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents a collection of child geographic entities within a hierarchical geographic structure.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoHierarchyEntity</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoChildEntities))]
[DataContract]
[XmlRoot("GeoChildEntities", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(GeoChildEntitiesQueryResult))]
public partial class GeoChildEntities : ModelElementCollection<GeoHierarchyEntity, DXO16DCD.GeoChildEntities, DXO16DCD.GeoHierarchyEntity>
{
}
