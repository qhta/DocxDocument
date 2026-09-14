namespace DocumentModel.Drawings;

/// <summary>
/// Represents a two-dimensional adjustment point with X and Y coordinates, used for shape geometry manipulation.
/// <para>
/// Specifies a position coordinate within the shape bounding box.
/// It should be noted that this coordinate is placed within the shape bounding box using the transform coordinate system
/// which is also called the shape coordinate system, as it encompasses the entire shape.
/// The width and height for this coordinate system are specified within the ext transform element.
/// </para>
/// </summary>
/// <remarks>
/// When specifying a point coordinate in path coordinate space it should be noted that the top left of the coordinate space is x=0, y=0
/// and the coordinate points for x grow to the right and for y grow down.
/// </remarks>
[OpenXmlType(typeof(DXD.Point))]
[DataContract]
[XmlRoot("Point", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(CubicBezierCurveTo))]
[ChildOf(typeof(LineTo))]
[ChildOf(typeof(MoveTo))]
[ChildOf(typeof(QuadraticBezierCurveTo))]
public partial class Point: ModelElement<DXD.Point>
{
  /// <summary>
  /// X-coordinate of the adjustment point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustPoint2DType.X))]
  public EMU? X
  {
    get => GetProperty<EMU>(ref _X, GetBackstageObject()?.X);
    set => SetProperty(ref _X, value);
  }
  private EMU? _X;

  /// <summary>
  /// Y-coordinate of the adjustment point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustPoint2DType.Y))]
  public EMU? Y
  {
    get => GetProperty<EMU>(ref _Y, GetBackstageObject()?.Y);
    set => SetProperty(ref _Y, value);
  }
  private EMU? _Y;
}