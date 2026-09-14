namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the result of a data point-to-entity mapping query, containing both coordinate-based and entity-based query specifications.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoDataPointQuery</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoDataPointToEntityQuery</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoDataPointToEntityQueryResult))]
[DataContract]
[XmlRoot("GeoDataPointToEntityQueryResult", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(GeoDataPointToEntityQueryResults))]
public partial class GeoDataPointToEntityQueryResult: ModelElement<DXO16DCD.GeoDataPointToEntityQueryResult>
{
  /// <summary>
  /// Specifies the geo data point query.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoDataPointToEntityQueryResult.GeoDataPointQuery))]
  public GeoDataPointQuery? GeoDataPointQuery
  {
    get => GetProperty<GeoDataPointQuery>(ref _GeoDataPointQuery, GetBackstageObject()?.GeoDataPointQuery);
    set => SetProperty(ref _GeoDataPointQuery, value);
  }
  private GeoDataPointQuery? _GeoDataPointQuery;

  /// <summary>
  /// Specifies the geo data point to entity query.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoDataPointToEntityQueryResult.GeoDataPointToEntityQuery))]
  public GeoDataPointToEntityQuery? GeoDataPointToEntityQuery
  {
    get => GetProperty<GeoDataPointToEntityQuery>(ref _GeoDataPointToEntityQuery, GetBackstageObject()?.GeoDataPointToEntityQuery);
    set => SetProperty(ref _GeoDataPointToEntityQuery, value);
  }
  private GeoDataPointToEntityQuery? _GeoDataPointToEntityQuery;
}
