namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents a collection of geographic location query results cached for map-based chart visualizations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoLocationQueryResult</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoLocationQueryResults))]
[DataContract]
[XmlRoot("GeoLocationQueryResults", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Clear))]
public partial class GeoLocationQueryResults : ModelElementCollection<GeoLocationQueryResult, DXO16DCD.GeoLocationQueryResults, DXO16DCD.GeoLocationQueryResult>
{
}
