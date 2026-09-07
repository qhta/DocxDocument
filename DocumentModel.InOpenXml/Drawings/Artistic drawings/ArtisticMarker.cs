namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic marker effect, which simulates a marker drawing style with adjustable transparency and size.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticMarker))]
[DataContract]
[XmlRoot("ArtisticMarker", Namespace = "DocumentModel.Drawings")]
public partial class ArtisticMarker: ArtisticEEffectWithTransparency<DXO10D.ArtisticMarker>
{

  /// <summary>
  /// Size of the marker used in the effect, influencing the thickness of the strokes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticMarker.Size))]
  public Int32? Size
  {
    get => GetValueProperty<int>(ref _Size, GetBackstageElement()?.Size);
    set => UpdateField(ref _Size, value);
  }

  private Int32? _Size;
}