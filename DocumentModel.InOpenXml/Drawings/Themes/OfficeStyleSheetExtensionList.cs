namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of office style sheet extensions for additional or future extensibility.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.OfficeStyleSheetExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.OfficeStyleSheetExtensionList))]
[DataContract]
[XmlRoot("OfficeStyleSheetExtensionList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Theme))]
public partial class OfficeStyleSheetExtensionList : ModelElementCollection<OfficeStyleSheetExtension, DXD.OfficeStyleSheetExtensionList, DXD.OfficeStyleSheetExtension>
{
}
