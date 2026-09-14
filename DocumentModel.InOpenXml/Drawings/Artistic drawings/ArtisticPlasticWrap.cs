namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic plastic wrap effect, which simulates a plastic-wrapped appearance with adjustable transparency and smoothness.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticPlasticWrap))]
[DataContract]
[XmlRoot("ArtisticPlasticWrap", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticPlasticWrap: ArtisticEEffectWithTransparency<DXO10D.ArtisticPlasticWrap>
{

  /// <summary>
  /// Smoothness of the plastic wrap effect, influencing the softness and clarity of the simulated plastic texture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticPlasticWrap.Smoothness))]
  public Int32? Smoothness
  {
    get => GetProperty<int>(ref _Smoothness, GetBackstageObject()?.Smoothness);
    set => SetProperty(ref _Smoothness, value);
  }
  private Int32? _Smoothness;
}