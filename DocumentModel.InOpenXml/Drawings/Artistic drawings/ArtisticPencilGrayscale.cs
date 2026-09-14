namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic pencil grayscale effect, which simulates a pencil sketch in grayscale with adjustable transparency and brush size.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticPencilGrayscale))]
[DataContract]
[XmlRoot("ArtisticPencilGrayscale", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticPencilGrayscale: ArtisticEEffectWithTransparency<DXO10D.ArtisticPencilGrayscale>
{

  /// <summary>
  /// Size of the brush used in the pencil grayscale effect, influencing the thickness and coverage of the strokes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticPencilGrayscale.BrushSize))]
  public Int32? BrushSize
  {
    get => GetProperty<int>(ref _BrushSize, GetBackstageObject()?.BrushSize);
    set => SetProperty(ref _BrushSize, value);
  }
  private Int32? _BrushSize;
}