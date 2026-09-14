namespace DocumentModel.Drawings;

/// <summary>
/// Represents brightness and contrast adjustment settings for a drawing element.
/// </summary>
[OpenXmlType(typeof(DXO10D.BrightnessContrast))]
[DataContract]
[XmlRoot("BrightnessContrast", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class BrightnessContrast: ModelElement<DXO10D.BrightnessContrast>
{
  /// <summary>
  /// Brightness adjustment value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BrightnessContrast.Bright))]
  public Int32? Bright
  {
    get => GetProperty<int>(ref _Bright, GetBackstageObject()?.Bright);
    set => SetProperty(ref _Bright, value);
  }
  private Int32? _Bright;

  /// <summary>
  /// Contrast adjustment value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BrightnessContrast.Contrast))]
  public Int32? Contrast
  {
    get => GetProperty<int>(ref _Contrast, GetBackstageObject()?.Contrast);
    set => SetProperty(ref _Contrast, value);
  }
  private Int32? _Contrast;

}