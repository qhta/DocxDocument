namespace DocumentModel.Drawings;
/// <summary>
/// Represents a color using a predefined color name with optional transformations.
/// This class allows colors to be 
/// specified by name (e.g., "Red", "Blue", "AliceBlue") from a standard palette, with optional 
/// modifications like tint, shade, alpha transparency, and hue/saturation/luminance adjustments.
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
[OpenXmlType(typeof(DXD.PresetColor))]
[DataContract]
[XmlRoot("PresetColor", Namespace = "DocumentModel.Drawings")]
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
public partial class PresetColor : DrawingsColorBase<DXD.PresetColor>, ISchemeBaseColor, IDrawingColor
{

  /// <summary>
  /// Gets or sets the preset color name that defines the base color.
  /// </summary>
  /// <remarks>
  /// <para>
  /// The preset color names are defined by the Office Open XML standard and include:
  /// <list type="bullet">
  /// <item><description><b>Basic colors:</b> Black, White, Red, Green, Blue, Yellow, Cyan, Magenta</description></item>
  /// <item><description><b>Extended colors:</b> Named colors from the X11/Web color palette (e.g., AliceBlue, Coral, DarkGoldenrod)</description></item>
  /// <item><description><b>System colors:</b> Colors that may reference system theme colors on some platforms</description></item>
  /// </list>
  /// </para>
  /// <para>
  /// Each preset color name maps to a specific RGB value as defined by the Office Open XML specification.
  /// These mappings ensure consistent color rendering across different applications and platforms.
  /// </para>
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetColor.Val))]
  public PresetColors? Index
  {
    get => GetProperty(ref _index, GetBackstageObject()?.Val);
    set => SetProperty(ref _index, value);
  }
  private PresetColors? _index;
}
