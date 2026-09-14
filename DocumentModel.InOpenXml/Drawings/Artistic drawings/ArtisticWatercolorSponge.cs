namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic watercolor sponge effect, which simulates a watercolor texture with adjustable transparency and brush size.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticWatercolorSponge))]
[DataContract]
[XmlRoot("ArtisticWatercolorSponge", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticWatercolorSponge: ArtisticEEffectWithTransparency<DXO10D.ArtisticWatercolorSponge>
{

  /// <summary>
  /// Size of the brush used in the watercolor sponge effect, influencing the coverage and texture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticWatercolorSponge.BrushSize))]
  public Int32? BrushSize
  {
    get => GetProperty<int>(ref _BrushSize, GetBackstageObject()?.BrushSize);
    set => SetProperty(ref _BrushSize, value);
  }
  private Int32? _BrushSize;
}