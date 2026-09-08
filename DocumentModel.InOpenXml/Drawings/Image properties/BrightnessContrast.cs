namespace DocumentModel.Drawings;

/// <summary>
/// Represents brightness and contrast adjustment settings for a drawing element.
/// </summary>
[OpenXmlType(typeof(DXO10D.BrightnessContrast))]
[DataContract]
[XmlRoot("BrightnessContrast", Namespace = "DocumentModel.Drawings")]
public partial class BrightnessContrast: ModelElement<DXO10D.BrightnessContrast>, IExtendableElement
{
  /// <summary>
  /// Brightness adjustment value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BrightnessContrast.Bright))]
  public Int32? Bright
  {
    get => GetValueProperty<int>(ref _Bright, GetBackstageElement()?.Bright);
    set => UpdateField(ref _Bright, value);
  }

  private Int32? _Bright;

  /// <summary>
  /// Contrast adjustment value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BrightnessContrast.Contrast))]
  public Int32? Contrast
  {
    get => GetValueProperty<int>(ref _Contrast, GetBackstageElement()?.Contrast);
    set => UpdateField(ref _Contrast, value);
  }

  private Int32? _Contrast;

  /// <summary>
  /// List of extensions for additional brightness and contrast settings.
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