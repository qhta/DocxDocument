namespace DocumentModel.CustomUI;
/// <summary>
/// <para>Defines the ContextMenus Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:contextMenus.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.ContextMenu</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ContextMenu"/> <c>&lt;mso14:contextMenu&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.ContextMenus))]
[DataContract]
[XmlRoot("ContextMenus", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(CustomUI))]
public partial class ContextMenus : ModelElement<DXO10CUI.ContextMenus>
{
}
