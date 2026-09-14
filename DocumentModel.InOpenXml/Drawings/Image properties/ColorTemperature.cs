namespace DocumentModel.Drawings;

/// <summary>
/// Defines the color temperature effect for drawing elements.
/// </summary>
[OpenXmlType(typeof(DXO10D.ColorTemperature))]
[DataContract]
[XmlRoot("ColorTemperature", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ColorTemperature: ModelElement<DXO10D.ColorTemperature>
{
  /// <summary>
  /// Color temperature value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ColorTemperature.ColorTemperatureValue))]
  public Int32? ColorTemperatureValue
  {
    get => GetProperty<int>(ref _ColorTemperatureValue, GetBackstageObject()?.ColorTemperatureValue);
    set => SetProperty(ref _ColorTemperatureValue, value);
  }
  private Int32? _ColorTemperatureValue;

}