namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic paint brush effect, which simulates a paint brush style with adjustable transparency and brush size.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticPaintBrush))]
[DataContract]
[XmlRoot("ArtisticPaintBrush", Namespace = "DocumentModel.Drawings")]
public partial class ArtisticPaintBrush: ModelElement<DXO10D.ArtisticPaintBrush>
{
  /// <summary>
  /// Transparency level of the paint brush effect.
  /// </summary>
  public Int32? Transparency
  {
    get => _Transparency;
    set => UpdateField(ref _Transparency, value, nameof(Transparency));
  }

  private Int32? _Transparency;

  /// <summary>
  /// Size of the brush used in the paint brush effect, influencing the thickness and coverage of the strokes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticPaintBrush.BrushSize))]
  public Int32? BrushSize
  {
    get => _BrushSize ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.BrushSize);
    set => UpdateField(ref _BrushSize, value, nameof(BrushSize));
  }

  private Int32? _BrushSize;
}