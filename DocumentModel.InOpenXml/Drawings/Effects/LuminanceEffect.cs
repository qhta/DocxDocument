namespace DocumentModel.Drawings;
/// <summary>
///   Represents a luminance effect, allowing adjustment of brightness and contrast for a drawing element.
/// </summary>
[OpenXmlType(typeof(DXD.LuminanceEffect))]
[DataContract]
[XmlRoot("LuminanceEffect", Namespace = "DocumentModel.Drawings")]
public partial class LuminanceEffect : ModelElement<DXD.LuminanceEffect>
{
  /// <summary>
  ///   Brightness adjustment value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LuminanceEffect.Brightness))]
  public Int32? Brightness
  {
    get => GetProperty(ref _Brightness, GetBackstageElement()?.Brightness);
    set => UpdateField(ref _Brightness, value);
  }
  private Int32? _Brightness;

  /// <summary>
  ///   Contrast adjustment value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LuminanceEffect.Contrast))]
  public Int32? Contrast
  {
    get => GetProperty(ref _Contrast, GetBackstageElement()?.Contrast);
    set => UpdateField(ref _Contrast, value);
  }
  private Int32? _Contrast;
}