namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic cutout effect, which simulates a cutout style with adjustable transparency and number of shades.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticCutout))]
[DataContract]
[XmlRoot("ArtisticCutout", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticCutout: ArtisticEEffectWithTransparency<DXO10D.ArtisticCutout>
{

  /// <summary>
  /// Number of shades used in the cutout effect, influencing the visual depth and contrast.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticCutout.NumberOfShades))]
  public Int32? NumberOfShades
  {
    get => GetProperty<int>(ref _NumberOfShades, GetBackstageObject()?.NumberOfShades);
    set => SetProperty(ref _NumberOfShades, value);
  }
  private Int32? _NumberOfShades;
}