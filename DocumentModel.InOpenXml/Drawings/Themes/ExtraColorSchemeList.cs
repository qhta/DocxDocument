namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of extra color schemes for use in document themes.
/// </summary>
[OpenXmlType(typeof(DXD.ExtraColorSchemeList))]
[DataContract]
[XmlRoot("ExtraColorSchemeList", Namespace = "DocumentModel.Drawings")]
public partial class ExtraColorSchemeList : ModelElementCollection<ExtraColorScheme, DXD.ExtraColorSchemeList, DXD.ExtraColorScheme>, IExtendableElement
{
 /// <summary>
 /// List of extensions associated with the extra color scheme list.
 /// </summary>
 public ExtensionList? ExtensionList { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}