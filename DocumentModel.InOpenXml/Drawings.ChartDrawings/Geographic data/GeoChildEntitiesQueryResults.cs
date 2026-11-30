namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents a collection of geographic child entities query results cached for map-based chart visualizations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoChildEntitiesQueryResult</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoChildEntitiesQueryResults))]
[DataContract]
[XmlRoot("GeoChildEntitiesQueryResults", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Clear))]
public partial class GeoChildEntitiesQueryResults : ModelElementCollection<GeoChildEntitiesQueryResult, DXO16DCD.GeoChildEntitiesQueryResults, DXO16DCD.GeoChildEntitiesQueryResult>
{
}
