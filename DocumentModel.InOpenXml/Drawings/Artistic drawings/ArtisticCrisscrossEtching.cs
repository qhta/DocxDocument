namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic crisscross etching effect, which simulates a textured etching with adjustable transparency and pressure.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticCrisscrossEtching))]
[DataContract]
[XmlRoot("ArtisticCrisscrossEtching", Namespace = "DocumentModel.Drawings")]
public partial class ArtisticCrisscrossEtching: ModelElement<DXO10D.ArtisticCrisscrossEtching>
{
  /// <summary>
  /// Transparency level of the crisscross etching effect.
  /// </summary>
  public Int32? Transparency
  {
    get => _Transparency;
    set => UpdateField(ref _Transparency, value, nameof(Transparency));
  }

  private Int32? _Transparency;

  /// <summary>
  /// Pressure applied in the crisscross etching effect, influencing the intensity of the etched lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticCrisscrossEtching.Pressure))]
  public Int32? Pressure
  {
    get => _Pressure ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Pressure);
    set => UpdateField(ref _Pressure, value, nameof(Pressure));
  }

  private Int32? _Pressure;
}