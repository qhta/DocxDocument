namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents a collection of data point-to-entity mapping query results cached for map-based chart visualizations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoDataPointToEntityQueryResult</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoDataPointToEntityQueryResults))]
[DataContract]
[XmlRoot("GeoDataPointToEntityQueryResults", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Clear))]
public partial class GeoDataPointToEntityQueryResults : ModelElementCollection<GeoDataPointToEntityQueryResult, DXO16DCD.GeoDataPointToEntityQueryResults, DXO16DCD.GeoDataPointToEntityQueryResult>
{
}
