namespace DocumentModel.Drawings;
/// <summary>
/// Represents a blip fill, providing properties for image fill effects in drawing elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Blip</description></item>
/// <item><description>DocumentModel.Drawings.Stretch</description></item>
/// <item><description>DocumentModel.Drawings.Tile</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.BlipFill))]
[DataContract]
[XmlRoot("BlipFill", Namespace = "DocumentModel.Drawings")]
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
[ChildOf(typeof(DMDO.GroupShapeProperties))]
[ChildOf(typeof(DMDO.ShapeProperties))]
[ChildOf(typeof(DMD.Pictures.ShapeProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(ShapeProperties))]
[ChildOf(typeof(TextCharacterPropertiesType))]
[ChildOf(typeof(DMWD.BackgroundFormatting))]
[ChildOf(typeof(DMWD.GroupShapeProperties))]
public partial class BlipFill : Fill<DXD.BlipFill>
{
  /// <summary>
  /// DPI (dots per inch) setting for the blip fill.
  /// </summary>
  public UInt32? Dpi { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
  /// <summary>
  /// Gets or sets a value indicating whether the fill rotates with the shape.
  /// </summary>
  public bool? RotateWithShape { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
  /// <summary>
  /// Blip (image) used for the fill.
  /// </summary>
  public Blip? Blip { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
  /// <summary>
  /// Source rectangle, which defines the portion of the image to use.
  /// </summary>
  public RelativeRectangleType? SourceRectangle { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
  /// <summary>
  /// Tile settings for the blip fill.
  /// </summary>
  public Tile? Tile { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
  /// <summary>
  /// Stretch settings for the blip fill.
  /// </summary>
  public Stretch? Stretch { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
