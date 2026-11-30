namespace DocumentModel.CustomUI;
/// <summary>
/// <para>Defines the ContextualTabs Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:contextualTabs.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.TabSet</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.TabSet"/> <c>&lt;mso14:tabSet&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.ContextualTabs))]
[DataContract]
[XmlRoot("ContextualTabs", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(Ribbon))]
public partial class ContextualTabs : ModelElement<DXO10CUI.ContextualTabs>
{
}
