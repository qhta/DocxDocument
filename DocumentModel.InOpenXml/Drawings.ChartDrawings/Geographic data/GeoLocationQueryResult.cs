namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the result of a geographic location query, containing both the query specification and retrieved location data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoLocationQuery</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoLocations</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoLocationQueryResult))]
[DataContract]
[XmlRoot("GeoLocationQueryResult", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(GeoLocationQueryResults))]
public partial class GeoLocationQueryResult: ModelElement<DXO16DCD.GeoLocationQueryResult>
{
  /// <summary>
  /// Specifies the geo location query.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoLocationQueryResult.GeoLocationQuery))]
  public GeoLocationQuery? GeoLocationQuery
  {
    get => GetProperty<GeoLocationQuery>(ref _GeoLocationQuery, GetBackstageObject()?.GeoLocationQuery);
    set => SetProperty(ref _GeoLocationQuery, value);
  }
  private GeoLocationQuery? _GeoLocationQuery;

  /// <summary>
  /// Specifies the geo locations.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoLocationQueryResult.GeoLocations))]
  public GeoLocations? GeoLocations
  {
    get => GetProperty<GeoLocations>(ref _GeoLocations, GetBackstageObject()?.GeoLocations);
    set => SetProperty(ref _GeoLocations, value);
  }
  private GeoLocations? _GeoLocations;
}
