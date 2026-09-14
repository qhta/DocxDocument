namespace DocumentModel.Drawings;
/// <summary>
///   Represents a command to draw a quadratic Bďż˝zier curve in a path geometry.
///   The curve is defined by a collection of adjustment points.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Point</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.QuadraticBezierCurveTo))]
[DataContract]
[XmlRoot("QuadraticBezierCurveTo", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Path))]
public partial class QuadraticBezierCurveTo : ModelElement<DXD.QuadraticBezierCurveTo>
{
  /// <summary>
  ///   Collection of points that define the quadratic Bďż˝zier curve.
  ///   Typically includes a control point and an endpoint.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXD.AdjustPoint2DType))]
  public AdjustPoints? Points
  {
    get => _Points;
    set => SetProperty(ref _Points, value);
  }
  private AdjustPoints? _Points;
}
