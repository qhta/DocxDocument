namespace DocumentModel.CustomUI;
/// <summary>
/// <para>Defines the BottomItemsGroupControls Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:bottomItems.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.BackstageCheckBox</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageComboBox</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageDropDown</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageEditBox</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageGroupButton</description></item>
/// <item><description>DocumentModel.CustomUI.BackstageLabelControl</description></item>
/// <item><description>DocumentModel.CustomUI.GroupBox</description></item>
/// <item><description>DocumentModel.CustomUI.Hyperlink</description></item>
/// <item><description>DocumentModel.CustomUI.ImageControl</description></item>
/// <item><description>DocumentModel.CustomUI.LayoutContainer</description></item>
/// <item><description>DocumentModel.CustomUI.RadioGroup</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageCheckBox"/> <c>&lt;mso14:checkBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageComboBox"/> <c>&lt;mso14:comboBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageDropDown"/> <c>&lt;mso14:dropDown&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageEditBox"/> <c>&lt;mso14:editBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageGroupButton"/> <c>&lt;mso14:button&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.BackstageLabelControl"/> <c>&lt;mso14:labelControl&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.GroupBox"/> <c>&lt;mso14:groupBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Hyperlink"/> <c>&lt;mso14:hyperlink&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ImageControl"/> <c>&lt;mso14:imageControl&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.LayoutContainer"/> <c>&lt;mso14:layoutContainer&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.RadioGroup"/> <c>&lt;mso14:radioGroup&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.BottomItemsGroupControls))]
[DataContract]
[XmlRoot("BottomItemsGroupControls", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(BackstageGroup))]
public partial class BottomItemsGroupControls : ModelElement<DXO10CUI.BottomItemsGroupControls>
{
}
