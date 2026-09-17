namespace DocumentModel.Drawings;

/// <summary>
///   Represents a pattern fill, including preset pattern type and foreground/background colors.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BackgroundColor</description></item>
/// <item><description>DocumentModel.Drawings.ForegroundColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.PatternFill))]
[DataContract]
[XmlRoot("PatternFill", Namespace = "DocumentModel.Drawings")]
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
public partial class PatternFill: Fill
{
  /// <summary>
  ///  Specifies the OpenXmlElement type for this PatternFill class.
  /// </summary>
  protected override Type OpenXmlElementType => typeof(DXD.PatternFill);

  /// <summary>
  ///   Preset pattern type used for the fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PatternFill.Preset))]
  public PresetPattern? Preset
  {
    get => GetProperty(ref _Preset, GetBackstageObject(), "Preset");
    set => SetProperty(ref _Preset, value);
  }
  private PresetPattern? _Preset;

  /// <summary>
  ///   Foreground color of the pattern.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PatternFill.ForegroundColor))]
  public ForegroundColor? ForegroundColor
  {
    get => GetProperty(ref _ForegroundColor, GetBackstageObject(), "ForegroundColor");
    set => SetProperty(ref _ForegroundColor, value);
  }
  private ForegroundColor? _ForegroundColor;

  /// <summary>
  ///   Background color of the pattern.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PatternFill.BackgroundColor))]
  public BackgroundColor? BackgroundColor
  {
    get => GetProperty(ref _BackgroundColor, GetBackstageObject(), "BackgroundColor");
    set => SetProperty(ref _BackgroundColor, value);
  }
  private BackgroundColor? _BackgroundColor;
}

