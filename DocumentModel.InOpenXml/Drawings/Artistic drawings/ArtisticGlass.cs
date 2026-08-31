namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic glass effect, which simulates a glass-like appearance with adjustable transparency and scaling.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticGlass))]
[DataContract]
[XmlRoot("ArtisticGlass", Namespace = "DocumentModel.Drawings")]
public partial class ArtisticGlass: ModelElement<DXO10D.ArtisticGlass>
{
  /// <summary>
  /// Transparency level of the glass effect.
  /// </summary>
  public Int32? Transparency
  {
    get => _Transparency;
    set => UpdateField(ref _Transparency, value, nameof(Transparency));
  }

  private Int32? _Transparency;

  /// <summary>
  /// Scaling factor for the glass effect, influencing the distortion and texture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticGlass.Scaling))]
  public Int32? Scaling
  {
    get => _Scaling ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Scaling);
    set => UpdateField(ref _Scaling, value, nameof(Scaling));
  }

  private Int32? _Scaling;
}