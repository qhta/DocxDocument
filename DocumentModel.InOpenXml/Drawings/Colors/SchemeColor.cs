namespace DocumentModel.Drawings;

/// <summary>
/// Represents a color that references a theme color scheme with optional transformations.
/// This class enables dynamic color theming in Word documents by referencing colors from the 
/// document's theme (e.g., Accent1, Dark1, Light2) rather than using fixed RGB values.
/// When the document theme changes, scheme colors automatically update to match the new theme.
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
[OpenXmlType(typeof(DXD.SchemeColor))]
[DataContract]
[XmlRoot("SchemeColor", Namespace = "DocumentModel.Drawings")]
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
[ChildOf(typeof(SolidFill))]
[ChildOf(typeof(StyleMatrixReferenceType))]
public partial class SchemeColor: DrawingsColorBase<DXD.SchemeColor>, IDrawingColor
{

  /// <summary>
  /// Gets or sets the scheme color identifier that references a specific color role in the document theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.SchemeColor.Val))]
  public SchemeColors? Index
  {
    get => GetProperty(ref _index, GetBackstageObject()?.Val); 
    set => SetProperty(ref _index, value);
  }
  private SchemeColors? _index;

  /// <summary>
  /// Gets or sets the last known RGB color value for the scheme color.
  /// </summary>
  public HexColor? LastColor 
  { 
    get => _LastColor ??= GetColorScheme(); 
    set => SetProperty(ref _LastColor, value);
  }
  private HexColor? _LastColor;

  /// <summary>
  /// Gets the actual RGB color value for the scheme color based on the current document theme.
  /// </summary>
  /// <returns></returns>
  private HexColor? GetColorScheme()
  {
    DMD.ColorType? colorScheme = null;
    if (this.Index is not null)
      colorScheme = (this as ModelElement)?.ParentDocument?.Theme?.ThemeElements?.ColorScheme?.GetColor(this.Index.Value);
    return (colorScheme as IColor)?.ARGB ^ 0xFF000000;

  }
}
