namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the result of a parent entities query, containing the query specification and retrieved parent entity data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoEntity</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoParentEntitiesQuery</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoParentEntity</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoParentEntitiesQueryResult))]
[DataContract]
[XmlRoot("GeoParentEntitiesQueryResult", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class GeoParentEntitiesQueryResult: ModelElement<DXO16DCD.GeoParentEntitiesQueryResult>
{
  /// <summary>
  /// Specifies the geo parent entities query.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoParentEntitiesQueryResult.GeoParentEntitiesQuery))]
  public GeoParentEntitiesQuery? GeoParentEntitiesQuery
  {
    get => GetProperty<GeoParentEntitiesQuery>(ref _GeoParentEntitiesQuery, GetBackstageObject()?.GeoParentEntitiesQuery);
    set => SetProperty(ref _GeoParentEntitiesQuery, value);
  }
  private GeoParentEntitiesQuery? _GeoParentEntitiesQuery;

  /// <summary>
  /// Specifies the geo entity.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoParentEntitiesQueryResult.GeoEntity))]
  public GeoEntity? GeoEntity
  {
    get => GetProperty<GeoEntity>(ref _GeoEntity, GetBackstageObject()?.GeoEntity);
    set => SetProperty(ref _GeoEntity, value);
  }
  private GeoEntity? _GeoEntity;

  /// <summary>
  /// Specifies the geo parent entity.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoParentEntitiesQueryResult.GeoParentEntity))]
  public GeoParentEntity? GeoParentEntity
  {
    get => GetProperty<GeoParentEntity>(ref _GeoParentEntity, GetBackstageObject()?.GeoParentEntity);
    set => SetProperty(ref _GeoParentEntity, value);
  }
  private GeoParentEntity? _GeoParentEntity;
}
