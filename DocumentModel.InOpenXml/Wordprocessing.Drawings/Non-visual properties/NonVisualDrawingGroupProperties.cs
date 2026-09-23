namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Specific DXO10WDG.NonVisualDrawingProperties mapping type.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HyperlinkOnClick</description></item>
/// <item><description>DocumentModel.Drawings.HyperlinkOnHover</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualDrawingPropertiesExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDG.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingGroupProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordprocessingGroup))]
public partial class NonVisualDrawingGroupProperties : DMD.NonVisualDrawingProperties<DXO10WDG.NonVisualDrawingProperties>
{
}
