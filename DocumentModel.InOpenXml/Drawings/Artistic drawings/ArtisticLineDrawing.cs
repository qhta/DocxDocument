namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic line drawing effect, which simulates a hand-drawn line style with adjustable transparency and pencil size.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticLineDrawing))]
[DataContract]
[XmlRoot("ArtisticLineDrawing", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticLineDrawing: ArtisticEEffectWithTransparency<DXO10D.ArtisticLineDrawing>
{

  /// <summary>
  /// Size of the pencil used in the line drawing effect, influencing the thickness of the lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticLineDrawing.PencilSize))]
  public Int32? PencilSize
  {
    get => GetProperty<int>(ref _PencilSize, GetBackstageObject()?.PencilSize);
    set => SetProperty(ref _PencilSize, value);
  }
  private Int32? _PencilSize;
}