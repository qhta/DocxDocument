namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic crisscross etching effect, which simulates a textured etching with adjustable transparency and pressure.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticCrisscrossEtching))]
[DataContract]
[XmlRoot("ArtisticCrisscrossEtching", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticCrisscrossEtching: ArtisticEEffectWithTransparency<DXO10D.ArtisticCrisscrossEtching>
{

  /// <summary>
  /// Pressure applied in the crisscross etching effect, influencing the intensity of the etched lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticCrisscrossEtching.Pressure))]
  public Int32? Pressure
  {
    get => GetProperty<int>(ref _Pressure, GetBackstageObject()?.Pressure);
    set => SetProperty(ref _Pressure, value);
  }
  private Int32? _Pressure;
}