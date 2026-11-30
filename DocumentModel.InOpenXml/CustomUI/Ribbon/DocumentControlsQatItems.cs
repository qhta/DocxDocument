namespace DocumentModel.CustomUI;
/// <summary>
/// <para>Defines the DocumentControlsQatItems Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:documentControls.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.ButtonRegular</description></item>
/// <item><description>DocumentModel.CustomUI.ControlCloneQat</description></item>
/// <item><description>DocumentModel.CustomUI.Separator</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ButtonRegular"/> <c>&lt;mso14:button&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ControlCloneQat"/> <c>&lt;mso14:control&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Separator"/> <c>&lt;mso14:separator&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.DocumentControlsQatItems))]
[DataContract]
[XmlRoot("DocumentControlsQatItems", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(QuickAccessToolbar))]
public partial class DocumentControlsQatItems : ModelElement<DXO10CUI.DocumentControlsQatItems>
{
}
