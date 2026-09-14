using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents a complete geographic location with coordinates, entity identification, and address information.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.Address</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.GeoLocation))]
[DataContract]
[XmlRoot("GeoLocation", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(GeoLocations))]
public partial class GeoLocation: ModelElement<DXO16DCD.GeoLocation>
{
  /// <summary>
  /// Specifies the latitude.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoLocation.Latitude))]
  public Double? Latitude
  {
    get => GetProperty<Double>(ref _Latitude, GetBackstageObject()?.Latitude);
    set => SetProperty(ref _Latitude, value);
  }
  private Double? _Latitude;

  /// <summary>
  /// Specifies the longitude.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoLocation.Longitude))]
  public Double? Longitude
  {
    get => GetProperty<Double>(ref _Longitude, GetBackstageObject()?.Longitude);
    set => SetProperty(ref _Longitude, value);
  }
  private Double? _Longitude;

  /// <summary>
  /// Specifies the entity name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoLocation.EntityName))]
  public string? EntityName
  {
    get => GetProperty(ref _EntityName, GetBackstageObject()?.EntityName);
    set => SetProperty(ref _EntityName, value);
  }
  private string? _EntityName;

  /// <summary>
  /// Specifies the entity type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoLocation.EntityType))]
  public EntityTypeEnum? EntityType
  {
    get => GetProperty<EntityTypeEnum>(ref _EntityType, GetBackstageObject()?.EntityType);
    set => SetProperty(ref _EntityType, value);
  }
  private EntityTypeEnum? _EntityType;

  /// <summary>
  /// Specifies the address.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.GeoLocation.Address))]
  public Address? Address
  {
    get => GetProperty<Address>(ref _Address, GetBackstageObject()?.Address);
    set => SetProperty(ref _Address, value);
  }
  private Address? _Address;
}
