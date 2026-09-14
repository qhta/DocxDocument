namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
///   Defines the NonVisualGraphicFrameProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.GraphicFrameLocks</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDG.NonVisualGraphicFrameProperties))]
[DataContract]
[XmlRoot("NonVisualGraphicFrameProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(GraphicFrameType))]
public partial class NonVisualGraphicFrameProperties : DMD.NonVisualGraphicFrameProperties<DXO10WDG.NonVisualGraphicFrameProperties>
{
}
