namespace DocumentModel.Drawings;

/// <summary>
///   Represents custom geometry for a shape, including adjustment values, guides, handles, connection sites, text rectangle, and paths.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.AdjustHandleList</description></item>
/// <item><description>DocumentModel.Drawings.AdjustValueList</description></item>
/// <item><description>DocumentModel.Drawings.PathList</description></item>
/// <item><description>DocumentModel.Drawings.Rectangle</description></item>
/// <item><description>DocumentModel.Drawings.ShapeGuideList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.CustomGeometry))]
[DataContract]
[XmlRoot("CustomGeometry", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.ShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawings.ShapeProperties))]
[ChildOf(typeof(DMD.Charts.ChartShapeProperties))]
[ChildOf(typeof(DMD.Charts.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.ShapeProperties))]
[ChildOf(typeof(DMD.Diagrams.ShapeProperties))]
[ChildOf(typeof(LineSketchStyleProperties))]
[ChildOf(typeof(DMDO.ShapeProperties))]
[ChildOf(typeof(DMD.Pictures.ShapeProperties))]
[ChildOf(typeof(ShapeProperties))]
public partial class CustomGeometry: ModelElement<DXD.CustomGeometry>
{
  /// <summary>
  ///   List of adjustment values for the custom geometry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.CustomGeometry.AdjustValueList))]
  public AdjustValueList? AdjustValueList
  {
    get => GetProperty<AdjustValueList>(ref _AdjustValueList, GetBackstageObject()?.AdjustValueList);
    set => SetProperty(ref _AdjustValueList, value);
  }
  private AdjustValueList? _AdjustValueList;

  /// <summary>
  ///   List of shape guides used to define geometry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.CustomGeometry.ShapeGuideList))]
  public ShapeGuideList? ShapeGuideList
  {
    get => GetProperty<ShapeGuideList>(ref _ShapeGuideList, GetBackstageObject()?.ShapeGuideList);
    set => SetProperty(ref _ShapeGuideList, value);
  }
  private ShapeGuideList? _ShapeGuideList;

  /// <summary>
  ///   List of shape adjust handles for interactive adjustments.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.CustomGeometry.AdjustHandleList))]
  public AdjustHandleList? AdjustHandleList
  {
    get => GetProperty<AdjustHandleList>(ref _AdjustHandleList, GetBackstageObject()?.AdjustHandleList);
    set => SetProperty(ref _AdjustHandleList, value);
  }
  private AdjustHandleList? _AdjustHandleList;

  /// <summary>
  ///   List of connection sites for attaching connectors.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.CustomGeometry.ConnectionSiteList))]
  public ConnectionSiteList? ConnectionSiteList
  {
    get => GetProperty<ConnectionSiteList>(ref _ConnectionSiteList, GetBackstageObject()?.ConnectionSiteList);
    set => SetProperty(ref _ConnectionSiteList, value);
  }
  private ConnectionSiteList? _ConnectionSiteList;

  /// <summary>
  ///   Rectangle that defines the text area within the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.CustomGeometry.Rectangle))]
  public Rectangle? Rectangle
  {
    get => GetProperty<Rectangle>(ref _Rectangle, GetBackstageObject()?.Rectangle);
    set => SetProperty(ref _Rectangle, value);
  }
  private Rectangle? _Rectangle;

  /// <summary>
  ///   List of paths that describe the outline of the custom geometry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.CustomGeometry.PathList))]
  public PathList? PathList
  {
    get => GetProperty<PathList>(ref _PathList, GetBackstageObject()?.PathList);
    set => SetProperty(ref _PathList, value);
  }
  private PathList? _PathList;
}
