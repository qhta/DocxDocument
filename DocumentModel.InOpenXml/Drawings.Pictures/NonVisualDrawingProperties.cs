namespace DocumentModel.Drawings.Pictures;
/// <summary>
///  Specific DXDP.NonVisualDrawingProperties mapping type.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HyperlinkOnClick</description></item>
/// <item><description>DocumentModel.Drawings.HyperlinkOnHover</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualDrawingPropertiesExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDP.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Drawings.Pictures")]
[ChildOf(typeof(NonVisualPictureProperties))]
public partial class NonVisualDrawingProperties : DMD.NonVisualDrawingProperties<DXDP.NonVisualDrawingProperties>
{
}
