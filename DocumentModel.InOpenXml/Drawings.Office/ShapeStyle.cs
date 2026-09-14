namespace DocumentModel.Drawings.Office;
/// <summary>
/// Specific DXOD.ShapeStyle mapping type.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.EffectReference</description></item>
/// <item><description>DocumentModel.Drawings.FillReference</description></item>
/// <item><description>DocumentModel.Drawings.FontReference</description></item>
/// <item><description>DocumentModel.Drawings.LineReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.ShapeStyle))]
[DataContract]
[XmlRoot("ShapeStyle", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(Shape))]
public partial class ShapeStyle : DMD.ShapeStyle<DXOD.ShapeStyle>
{
}
