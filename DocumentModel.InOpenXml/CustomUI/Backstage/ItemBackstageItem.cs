namespace DocumentModel.CustomUI;
/// <summary>
/// <para>Defines the ItemBackstageItem Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:item.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.ItemBackstageItem))]
[DataContract]
[XmlRoot("ItemBackstageItem", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(BackstageComboBox))]
[ChildOf(typeof(BackstageDropDown))]
public partial class ItemBackstageItem : ModelElement<DXO10CUI.ItemBackstageItem>
{
}