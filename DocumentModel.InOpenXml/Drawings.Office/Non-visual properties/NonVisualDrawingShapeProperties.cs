namespace DocumentModel.Drawings.Office;
/// <summary>
///   Defines the NonVisualDrawingShapeProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.ShapeLocks</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.NonVisualDrawingShapeProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingShapeProperties", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(ShapeNonVisualProperties))]
public partial class NonVisualDrawingShapeProperties : DMD.NonVisualDrawingShapeProperties<DXOD.NonVisualDrawingShapeProperties>
{
}
