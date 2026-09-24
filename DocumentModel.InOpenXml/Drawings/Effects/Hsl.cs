namespace DocumentModel.Drawings;
/// <summary>
///   Represents a hue, saturation, and luminance (HSL) effect for color adjustment.
/// </summary>
[OpenXmlType(typeof(DXD.Hsl))]
[DataContract]
[XmlRoot("Hsl", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class Hsl : ModelElement<DXD.Hsl>
{
  /// <summary>
  ///   Hue component of the color.
  /// </summary>
  public Int32? Hue
  {
    get => GetProperty(ref _Hue);
    set => SetProperty(ref _Hue, value);
  }
  private Int32? _Hue;
  /// <summary>
  ///   Saturation component of the color.
  /// </summary>
  public Int32? Saturation
  {
    get => GetProperty(ref _Saturation);
    set => SetProperty(ref _Saturation, value);
  }
  private Int32? _Saturation;
  /// <summary>
  ///   Luminance component of the color.
  /// </summary>
  public Int32? Luminance
  {
    get => GetProperty(ref _Luminance);
    set => SetProperty(ref _Luminance, value);
  }
  private Int32? _Luminance;
}