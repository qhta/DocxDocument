namespace DocumentModel.Vml;
/// <summary>
///   Defines the ShapeHandles Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.ShapeHandle</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXV.ShapeHandles))]
[DataContract]
[XmlRoot("ShapeHandles", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeType))]
public partial class ShapeHandles : ModelElementCollection<ShapeHandle, DXV.ShapeHandles, DXV.ShapeHandle>
{
}
