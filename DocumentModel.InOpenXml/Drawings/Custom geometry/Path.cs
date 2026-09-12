namespace DocumentModel.Drawings;

/// <summary>
///   Represents a shape path, including dimensions, fill and stroke options, and path commands for drawing geometry.
/// </summary>
[OpenXmlType(typeof(DXD.Path))]
[DataContract]
[XmlRoot("Path", Namespace = "DocumentModel.Drawings")]
public partial class Path: ModelElementWithItems<DXD.Path>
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
}