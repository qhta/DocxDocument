namespace DocumentModel.Drawings;
/// <summary>
/// Represents an RGB color using percentage values with optional color transformations.
/// This is the percentage variant of the RGB color model used in Office Open XML DrawingML, 
/// allowing colors to be specified as percentage values for red, green, and blue components (0-100%)
/// with optional modifications like tint, shade, alpha transparency, and hue/saturation/luminance adjustments.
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
[OpenXmlType(typeof(DXD.RgbColorModelPercentage))]
[DataContract]
[XmlRoot("RgbColorModelPercentage", Namespace = "DocumentModel.Drawings")]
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
public partial class RgbColorModelPercentage : DrawingsColorBase<DXD.RgbColorModelPercentage>, ISchemeBaseColor, IDrawingColor
{

  /// <summary>
  /// Red component as a percentage value.
  /// </summary>
  /// <remarks>
  /// Specifies the amount of red in the color where 0 is no red and 100% is maximum red.
  /// This is equivalent to RGB values 0-255, but expressed as a percentage for easier calculations.
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RgbColorModelPercentage.RedPortion))]
  public Percentage? Red
  {
    get => GetProperty<Percentage>(ref _RedPercentage, GetBackstageObject()?.RedPortion);
    set => SetProperty(ref _RedPercentage, value);
  }
  private Percentage? _RedPercentage;

  /// <summary>
  /// Green component as a percentage value.
  /// </summary>
  /// <remarks>
  /// Specifies the amount of green in the color where 0 is no green and 100%0 is maximum green.
  /// This is equivalent to RGB values 0-255, but expressed as a percentage for easier calculations.
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RgbColorModelPercentage.GreenPortion))]
  public Percentage? Green
  {
    get => GetProperty<Percentage>(ref _GreenPercentage, GetBackstageObject()?.GreenPortion);
    set => SetProperty(ref _GreenPercentage, value);
  }
  private Percentage? _GreenPercentage;

  /// <summary>
  /// Blue component as a percentage value.
  /// </summary>
  /// <remarks>
  /// Specifies the amount of blue in the color where 0 is no blue and 100% is maximum blue.
  /// This is equivalent to RGB values 0-255, but expressed as a percentage for easier calculations.
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RgbColorModelPercentage.BluePortion))]
  public Percentage? Blue
  {
    get => GetProperty<Percentage>(ref _BluePercentage, GetBackstageObject()?.BluePortion);
    set => SetProperty(ref _BluePercentage, value);
  }
  private Percentage? _BluePercentage;

  /// <summary>
  /// Gets or sets the red component of the color as a double value between 0 and 1.
  /// </summary>
  public override double RedFactor
  {
    get => _RedPercentage?.AsDouble() ?? 0;
    set => Red = new Percentage(value);
  }

  /// <summary>
  /// Gets or sets the green component of the color as a double value between 0 and 1.
  /// </summary>
  public override double GreenFactor
  {
    get => _GreenPercentage?.AsDouble() ?? 0;
    set => Green = new Percentage(value);
  }

  /// <summary>
  /// Gets or sets the blue component of the color as a double value between 0 and 1.
  /// </summary>
  public override double BlueFactor
  {
    get => _BluePercentage?.AsDouble() ?? 0;
    set => Blue = new Percentage(value);
  }
}
