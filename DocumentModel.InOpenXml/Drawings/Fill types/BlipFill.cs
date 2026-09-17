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
public partial class BlipFill : ModelElement<DXD.BlipFill>
{
  /// <summary>
  /// DPI (dots per inch) setting for the blip fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BlipFill.Dpi))]
  public UInt32? Dpi
  {
    get => GetProperty(ref _Dpi, GetBackstageObject(), "Dpi");
    set => SetProperty(ref _Dpi, value);
  }
  private UInt32? _Dpi;

  /// <summary>
  /// Gets or sets a value indicating whether the fill rotates with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BlipFill.RotateWithShape))] 
  public bool? RotateWithShape
  {
    get => GetProperty(ref _RotateWithShape, GetBackstageObject(), "RotateWithShape");
    set => SetProperty(ref _RotateWithShape, value);
  }
  private bool? _RotateWithShape;

  /// <summary>
  /// Blip (image) used for the fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BlipFill.Blip))]
  public Blip? Blip
  {
    get => GetProperty(ref _Blip, GetBackstageObject(), "Blip");
    set => SetProperty(ref _Blip, value);
  }
  private Blip? _Blip;

  /// <summary>
  /// Source rectangle, which defines the portion of the image to use.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BlipFill.SourceRectangle))]
  public SourceRectangle? SourceRectangle
  {
    get => GetProperty(ref _SourceRectangle, GetBackstageObject(), "SourceRectangle");
    set => SetProperty(ref _SourceRectangle, value);
  }
  private SourceRectangle? _SourceRectangle;

  /// <summary>
  /// Tile settings for the blip fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Tile))]
  public Tile? Tile
  {
    get => GetElement(ref _Tile, GetBackstageObject(), typeof(DXD.Tile));
    set => SetProperty(ref _Tile, value);
  }
  private Tile? _Tile;

  /// <summary>
  /// Stretch settings for the blip fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Stretch))]
  public Stretch? Stretch 
  {
    get => GetElement(ref _Stretch, GetBackstageObject(), typeof(DXD.Stretch));
    set => SetProperty(ref _Stretch, value);
  }
  private Stretch? _Stretch;
}
