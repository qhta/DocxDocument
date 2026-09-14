namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents a cache of geographic data query results used for map-based chart visualizations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.Clear</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoCache))]
[DataContract]
[XmlRoot("GeoCache", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Geography))]
public partial class GeoCache: ModelElement<DXO16DCD.GeoCache>
{
  /// <summary>
  /// Specifies the provider.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoCache.Provider))]
  public string? Provider
  {
    get => GetProperty(ref _Provider, GetBackstageObject()?.Provider);
    set => SetProperty(ref _Provider, value);
  }
  private string? _Provider;

  /// <summary>
  /// Specifies the xsd base64binary.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Xsdbase64Binary))]
  public string? XsdBase64Binary
  {
    get => GetElement<string?, DXO16DCD.Xsdbase64Binary>(ref _XsdBase64Binary, GetBackstageObject());
    set => SetProperty(ref _XsdBase64Binary, value);
  }
  private string? _XsdBase64Binary;

  /// <summary>
  /// Specifies the clear.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Clear))]
  public Clear? Clear
  {
    get => GetElement<Clear?, DXO16DCD.Clear>(ref _Clear, GetBackstageObject());
    set => SetProperty(ref _Clear, value);
  }
  private Clear? _Clear;
}
