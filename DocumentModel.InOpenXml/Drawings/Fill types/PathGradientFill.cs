namespace DocumentModel.Drawings;
/// <summary>
///   Represents a path gradient fill, which uses a gradient that follows a specified path and can be limited to a rectangle.
/// </summary>
[OpenXmlType(typeof(DXD.PathGradientFill))]
[DataContract]
[XmlRoot("PathGradientFill", Namespace = "DocumentModel.Drawings")]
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

public partial class PathGradientFill : Fill<DXD.PathGradientFill>
{
  /// <summary>
  ///   Type of path used for the gradient fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PathGradientFill.Path))]
  public PathShade? Path
  {
    get => GetProperty<PathShade>(ref _Path, GetBackstageObject()?.Path);
    set => SetProperty(ref _Path, value);
  }
  private PathShade? _Path;

  /// <summary>
  ///   Rectangle that limits the area affected by the gradient fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PathGradientFill.FillToRectangle))]
  public FillToRectangle? FillToRectangle
  {
    get => GetProperty(ref _FillToRectangle, (GetBackstageObject() as DXD.PathGradientFill)?.FillToRectangle);
    set => SetProperty(ref _FillToRectangle, value);
  }
  private FillToRectangle? _FillToRectangle;
}