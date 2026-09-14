namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic glass effect, which simulates a glass-like appearance with adjustable transparency and scaling.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticGlass))]
[DataContract]
[XmlRoot("ArtisticGlass", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticGlass: ArtisticEEffectWithTransparency<DXO10D.ArtisticGlass>
{

  /// <summary>
  /// Scaling factor for the glass effect, influencing the distortion and texture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticGlass.Scaling))]
  public Int32? Scaling
  {
    get => GetProperty<int>(ref _Scaling, GetBackstageObject()?.Scaling);
    set => SetProperty(ref _Scaling, value);
  }
  private Int32? _Scaling;
}