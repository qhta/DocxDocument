using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the geographic configuration and settings for map-based chart visualizations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.GeoCache</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Geography))]
[DataContract]
[XmlRoot("Geography", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(SeriesLayoutProperties))]
public partial class Geography: ModelElement<DXO16DCD.Geography>
{
  /// <summary>
  /// Specifies the projection type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Geography.ProjectionType))]
  public GeoProjectionType? ProjectionType
  {
    get => GetProperty<GeoProjectionType>(ref _ProjectionType, GetBackstageObject()?.ProjectionType);
    set => SetProperty(ref _ProjectionType, value);
  }
  private GeoProjectionType? _ProjectionType;

  /// <summary>
  /// Specifies the viewed region type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Geography.ViewedRegionType))]
  public GeoMappingLevel? ViewedRegionType
  {
    get => GetProperty<GeoMappingLevel>(ref _ViewedRegionType, GetBackstageObject()?.ViewedRegionType);
    set => SetProperty(ref _ViewedRegionType, value);
  }
  private GeoMappingLevel? _ViewedRegionType;

  /// <summary>
  /// Specifies the culture language.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Geography.CultureLanguage))]
  public string? CultureLanguage
  {
    get => GetProperty(ref _CultureLanguage, GetBackstageObject()?.CultureLanguage);
    set => SetProperty(ref _CultureLanguage, value);
  }
  private string? _CultureLanguage;

  /// <summary>
  /// Specifies the culture region.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Geography.CultureRegion))]
  public string? CultureRegion
  {
    get => GetProperty(ref _CultureRegion, GetBackstageObject()?.CultureRegion);
    set => SetProperty(ref _CultureRegion, value);
  }
  private string? _CultureRegion;

  /// <summary>
  /// Specifies the attribution.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Geography.Attribution))]
  public string? Attribution
  {
    get => GetProperty(ref _Attribution, GetBackstageObject()?.Attribution);
    set => SetProperty(ref _Attribution, value);
  }
  private string? _Attribution;

  /// <summary>
  /// Specifies the geo cache.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Geography.GeoCache))]
  public GeoCache? GeoCache
  {
    get => GetProperty<GeoCache>(ref _GeoCache, GetBackstageObject()?.GeoCache);
    set => SetProperty(ref _GeoCache, value);
  }
  private GeoCache? _GeoCache;
}
