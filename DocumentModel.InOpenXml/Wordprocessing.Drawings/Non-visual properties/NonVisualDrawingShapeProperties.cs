namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents non-visual properties for a drawing shape in a Wordprocessing document.
/// This class provides configuration for text box behavior, shape locking, and extension data, enabling control over shape interaction and extensibility.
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
[XmlRoot("NonVisualDrawingShapeProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMDO.ShapeNonVisualProperties))]
public partial class NonVisualDrawingShapeProperties : DMD.NonVisualDrawingShapeProperties<DXOD.NonVisualDrawingShapeProperties>
{
}
