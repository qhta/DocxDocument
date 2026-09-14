namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of extra color schemes for use in document themes.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtraColorScheme</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ExtraColorSchemeList))]
[DataContract]
[XmlRoot("ExtraColorSchemeList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Theme))]
public partial class ExtraColorSchemeList : ModelElementCollection<ExtraColorScheme, DXD.ExtraColorSchemeList, DXD.ExtraColorScheme>
{
 /// <summary>
 /// List of extensions associated with the extra color scheme list.
 /// </summary>
 public ExtensionList? ExtensionList { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
