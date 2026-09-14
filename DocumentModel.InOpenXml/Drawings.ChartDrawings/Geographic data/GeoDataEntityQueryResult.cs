namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the result of a geographic data entity query, containing both the query specification and retrieved entity data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoData</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoDataEntityQuery</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoDataEntityQueryResult))]
[DataContract]
[XmlRoot("GeoDataEntityQueryResult", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class GeoDataEntityQueryResult: ModelElement<DXO16DCD.GeoDataEntityQueryResult>
{
  /// <summary>
  /// Specifies the geo data entity query.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoDataEntityQueryResult.GeoDataEntityQuery))]
  public GeoDataEntityQuery? GeoDataEntityQuery
  {
    get => GetProperty<GeoDataEntityQuery>(ref _GeoDataEntityQuery, GetBackstageObject()?.GeoDataEntityQuery);
    set => SetProperty(ref _GeoDataEntityQuery, value);
  }
  private GeoDataEntityQuery? _GeoDataEntityQuery;

  /// <summary>
  /// Specifies the geo data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoDataEntityQueryResult.GeoData))]
  public GeoData? GeoData
  {
    get => GetProperty<GeoData>(ref _GeoData, GetBackstageObject()?.GeoData);
    set => SetProperty(ref _GeoData, value);
  }
  private GeoData? _GeoData;
}
