namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents a container for geographic data query results used in map-based chart visualizations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoChildEntitiesQueryResults</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoDataPointToEntityQueryResults</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoLocationQueryResults</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Clear))]
[DataContract]
[XmlRoot("Clear", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(GeoCache))]
public partial class Clear: ModelElement<DXO16DCD.Clear>
{
  /// <summary>
  /// Specifies the geo location query results.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Clear.GeoLocationQueryResults))]
  public GeoLocationQueryResults? GeoLocationQueryResults
  {
    get => GetProperty<GeoLocationQueryResults>(ref _GeoLocationQueryResults, GetBackstageObject()?.GeoLocationQueryResults);
    set => SetProperty(ref _GeoLocationQueryResults, value);
  }
  private GeoLocationQueryResults? _GeoLocationQueryResults;

  /// <summary>
  /// Specifies the geo data entity query results.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Clear.GeoDataEntityQueryResults))]
  public GeoDataEntityQueryResults? GeoDataEntityQueryResults
  {
    get => GetProperty<GeoDataEntityQueryResults>(ref _GeoDataEntityQueryResults, GetBackstageObject()?.GeoDataEntityQueryResults);
    set => SetProperty(ref _GeoDataEntityQueryResults, value);
  }
  private GeoDataEntityQueryResults? _GeoDataEntityQueryResults;

  /// <summary>
  /// Specifies the geo data point to entity query results.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Clear.GeoDataPointToEntityQueryResults))]
  public GeoDataPointToEntityQueryResults? GeoDataPointToEntityQueryResults
  {
    get => GetProperty<GeoDataPointToEntityQueryResults>(ref _GeoDataPointToEntityQueryResults, GetBackstageObject()?.GeoDataPointToEntityQueryResults);
    set => SetProperty(ref _GeoDataPointToEntityQueryResults, value);
  }
  private GeoDataPointToEntityQueryResults? _GeoDataPointToEntityQueryResults;

  /// <summary>
  /// Specifies the geo child entities query results.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Clear.GeoChildEntitiesQueryResults))]
  public GeoChildEntitiesQueryResults? GeoChildEntitiesQueryResults
  {
    get => GetProperty<GeoChildEntitiesQueryResults>(ref _GeoChildEntitiesQueryResults, GetBackstageObject()?.GeoChildEntitiesQueryResults);
    set => SetProperty(ref _GeoChildEntitiesQueryResults, value);
  }
  private GeoChildEntitiesQueryResults? _GeoChildEntitiesQueryResults;

  /// <summary>
  /// Specifies the geo parent entities query results.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Clear.GeoParentEntitiesQueryResults))]
  public GeoParentEntitiesQueryResults? GeoParentEntitiesQueryResults
  {
    get => GetProperty<GeoParentEntitiesQueryResults>(ref _GeoParentEntitiesQueryResults, GetBackstageObject()?.GeoParentEntitiesQueryResults);
    set => SetProperty(ref _GeoParentEntitiesQueryResults, value);
  }
  private GeoParentEntitiesQueryResults? _GeoParentEntitiesQueryResults;
}
