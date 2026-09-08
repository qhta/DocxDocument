namespace DocumentModel.Drawings;

/// <summary>
/// Defines the color temperature effect for drawing elements.
/// </summary>
[OpenXmlType(typeof(DXO10D.ColorTemperature))]
[DataContract]
[XmlRoot("ColorTemperature", Namespace = "DocumentModel.Drawings")]
public partial class ColorTemperature: ModelElement<DXO10D.ColorTemperature>, IExtendableElement
{
  /// <summary>
  /// Color temperature value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ColorTemperature.ColorTemperatureValue))]
  public Int32? ColorTemperatureValue
  {
    get => GetValueProperty<int>(ref _ColorTemperatureValue, GetBackstageElement()?.ColorTemperatureValue);
    set => UpdateField(ref _ColorTemperatureValue, value);
  }

  private Int32? _ColorTemperatureValue;

  /// <summary>
  /// List of extensions for the color temperature effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList;
    set => UpdateField(ref _ExtensionList, value);
  }

  private ExtensionList? _ExtensionList;
}