namespace DocumentModel.Drawings;
/// <summary>
///   Defines the GradientFill class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.GradientStopList</description></item>
/// </list>
/// </remarks>
[DataContract]
[OpenXmlType(typeof(DXD.GradientFill))]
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
public partial class GradientFill : Fill
{
  /// <summary>
  ///  Specifies the OpenXmlElementTypes for the GradientFill class.
  /// </summary>
  protected override Type OpenXmlElementType => typeof(DXD.GradientFill);

  /// <summary>
  ///   Tile Flip
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GradientFill.Flip))]
  public TileFlip? Flip
  {
    get => GetProperty(ref _Flip, GetBackstageObject(), "Flip");
    set => SetProperty(ref _Flip, value);
  }
  private TileFlip? _Flip;

  /// <summary>
  ///   Rotate With Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GradientFill.RotateWithShape))]
  public bool? RotateWithShape
  {
    get => GetProperty(ref _RotateWithShape, GetBackstageObject(), "RotateWithShape");
    set => SetProperty(ref _RotateWithShape, value);
  }
  private bool? _RotateWithShape;

  /// <summary>
  ///   Gradient Stop List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GradientFill.GradientStopList))]
  public GradientStopList? GradientStopList
  {
    get => GetProperty(ref _GradientStopList, GetBackstageObject(), "GradientStopList");
    set => SetProperty(ref _GradientStopList, value);
  }
  private GradientStopList? _GradientStopList;

  /// <summary>
  /// Relative rectangle coordinates.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TileRectangle))]
  public TileRectangle? TileRectangle
  {
    get => GetElement(ref _TileRectangle, GetBackstageObject(), typeof(DXD.TileRectangle));
    set => SetProperty(ref _TileRectangle, value);
  }
  private TileRectangle? _TileRectangle;

  /// <summary>
  ///  Specifies the linear gradient fill properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LinearGradientFill))]
  public LinearGradient? LinearGradient
  {
    get => GetElement(ref _LinearGradient, GetBackstageObject(), typeof(DXD.LinearGradientFill));
    set => SetProperty(ref _LinearGradient, value);
  }
  private LinearGradient? _LinearGradient;

  /// <summary>
  ///  Specifies the path gradient fill properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PathGradientFill))]
  public PathGradient? PathGradient
  {
    get => GetElement(ref _PathGradient, GetBackstageObject(), typeof(DXD.PathGradientFill));
    set => SetProperty(ref _PathGradient, value);
  }
  private PathGradient? _PathGradient;
}

