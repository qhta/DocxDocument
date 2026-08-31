namespace DocumentModel.Drawings;
/// <summary>
/// Represents a color using the Hue, Saturation, and Luminance (HSL) color model, with additional color adjustment properties.
/// </summary>
[OpenXmlType(typeof(DXD.HslColor))]
[DataContract]
[XmlRoot("HslColor", Namespace = "DocumentModel.Drawings")]
public partial class HslColor : DrawingsColorBase<DXD.HslColor>, ISchemeBaseColor, IDrawingColor
{

  /// <summary>
  /// Hue component as a degrees value.
  /// </summary>
  /// <remarks>
  /// Specifies the hue angle in degrees (0-360), in the precision of 1/60000th of a degree.
  /// Hue represents the color's position on the color wheel: 0=red, 60=yellow, 120=green, 180=cyan, 240=blue, 300=magenta.
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HslColor.HueValue))]
  public Degrees? Hue
  {
    get => _Hue ??= (Degrees?)GetProperty<Degrees?>(GetBackstageElement()?.HueValue);
    set => UpdateField(ref _Hue, value, nameof(Hue));
  }
  private Degrees? _Hue;

  /// <summary>
  /// Absolute saturation value in the HSL color space.
  /// </summary>
  /// <remarks>
  /// Specifies the color saturation in the precision of 1/1000 percent, where 0 is grayscale and 100% is fully saturated.
  /// Saturation determines the intensity or vividness of the color.
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HslColor.SatValue))]
  public Percentage? Saturation
  {
    get => _Saturation ??= (Percentage?)GetProperty<Percentage?>(GetBackstageElement()?.SatValue);
    set => UpdateField(ref _Saturation, value, nameof(Saturation));
  }
  private Percentage? _Saturation;

  /// <summary>
  /// Absolute luminance value in the HSL color space.
  /// </summary>
  /// <remarks>
  /// Specifies the brightness in the precision of 1/1000 percent, where 0 is black, 50% is the color at normal brightness (50%), 
  /// and 100% is white. Luminance determines how light or dark the color appears.
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HslColor.LumValue))]
  public Percentage? Luminance
  {
    get => _Luminance ??= (Percentage?)GetProperty<Percentage?>(GetBackstageElement()?.LumValue);
    set => UpdateField(ref _Luminance, value, nameof(Luminance));
  }
  private Percentage? _Luminance;

}
