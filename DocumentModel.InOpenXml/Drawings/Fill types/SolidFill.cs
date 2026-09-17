namespace DocumentModel.Drawings;
/// <summary>
///   Specifies a solid color fill. The shape is filled entirely with the specified color. 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HslColor</description></item>
/// <item><description>DocumentModel.Drawings.PresetColor</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelHex</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelPercentage</description></item>
/// <item><description>DocumentModel.Drawings.SchemeColor</description></item>
/// <item><description>DocumentModel.Drawings.SystemColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.SolidFill))]
[DataContract]
[XmlRoot("SolidFill", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.GroupShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawing.ShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawings.ShapeProperties))]
[ChildOf(typeof(DMD.Charts.ChartShapeProperties))]
[ChildOf(typeof(DMD.Charts.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.TextCharacterPropertiesType))]
[ChildOf(typeof(DefaultRunProperties))]
[ChildOf(typeof(DMD.Diagrams.Background))]
[ChildOf(typeof(DMD.Diagrams.ShapeProperties))]
[ChildOf(typeof(EndParagraphRunProperties))]
[ChildOf(typeof(FillOverlay))]
[ChildOf(typeof(FillStyleList))]
[ChildOf(typeof(HiddenLineProperties))]
[ChildOf(typeof(Outline))]
[ChildOf(typeof(DMDO.GroupShapeProperties))]
[ChildOf(typeof(DMDO.ShapeProperties))]
[ChildOf(typeof(DMD.Pictures.ShapeProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(ShapeProperties))]
[ChildOf(typeof(TextCharacterPropertiesType))]
[ChildOf(typeof(DMWD.BackgroundFormatting))]
[ChildOf(typeof(DMWD.GroupShapeProperties))]
public partial class SolidFill : Fill
{
  /// <summary>
  ///  Specifies the OpenXmlElement type for the SolidFill class, which is DXD.SolidFill.
  /// </summary>
  protected override Type OpenXmlElementType => typeof(DXD.SolidFill);

  /// <summary>
  ///   RGB Color Model - Percentage Variant.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.HslColor))]
  [OpenXmlElement(typeof(DXD.PresetColor))]
  [OpenXmlElement(typeof(DXD.RgbColorModelHex))]
  [OpenXmlElement(typeof(DXD.RgbColorModelPercentage))]
  [OpenXmlElement(typeof(DXD.SchemeColor))]
  [OpenXmlElement(typeof(DXD.SystemColor))]
  public Color? Color
  {
    get => GetElement(ref _color, GetBackstageObject(), 
      typeof(DXD.HslColor),typeof(DXD.PresetColor),typeof(DXD.RgbColorModelHex),typeof(DXD.RgbColorModelPercentage),typeof(DXD.SchemeColor),typeof(DXD.SystemColor));
    set => SetProperty(ref _color, value);
  }
  private Color? _color;

  ///// <summary>
  ///// Gets or sets the effective color value of the scheme color.
  ///// <para>
  ///// Gets the color value of the scheme color definition by checking each color type in a specific order and returning the first non-null color value found.
  ///// The order of checking is as follows: RGB Color Model - Percentage Variant, RGB Color Model - Hex Variant,
  ///// Hue, Saturation, Luminance Color Model, System Color, SchemeColor, and finally Preset Color.
  ///// This method allows for retrieving the effective color value of the scheme color definition based on the defined color types.
  ///// </para>
  ///// <para>
  ///// Sets the color value of the scheme color definition by determining the type of the provided color value and assigning it to the corresponding color property.
  ///// The method checks the type of the input color value and updates the appropriate color property
  ///// (RGB Color Model - Percentage Variant, RGB Color Model - Hex Variant, Hue, Saturation, Luminance Color Model, System Color, SchemeColor, or Preset Color)
  ///// based on the type of the input color. This allows for setting the color value of the scheme color definition
  ///// using a single property while internally managing multiple color types.
  ///// </para>
  ///// </summary>
  //public IColor? Color
  //{
  //  get => Color;
  //}

}
