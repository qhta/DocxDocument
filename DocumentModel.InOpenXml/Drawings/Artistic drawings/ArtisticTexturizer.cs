namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic texturizer effect, which simulates a textured appearance with adjustable transparency and scaling.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticTexturizer))]
[DataContract]
[XmlRoot("ArtisticTexturizer", Namespace = "DocumentModel.Drawings")]
public partial class ArtisticTexturizer: ArtisticEEffectWithTransparency<DXO10D.ArtisticTexturizer>
{

  /// <summary>
  /// Scaling factor for the texturizer effect, influencing the size and intensity of the texture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticTexturizer.Scaling))]
  public Int32? Scaling
  {
    get => GetValueProperty<int>(ref _Scaling, GetBackstageElement()?.Scaling);
    set => UpdateField(ref _Scaling, value);
  }

  private Int32? _Scaling;
}