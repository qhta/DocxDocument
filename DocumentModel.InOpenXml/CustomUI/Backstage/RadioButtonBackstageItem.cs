namespace DocumentModel.CustomUI;
/// <summary>
/// <para>Defines the RadioButtonBackstageItem Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:radioButton.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.RadioButtonBackstageItem))]
[DataContract]
[XmlRoot("RadioButtonBackstageItem", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(RadioGroup))]
public partial class RadioButtonBackstageItem : ModelElement<DXO10CUI.RadioButtonBackstageItem>
{
}