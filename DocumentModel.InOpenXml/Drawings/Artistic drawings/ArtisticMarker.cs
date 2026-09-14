namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic marker effect, which simulates a marker drawing style with adjustable transparency and size.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticMarker))]
[DataContract]
[XmlRoot("ArtisticMarker", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticMarker: ArtisticEEffectWithTransparency<DXO10D.ArtisticMarker>
{

  /// <summary>
  /// Size of the marker used in the effect, influencing the thickness of the strokes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticMarker.Size))]
  public Int32? Size
  {
    get => GetProperty<int>(ref _Size, GetBackstageObject()?.Size);
    set => SetProperty(ref _Size, value);
  }
  private Int32? _Size;
}