namespace DocumentModel.Drawings;
/// <summary>
///   Defines a collection of NonVisualGroupDrawingShapePropsExtension elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.NonVisualGroupDrawingShapePropsExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.NonVisualGroupDrawingShapePropsExtensionList))]
[DataContract]
[XmlRoot("NonVisualGroupDrawingShapePropsExtensionList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualGroupShapeDrawingProperties))]
[ChildOf(typeof(NonVisualGroupDrawingShapeProperties<>))]
[ChildOf(typeof(DMDO.NonVisualGroupDrawingShapeProperties))]
[ChildOf(typeof(DMWD.NonVisualGroupDrawingShapeProperties))]
public partial class NonVisualGroupDrawingShapePropsExtensionList : ModelElementCollection<NonVisualGroupDrawingShapePropsExtension, DXD.NonVisualGroupDrawingShapePropsExtensionList, DXD.NonVisualGroupDrawingShapePropsExtension>
{
}
