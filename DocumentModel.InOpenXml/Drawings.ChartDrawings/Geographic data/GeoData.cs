namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents geographic data for a specific entity including identification, bounding box coordinates, and geometric boundaries.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoPolygons</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoData))]
[DataContract]
[XmlRoot("GeoData", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(GeoDataEntityQueryResult))]
public partial class GeoData: ModelElement<DXO16DCD.GeoData>
{
  /// <summary>
  /// Specifies the entity name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoData.EntityName))]
  public string? EntityName
  {
    get => GetProperty(ref _EntityName, GetBackstageObject()?.EntityName);
    set => SetProperty(ref _EntityName, value);
  }
  private string? _EntityName;

  /// <summary>
  /// Specifies the entity id.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoData.EntityId))]
  public string? EntityId
  {
    get => GetProperty(ref _EntityId, GetBackstageObject()?.EntityId);
    set => SetProperty(ref _EntityId, value);
  }
  private string? _EntityId;

  /// <summary>
  /// Specifies the east.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoData.East))]
  public Double? East
  {
    get => GetProperty<Double>(ref _East, GetBackstageObject()?.East);
    set => SetProperty(ref _East, value);
  }
  private Double? _East;

  /// <summary>
  /// Specifies the west.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoData.West))]
  public Double? West
  {
    get => GetProperty<Double>(ref _West, GetBackstageObject()?.West);
    set => SetProperty(ref _West, value);
  }
  private Double? _West;

  /// <summary>
  /// Specifies the north.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoData.North))]
  public Double? North
  {
    get => GetProperty<Double>(ref _North, GetBackstageObject()?.North);
    set => SetProperty(ref _North, value);
  }
  private Double? _North;

  /// <summary>
  /// Specifies the south.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoData.South))]
  public Double? South
  {
    get => GetProperty<Double>(ref _South, GetBackstageObject()?.South);
    set => SetProperty(ref _South, value);
  }
  private Double? _South;

  /// <summary>
  /// Specifies the geo polygons.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoData.GeoPolygons))]
  public GeoPolygons? GeoPolygons
  {
    get => GetProperty<GeoPolygons>(ref _GeoPolygons, GetBackstageObject()?.GeoPolygons);
    set => SetProperty(ref _GeoPolygons, value);
  }
  private GeoPolygons? _GeoPolygons;

  /// <summary>
  /// Specifies the copyrights.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoData.Copyrights))]
  public Copyrights? Copyrights
  {
    get => GetProperty<Copyrights>(ref _Copyrights, GetBackstageObject()?.Copyrights);
    set => SetProperty(ref _Copyrights, value);
  }
  private Copyrights? _Copyrights;
}
