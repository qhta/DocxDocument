namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Specific DXO10WDS.NonVisualDrawingProperties mapping type.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HyperlinkOnClick</description></item>
/// <item><description>DocumentModel.Drawings.HyperlinkOnHover</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualDrawingPropertiesExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDS.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordNonVisualContentPartShapeProperties))]
public partial class NonVisualDrawingProperties : DMD.NonVisualDrawingProperties<DXO10WDS.NonVisualDrawingProperties>
{
}
