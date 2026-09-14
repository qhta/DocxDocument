namespace DocumentModel.Drawings;
/// <summary>
///   Represents a command to draw a cubic Bézier curve in a path geometry.
///   The curve is defined by a collection of adjustment points.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Point</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.CubicBezierCurveTo))]
[DataContract]
[XmlRoot("CubicBezierCurveTo", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Path))]
public partial class CubicBezierCurveTo : ModelElementWithItems<DXD.CubicBezierCurveTo>
{
 ///// <summary>
 /////   Collection of points that define the cubic Bézier curve.
 /////   Typically, includes two control points and an endpoint.
 ///// </summary>
 //[DataMember]
 //[OpenXmlElementCollection(typeof(DXD.Point))]
 //public AdjustPoints? Points
 //{
 //  get => GetElement<AdjustPoints?, DXD.AdjustPoint2DType>(ref _Points, GetBackstageObject());
 //  set => SetProperty(ref _Points, value);
 //}
 //private AdjustPoints? _Points;
}
