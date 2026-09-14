namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the result of a geographic child entities query, containing both the query specification and retrieved data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoChildEntities</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoChildEntitiesQuery</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoChildEntitiesQueryResult))]
[DataContract]
[XmlRoot("GeoChildEntitiesQueryResult", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(GeoChildEntitiesQueryResults))]
public partial class GeoChildEntitiesQueryResult: ModelElement<DXO16DCD.GeoChildEntitiesQueryResult>
{
  /// <summary>
  /// Specifies the geo child entities query.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoChildEntitiesQueryResult.GeoChildEntitiesQuery))]
  public GeoChildEntitiesQuery? GeoChildEntitiesQuery
  {
    get => GetProperty<GeoChildEntitiesQuery>(ref _GeoChildEntitiesQuery, GetBackstageObject()?.GeoChildEntitiesQuery);
    set => SetProperty(ref _GeoChildEntitiesQuery, value);
  }
  private GeoChildEntitiesQuery? _GeoChildEntitiesQuery;

  /// <summary>
  /// Specifies the geo child entities.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoChildEntitiesQueryResult.GeoChildEntities))]
  public GeoChildEntities? GeoChildEntities
  {
    get => GetProperty<GeoChildEntities>(ref _GeoChildEntities, GetBackstageObject()?.GeoChildEntities);
    set => SetProperty(ref _GeoChildEntities, value);
  }
  private GeoChildEntities? _GeoChildEntities;
}
