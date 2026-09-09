namespace DocumentModel.Drawings;
/// <summary>
///   Represents a command to draw a cubic B�zier curve in a path geometry.
///   The curve is defined by a collection of adjustment points.
/// </summary>
[OpenXmlType(typeof(DXD.CubicBezierCurveTo))]
[DataContract]
[XmlRoot("CubicBezierCurveTo", Namespace = "DocumentModel.Drawings")]
public partial class CubicBezierCurveTo : ModelElement<DXD.CubicBezierCurveTo>
{
 /// <summary>
 ///   Collection of points that define the cubic B�zier curve.
 ///   Typically includes two control points and an endpoint.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.AdjustPoint2DType))]
 public AdjustPoints? Points
 {
   get => GetElement<AdjustPoints?, DXD.AdjustPoint2DType>(ref _Points, GetBackstageElement());
   set => SetProperty(ref _Points, value);
 }
 private AdjustPoints? _Points;
}