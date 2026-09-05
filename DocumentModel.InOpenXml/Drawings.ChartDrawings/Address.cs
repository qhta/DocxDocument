namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents a geographic address used for chart data visualization and mapping features.
/// </summary>
/// <remarks>
///   This class defines a structured address representation
///   used in chart drawings, particularly for geographic and map-based visualizations. The address contains
///   standardized components including street address, country/region, administrative districts, postal code,
///   locality, and ISO country code. This structured format enables accurate geocoding and location-based
///   data visualization in charts, supporting features such as map charts and geographic data series.
///   The address components follow international addressing standards to ensure compatibility across
///   different regions and mapping services.
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Address))]
[DataContract]
[XmlRoot("Address", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class Address: ModelElement<DXO16DCD.Address>
{
  /// <summary>
  /// Specifies the address1.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Address.Address1))]
  public string? Address1
  {
    get => GetStringProperty(ref _Address1, GetBackstageElement()?.Address1);
    set => UpdateStringField(ref _Address1, value);
  }
  private string? _Address1;

  /// <summary>
  /// Specifies the country region.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Address.CountryRegion))]
  public string? CountryRegion
  {
    get => GetStringProperty(ref _CountryRegion, GetBackstageElement()?.CountryRegion);
    set => UpdateStringField(ref _CountryRegion, value);
  }
  private string? _CountryRegion;

  /// <summary>
  /// Specifies the admin district1.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Address.AdminDistrict1))]
  public string? AdminDistrict1
  {
    get => GetStringProperty(ref _AdminDistrict1, GetBackstageElement()?.AdminDistrict1);
    set => UpdateStringField(ref _AdminDistrict1, value);
  }
  private string? _AdminDistrict1;

  /// <summary>
  /// Specifies the admin district2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Address.AdminDistrict2))]
  public string? AdminDistrict2
  {
    get => GetStringProperty(ref _AdminDistrict2, GetBackstageElement()?.AdminDistrict2);
    set => UpdateStringField(ref _AdminDistrict2, value);
  }
  private string? _AdminDistrict2;

  /// <summary>
  /// Specifies the postal code.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Address.PostalCode))]
  public string? PostalCode
  {
    get => GetStringProperty(ref _PostalCode, GetBackstageElement()?.PostalCode);
    set => UpdateStringField(ref _PostalCode, value);
  }
  private string? _PostalCode;

  /// <summary>
  /// Specifies the locality.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Address.Locality))]
  public string? Locality
  {
    get => GetStringProperty(ref _Locality, GetBackstageElement()?.Locality);
    set => UpdateStringField(ref _Locality, value);
  }
  private string? _Locality;

  /// <summary>
  /// Specifies the iso country code.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Address.IsoCountryCode))]
  public string? IsoCountryCode
  {
    get => GetStringProperty(ref _IsoCountryCode, GetBackstageElement()?.IsoCountryCode);
    set => UpdateStringField(ref _IsoCountryCode, value);
  }
  private string? _IsoCountryCode;
}