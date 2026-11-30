namespace DocumentModel.Drawings;
/// <summary>
///   Defines the NonVisualPicturePropertiesExtensionList class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.NonVisualPicturePropertiesExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.NonVisualPicturePropertiesExtensionList))]
[DataContract]
[XmlRoot("NonVisualPicturePropertiesExtensionList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualPictureDrawingProperties))]
[ChildOf(typeof(DMD.Pictures.NonVisualPictureDrawingProperties))]
public partial class NonVisualPicturePropertiesExtensionList : ModelElementCollection<NonVisualPicturePropertiesExtension, DXD.NonVisualPicturePropertiesExtensionList, DXD.NonVisualPicturePropertiesExtension>
{
}
