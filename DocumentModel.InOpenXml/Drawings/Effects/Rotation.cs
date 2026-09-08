namespace DocumentModel.Drawings;
/// <summary>
///   Represents rotation parameters, including latitude, longitude, and revolution values.
/// </summary>
[OpenXmlType(typeof(DXD.Rotation))]
[DataContract]
[XmlRoot("Rotation", Namespace = "DocumentModel.Drawings")]
public partial class Rotation : ModelElement<DXD.Rotation>
{
  /// <summary>
  ///   Latitude value for the rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rotation.Latitude))]
  public Int32? Latitude
  {
    get => GetProperty(ref _Latitude, GetBackstageElement()?.Latitude);
    set => UpdateField(ref _Latitude, value);
  }
  private Int32? _Latitude;

  /// <summary>
  ///   Longitude value for the rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rotation.Longitude))]
  public Int32? Longitude
  {
    get => GetProperty(ref _Longitude, GetBackstageElement()?.Longitude);
    set => UpdateField(ref _Longitude, value);
  }
  private Int32? _Longitude;

  /// <summary>
  ///   Revolution value for the rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rotation.Revolution))]
  public Int32? Revolution
  {
    get => GetProperty(ref _Revolution, GetBackstageElement()?.Revolution);
    set => UpdateField(ref _Revolution, value);
  }
  private Int32? _Revolution;
}