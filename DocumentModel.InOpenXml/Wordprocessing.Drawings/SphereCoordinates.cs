namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents spherical coordinates for positioning or orienting elements in a 3D space within a Wordprocessing document.
/// This class provides properties for latitude, longitude, and revolution, enabling precise control over 3D placement and rotation.
/// </summary>
[OpenXmlType(typeof(DXO10W.SphereCoordinates))]
[DataContract]
[XmlRoot("SphereCoordinates", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(LightRig))]
public partial class SphereCoordinates : ModelElement<DXO10W.SphereCoordinates>
{
  /// <summary>
  /// The latitude value, specifying the north-south position in the spherical coordinate system.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.SphereCoordinates.Lattitude))]
  public Int32? Latitude
  {
    get => GetProperty(ref _Latitude, GetBackstageObject()?.Lattitude);
    set => SetProperty(ref _Latitude, value);
  }
  private Int32? _Latitude;

  /// <summary>
  /// The longitude value, specifying the east-west position in the spherical coordinate system.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.SphereCoordinates.Longitude))]
  public Int32? Longitude
  {
    get => GetProperty(ref _Longitude, GetBackstageObject()?.Longitude);
    set => SetProperty(ref _Longitude, value);
  }
  private Int32? _Longitude;

  /// <summary>
  /// The revolution value, specifying the rotation around the sphere's axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.SphereCoordinates.Revolution))]
  public Int32? Revolution
  {
    get => GetProperty(ref _Revolution, GetBackstageObject()?.Revolution);
    set => SetProperty(ref _Revolution, value);
  }
  private Int32? _Revolution;
}