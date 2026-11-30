namespace DocumentModel.Drawings.Office;
/// <summary>
/// Specific DXD.NonVisualDrawingProperties mapping type
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HyperlinkOnClick</description></item>
/// <item><description>DocumentModel.Drawings.HyperlinkOnHover</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualDrawingPropertiesExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(GroupShapeNonVisualProperties))]
[ChildOf(typeof(ShapeNonVisualProperties))]
public partial class NonVisualDrawingProperties : DMD.NonVisualDrawingProperties<DXOD.NonVisualDrawingProperties>
{
}
