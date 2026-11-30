namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Specific DXO10WDG.NonVisualGroupDrawingShapeProperties mapping class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.GroupShapeLocks</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualGroupDrawingShapePropsExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDG.NonVisualGroupDrawingShapeProperties))]
[DataContract]
[XmlRoot("NonVisualGroupDrawingShapeProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(GroupShape))]
[ChildOf(typeof(WordprocessingGroup))]
[ChildOf(typeof(WordprocessingGroupType<>))]
public partial class NonVisualGroupDrawingShapeProperties : DMD.NonVisualGroupDrawingShapeProperties<DXO10WDG.NonVisualGroupDrawingShapeProperties>
{
}
