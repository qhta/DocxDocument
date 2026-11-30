namespace DocumentModel.Drawings;
/// <summary>
/// Represents a collection of shape guide values used to adjust the geometry of shapes.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ShapeGuide</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.AdjustValueList))]
[DataContract]
[XmlRoot("AdjustValueList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(CustomGeometry))]
[ChildOf(typeof(PresetGeometry))]
[ChildOf(typeof(PresetTextWarp))]
public partial class AdjustValueList : ModelElementCollection<ShapeGuide, DXD.AdjustValueList, DXD.ShapeGuide>
{
}
