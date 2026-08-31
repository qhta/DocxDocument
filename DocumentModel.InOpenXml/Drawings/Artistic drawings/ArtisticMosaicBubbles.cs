namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic mosaic bubbles effect, which simulates a mosaic pattern with bubble-like textures and adjustable transparency and pressure.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticMosaicBubbles))]
[DataContract]
[XmlRoot("ArtisticMosaicBubbles", Namespace = "DocumentModel.Drawings")]
public partial class ArtisticMosaicBubbles: ModelElement<DXO10D.ArtisticMosaicBubbles>
{
  /// <summary>
  /// Transparency level of the mosaic bubbles effect.
  /// </summary>
  public Int32? Transparency
  {
    get => _Transparency;
    set => UpdateField(ref _Transparency, value, nameof(Transparency));
  }

  private Int32? _Transparency;

  /// <summary>
  /// Pressure applied in the mosaic bubbles effect, influencing the intensity and appearance of the bubbles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticMosaicBubbles.Pressure))]
  public Int32? Pressure
  {
    get => _Pressure ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Pressure);
    set => UpdateField(ref _Pressure, value, nameof(Pressure));
  }

  private Int32? _Pressure;
}