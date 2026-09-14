namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic chalk sketch effect, which simulates a chalk drawing with adjustable transparency and pressure.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticChalkSketch))]
[DataContract]
[XmlRoot("ArtisticChalkSketch", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticChalkSketch: ArtisticEEffectWithTransparency<DXO10D.ArtisticChalkSketch>
{

  /// <summary>
  /// Pressure applied in the chalk sketch effect, influencing the intensity of the strokes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticChalkSketch.Pressure))]
  public Int32? Pressure
  {
    get => GetProperty<int>(ref _Pressure, GetBackstageObject()?.Pressure);
    set => SetProperty(ref _Pressure, value);
  }
  private Int32? _Pressure;
}