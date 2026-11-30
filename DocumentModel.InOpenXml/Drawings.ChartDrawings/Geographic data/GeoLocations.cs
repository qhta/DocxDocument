namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents a container for geographic location data retrieved from geocoding operations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoLocation</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoLocations))]
[DataContract]
[XmlRoot("GeoLocations", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(GeoLocationQueryResult))]
public partial class GeoLocations : ModelElementCollection<GeoLocation, DXO16DCD.GeoLocations, DXO16DCD.GeoLocation>
{
}
