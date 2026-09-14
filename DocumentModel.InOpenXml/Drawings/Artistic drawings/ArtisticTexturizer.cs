namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic texturizer effect, which simulates a textured appearance with adjustable transparency and scaling.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticTexturizer))]
[DataContract]
[XmlRoot("ArtisticTexturizer", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticTexturizer: ArtisticEEffectWithTransparency<DXO10D.ArtisticTexturizer>
{

  /// <summary>
  /// Scaling factor for the texturizer effect, influencing the size and intensity of the texture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticTexturizer.Scaling))]
  public Int32? Scaling
  {
    get => GetProperty<int>(ref _Scaling, GetBackstageObject()?.Scaling);
    set => SetProperty(ref _Scaling, value);
  }
  private Int32? _Scaling;
}