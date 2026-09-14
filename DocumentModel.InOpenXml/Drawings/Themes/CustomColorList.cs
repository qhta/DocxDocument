namespace DocumentModel.Drawings;
/// <summary>
///   Defines a list of custom colors for drawing elements in a DrawingML theme, enabling advanced color customization for shapes, text, and backgrounds.
///   Supports extensibility through an extension list for application-specific or future color data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.CustomColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.CustomColorList))]
[DataContract]
[XmlRoot("CustomColorList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Theme))]
public partial class CustomColorList : ModelElementCollection<CustomColor, DXD.CustomColorList, DXD.CustomColor>
{
 /// <summary>
 ///   List of extension elements for the custom color list, allowing for future extensibility and application-specific color data.
 /// </summary>
 public ExtensionList? ExtensionList { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
