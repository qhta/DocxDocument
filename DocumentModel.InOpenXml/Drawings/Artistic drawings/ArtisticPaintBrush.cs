namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic paint brush effect, which simulates a paint brush style with adjustable transparency and brush size.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticPaintBrush))]
[DataContract]
[XmlRoot("ArtisticPaintBrush", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticPaintBrush: ArtisticEEffectWithTransparency<DXO10D.ArtisticPaintBrush>
{

  /// <summary>
  /// Size of the brush used in the paint brush effect, influencing the thickness and coverage of the strokes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticPaintBrush.BrushSize))]
  public Int32? BrushSize
  {
    get => GetProperty<int>(ref _BrushSize, GetBackstageObject()?.BrushSize);
    set => SetProperty(ref _BrushSize, value);
  }
  private Int32? _BrushSize;
}