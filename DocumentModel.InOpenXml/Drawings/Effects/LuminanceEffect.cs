namespace DocumentModel.Drawings;
/// <summary>
///   Represents a luminance effect, allowing adjustment of brightness and contrast for a drawing element.
/// </summary>
[OpenXmlType(typeof(DXD.LuminanceEffect))]
[DataContract]
[XmlRoot("LuminanceEffect", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class LuminanceEffect : ModelElement<DXD.LuminanceEffect>
{
  /// <summary>
  ///   Brightness adjustment value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LuminanceEffect.Brightness))]
  public Int32? Brightness
  {
    get => GetProperty(ref _Brightness, GetBackstageObject()?.Brightness);
    set => SetProperty(ref _Brightness, value);
  }
  private Int32? _Brightness;

  /// <summary>
  ///   Contrast adjustment value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LuminanceEffect.Contrast))]
  public Int32? Contrast
  {
    get => GetProperty(ref _Contrast, GetBackstageObject()?.Contrast);
    set => SetProperty(ref _Contrast, value);
  }
  private Int32? _Contrast;
}