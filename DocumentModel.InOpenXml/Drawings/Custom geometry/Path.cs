namespace DocumentModel.Drawings;

/// <summary>
///   Represents a shape path, including dimensions, fill and stroke options, and path commands for drawing geometry.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ArcTo</description></item>
/// <item><description>DocumentModel.Drawings.CloseShapePath</description></item>
/// <item><description>DocumentModel.Drawings.CubicBezierCurveTo</description></item>
/// <item><description>DocumentModel.Drawings.LineTo</description></item>
/// <item><description>DocumentModel.Drawings.MoveTo</description></item>
/// <item><description>DocumentModel.Drawings.QuadraticBezierCurveTo</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Path))]
[DataContract]
[XmlRoot("Path", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(PathList))]
public partial class Path: ModelElementWithItems<DXD.Path>
{
  /// <summary>
  ///   Width of the path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Path.Width))]
  public Int64? Width
  {
    get => GetProperty<Int64>(ref _Width, GetBackstageObject()?.Width);
    set => SetProperty(ref _Width, value);
  }
  private Int64? _Width;

  /// <summary>
  ///   Height of the path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Path.Height))]
  public Int64? Height
  {
    get => GetProperty<Int64>(ref _Height, GetBackstageObject()?.Height);
    set => SetProperty(ref _Height, value);
  }
  private Int64? _Height;

  /// <summary>
  ///   Fill mode for the path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Path.Fill))]
  public PathFillMode? Fill
  {
    get => GetProperty<PathFillMode>(ref _Fill, GetBackstageObject()?.Fill);
    set => SetProperty(ref _Fill, value);
  }
  private PathFillMode? _Fill;

  /// <summary>
  ///   Indicates whether the path is stroked.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Path.Stroke))]
  public bool? Stroke
  {
    get => GetProperty<bool>(ref _Stroke, GetBackstageObject()?.Stroke);
    set => SetProperty(ref _Stroke, value);
  }
  private bool? _Stroke;

  /// <summary>
  ///   Indicates whether 3D extrusion is allowed for the path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Path.ExtrusionOk))]
  public bool? ExtrusionOk
  {
    get => GetProperty<bool>(ref _ExtrusionOk, GetBackstageObject()?.ExtrusionOk);
    set => SetProperty(ref _ExtrusionOk, value);
  }
  private bool? _ExtrusionOk;
}
