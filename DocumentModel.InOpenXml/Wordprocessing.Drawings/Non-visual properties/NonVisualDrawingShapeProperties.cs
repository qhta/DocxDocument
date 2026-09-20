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
[OpenXmlType(typeof(DXO10WDS.NonVisualDrawingShapeProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingShapeProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMDO.ShapeNonVisualProperties))]
public partial class NonVisualDrawingShapeProperties : DMD.NonVisualDrawingShapeProperties<DXO10WDS.NonVisualDrawingShapeProperties>
{
  ///// <inheritdoc />
  //public override DXO10WDS.NonVisualDrawingShapeProperties GetBackstageObject([CallerMemberName] string context = "")
  //{
  //  return base.GetBackstageObject(context)!;
  //}
}
