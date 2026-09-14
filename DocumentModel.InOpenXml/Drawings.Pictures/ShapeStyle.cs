namespace DocumentModel.Drawings.Pictures;
/// <summary>
/// Specific DXO10DP.ShapeStyle mapping type.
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
[OpenXmlType(typeof(DXO10DP.ShapeStyle))]
[DataContract]
[XmlRoot("ShapeStyle", Namespace = "DocumentModel.Drawings.Pictures")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Picture))]
public partial class ShapeStyle : ShapeStyle<DXO10DP.ShapeStyle>
{
}
