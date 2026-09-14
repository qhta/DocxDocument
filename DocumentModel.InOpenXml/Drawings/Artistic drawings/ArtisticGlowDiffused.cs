namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic diffused glow effect, which simulates a soft glowing appearance with adjustable transparency and intensity.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticGlowDiffused))]
[DataContract]
[XmlRoot("ArtisticGlowDiffused", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticGlowDiffused: ArtisticEEffectWithTransparency<DXO10D.ArtisticGlowDiffused>
{

  /// <summary>
  /// Intensity of the diffused glow effect, influencing the strength of the glow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticGlowDiffused.Intensity))]
  public Int32? Intensity
  {
    get => GetProperty<int>(ref _Intensity, GetBackstageObject()?.Intensity);
    set => SetProperty(ref _Intensity, value);
  }
  private Int32? _Intensity;
}