namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic pencil sketch effect, which simulates a pencil sketch style with adjustable transparency and pressure.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticPencilSketch))]
[DataContract]
[XmlRoot("ArtisticPencilSketch", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticPencilSketch: ArtisticEEffectWithTransparency<DXO10D.ArtisticPencilSketch>
{

  /// <summary>
  /// Pressure applied in the pencil sketch effect, influencing the intensity and darkness of the strokes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticPencilSketch.Pressure))]
  public Int32? Pressure
  {
    get => GetProperty<int>(ref _Pressure, GetBackstageObject()?.Pressure);
    set => SetProperty(ref _Pressure, value);
  }
  private Int32? _Pressure;
}