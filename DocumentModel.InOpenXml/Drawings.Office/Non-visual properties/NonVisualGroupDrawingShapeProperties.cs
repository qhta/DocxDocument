namespace DocumentModel.Drawings.Office;
/// <summary>
///   Specific DXOD.NonVisualGroupDrawingShapeProperties mapping type
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.GroupShapeLocks</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualGroupDrawingShapePropsExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.NonVisualGroupDrawingShapeProperties))]
[DataContract]
[XmlRoot("NonVisualGroupDrawingShapeProperties", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(GroupShapeNonVisualProperties))]
public partial class NonVisualGroupDrawingShapeProperties : DMD.NonVisualGroupDrawingShapeProperties<DXOD.NonVisualGroupDrawingShapeProperties>
{
}
