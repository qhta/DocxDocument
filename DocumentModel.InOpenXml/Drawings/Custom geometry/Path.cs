namespace DocumentModel.Drawings;

/// <summary>
///   Represents a shape path, including dimensions, fill and stroke options, and path commands for drawing geometry.
/// </summary>
[OpenXmlType(typeof(DXD.Path))]
[DataContract]
[XmlRoot("Path", Namespace = "DocumentModel.Drawings")]
public partial class Path: ModelElement<DXD.Path>
{
  /// <summary>
  ///   Width of the path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Path.Width))]
  public Int64? Width
  {
    get => GetProperty<Int64>(ref _Width, GetBackstageElement()?.Width);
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
    get => GetProperty<Int64>(ref _Height, GetBackstageElement()?.Height);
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
    get => GetProperty<PathFillMode>(ref _Fill, GetBackstageElement()?.Fill);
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
    get => GetProperty<bool>(ref _Stroke, GetBackstageElement()?.Stroke);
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
    get => GetProperty<bool>(ref _ExtrusionOk, GetBackstageElement()?.ExtrusionOk);
    set => SetProperty(ref _ExtrusionOk, value);
  }
  private bool? _ExtrusionOk;

  /// <summary>
  ///   Indicates whether the path should be closed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CloseShapePath))]
  public bool? CloseShapePath
  {
    get => GetElement<bool?, DXD.CloseShapePath>(ref _CloseShapePath, GetBackstageElement());
    set => SetProperty(ref _CloseShapePath, value);
  }
  private bool? _CloseShapePath;

  /// <summary>
  ///   Move-to command for the path.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.MoveTo))]
  public MoveTo? MoveTo
  {
    get => GetElement<MoveTo?, DXD.MoveTo>(ref _MoveTo, GetBackstageElement());
    set => SetProperty(ref _MoveTo, value);
  }
  private MoveTo? _MoveTo;

  /// <summary>
  ///   Distance-to command for the path.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LineTo))]
  public LineTo? LineTo
  {
    get => GetElement<LineTo?, DXD.LineTo>(ref _LineTo, GetBackstageElement());
    set => SetProperty(ref _LineTo, value);
  }
  private LineTo? _LineTo;

  /// <summary>
  ///   Arc-to command for the path.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ArcTo))]
  public ArcTo? ArcTo
  {
    get => GetElement<ArcTo?, DXD.ArcTo>(ref _ArcTo, GetBackstageElement());
    set => SetProperty(ref _ArcTo, value);
  }
  private ArcTo? _ArcTo;

  /// <summary>
  ///   Quadratic Bďż˝zier curve-to command for the path.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.QuadraticBezierCurveTo))]
  public QuadraticBezierCurveTo? QuadraticBezierCurveTo
  {
    get => GetElement<QuadraticBezierCurveTo?, DXD.QuadraticBezierCurveTo>(ref _QuadraticBezierCurveTo, GetBackstageElement());
    set => SetProperty(ref _QuadraticBezierCurveTo, value);
  }
  private QuadraticBezierCurveTo? _QuadraticBezierCurveTo;

  /// <summary>
  ///   Cubic Bďż˝zier curve-to command for the path.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CubicBezierCurveTo))]
  public CubicBezierCurveTo? CubicBezierCurveTo
  {
    get => GetElement<CubicBezierCurveTo?, DXD.CubicBezierCurveTo>(ref _CubicBezierCurveTo, GetBackstageElement());
    set => SetProperty(ref _CubicBezierCurveTo, value);
  }
  private CubicBezierCurveTo? _CubicBezierCurveTo;
}