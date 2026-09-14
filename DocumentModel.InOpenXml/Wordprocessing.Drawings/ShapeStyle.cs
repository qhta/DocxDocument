using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Specific DXO10WDS.ShapeStyle mapping type.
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
[OpenXmlType(typeof(DXO10WDS.ShapeStyle))]
[DataContract]
[XmlRoot("ShapeStyle", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordprocessingShape))]
public partial class ShapeStyle : ShapeStyle<DXO10WDS.ShapeStyle>
{
}
