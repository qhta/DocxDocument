namespace DocumentModel.Drawings;
/// <summary>
/// Represents a color using the Hue, Saturation, and Luminance (HSL) color model, with additional color adjustment properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Alpha</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulation</description></item>
/// <item><description>DocumentModel.Drawings.AlphaOffset</description></item>
/// <item><description>DocumentModel.Drawings.Blue</description></item>
/// <item><description>DocumentModel.Drawings.BlueModulation</description></item>
/// <item><description>DocumentModel.Drawings.BlueOffset</description></item>
/// <item><description>DocumentModel.Drawings.Complement</description></item>
/// <item><description>DocumentModel.Drawings.Gamma</description></item>
/// <item><description>DocumentModel.Drawings.Gray</description></item>
/// <item><description>DocumentModel.Drawings.Green</description></item>
/// <item><description>DocumentModel.Drawings.GreenModulation</description></item>
/// <item><description>DocumentModel.Drawings.GreenOffset</description></item>
/// <item><description>DocumentModel.Drawings.Hue</description></item>
/// <item><description>DocumentModel.Drawings.HueModulation</description></item>
/// <item><description>DocumentModel.Drawings.HueOffset</description></item>
/// <item><description>DocumentModel.Drawings.Inverse</description></item>
/// <item><description>DocumentModel.Drawings.InverseGamma</description></item>
/// <item><description>DocumentModel.Drawings.Luminance</description></item>
/// <item><description>DocumentModel.Drawings.LuminanceModulation</description></item>
/// <item><description>DocumentModel.Drawings.LuminanceOffset</description></item>
/// <item><description>DocumentModel.Drawings.Red</description></item>
/// <item><description>DocumentModel.Drawings.RedModulation</description></item>
/// <item><description>DocumentModel.Drawings.RedOffset</description></item>
/// <item><description>DocumentModel.Drawings.Saturation</description></item>
/// <item><description>DocumentModel.Drawings.SaturationModulation</description></item>
/// <item><description>DocumentModel.Drawings.SaturationOffset</description></item>
/// <item><description>DocumentModel.Drawings.Shade</description></item>
/// <item><description>DocumentModel.Drawings.Tint</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.HslColor))]
[DataContract]
[XmlRoot("HslColor", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(AlphaInverse))]
[ChildOf(typeof(BackgroundColor))]
[ChildOf(typeof(BulletColor))]
[ChildOf(typeof(DMD.ChartDrawings.OpenXmlSolidColorFillPropertiesElement))]
[ChildOf(typeof(DMD.ChartsStyle.EffectReference))]
[ChildOf(typeof(DMD.ChartsStyle.FillReference))]
[ChildOf(typeof(DMD.ChartsStyle.FontReference))]
[ChildOf(typeof(DMD.ChartsStyle.LineReference))]
[ChildOf(typeof(ColorReplacement))]
[ChildOf(typeof(ColorType))]
[ChildOf(typeof(ContourColor))]
[ChildOf(typeof(CustomColor))]
[ChildOf(typeof(DMD.Diagrams.ColorType))]
[ChildOf(typeof(DMD.Diagrams.EffectColorList))]
[ChildOf(typeof(DMD.Diagrams.FillColor))]
[ChildOf(typeof(DMD.Diagrams.LineColorList))]
[ChildOf(typeof(DMD.Diagrams.TextEffectColorList))]
[ChildOf(typeof(DMD.Diagrams.TextFillColorList))]
[ChildOf(typeof(DMD.Diagrams.TextLineColorList))]
[ChildOf(typeof(Duotone))]
[ChildOf(typeof(EffectReference))]
[ChildOf(typeof(ExtrusionColor))]
[ChildOf(typeof(FillReference))]
[ChildOf(typeof(FontReference))]
[ChildOf(typeof(ForegroundColor))]
[ChildOf(typeof(Glow))]
[ChildOf(typeof(GradientStop))]
[ChildOf(typeof(Highlight))]
[ChildOf(typeof(InnerShadow))]
[ChildOf(typeof(LineReference))]
[ChildOf(typeof(OuterShadow))]
[ChildOf(typeof(PresetShadow))]
[ChildOf(typeof(SchemeColorDef))]
[ChildOf(typeof(SolidFill))]
[ChildOf(typeof(StyleMatrixReferenceType))]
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
    get => GetProperty<Degrees>(ref _Hue, GetBackstageObject()?.HueValue);
    set => SetProperty(ref _Hue, value);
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
    get => GetProperty<Percentage>(ref _Saturation, GetBackstageObject()?.SatValue);
    set => SetProperty(ref _Saturation, value);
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
    get => GetProperty<Percentage>(ref _Luminance, GetBackstageObject()?.LumValue);
    set => SetProperty(ref _Luminance, value);
  }
  private Percentage? _Luminance;
}
