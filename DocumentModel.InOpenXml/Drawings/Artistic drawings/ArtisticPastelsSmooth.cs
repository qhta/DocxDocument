namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic pastels smooth effect, which simulates a smooth pastel drawing style with adjustable transparency and brush size.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticPastelsSmooth))]
[DataContract]
[XmlRoot("ArtisticPastelsSmooth", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticPastelsSmooth: ArtisticEEffectWithTransparency<DXO10D.ArtisticPastelsSmooth>
{

  /// <summary>
  /// Size of the brush used in the pastels smooth effect, influencing the smoothness and coverage of the strokes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticPastelsSmooth.BrushSize))]
  public Int32? BrushSize
  {
    get => GetProperty<int>(ref _BrushSize, GetBackstageObject()?.BrushSize);
    set => SetProperty(ref _BrushSize, value);
  }
  private Int32? _BrushSize;
}