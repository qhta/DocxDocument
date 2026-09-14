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
[OpenXmlType(typeof(DXD.GradientFill))]
[DataContract]
[XmlRoot("GradientFill", Namespace = "DocumentModel.Drawings")]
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
[ChildOf(typeof(LineProperties))]
[ChildOf(typeof(DMDO.GroupShapeProperties))]
[ChildOf(typeof(DMDO.ShapeProperties))]
[ChildOf(typeof(DMD.Pictures.ShapeProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(ShapeProperties))]
[ChildOf(typeof(TextCharacterPropertiesType))]
[ChildOf(typeof(DMWD.BackgroundFormatting))]
[ChildOf(typeof(DMWD.GroupShapeProperties))]
public partial class GradientFill : Fill<DXD.GradientFill>
{
 /// <summary>
 ///   Tile Flip
 /// </summary>
 public TileFlip? Flip { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
 /// <summary>
 ///   Rotate With Shape
 /// </summary>
 public bool? RotateWithShape { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
 /// <summary>
 ///   Gradient Stop List.
 /// </summary>
 public GradientStopList? GradientStopList { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
 /// <summary>
 /// Relative rectangle coordinates.
 /// </summary>
 public RelativeRectangleType? TileRectangle { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
