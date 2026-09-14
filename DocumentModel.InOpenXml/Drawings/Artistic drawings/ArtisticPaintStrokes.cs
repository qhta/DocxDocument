namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic paint strokes effect, which simulates painted strokes with adjustable transparency and intensity.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticPaintStrokes))]
[DataContract]
[XmlRoot("ArtisticPaintStrokes", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticPaintStrokes: ArtisticEEffectWithTransparency<DXO10D.ArtisticPaintStrokes>
{

  /// <summary>
  /// Intensity of the paint strokes effect, influencing the strength and visibility of the strokes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticPaintStrokes.Intensity))]
  public Int32? Intensity
  {
    get => GetProperty<int>(ref _Intensity, GetBackstageObject()?.Intensity);
    set => SetProperty(ref _Intensity, value);
  }
  private Int32? _Intensity;
}