namespace DocumentModel.Vml;
/// <summary>
///   Defines the Formulas Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Formula</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXV.Formulas))]
[DataContract]
[XmlRoot("Formulas", Namespace = "DocumentModel.Vml")]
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
public class Formulas : ModelElementCollection<Formula, DXV.Formulas, DXV.Formula>
{
}
