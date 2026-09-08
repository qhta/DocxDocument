namespace DocumentModel.Drawings;
/// <summary>
/// Defines the color replacement effect for drawing elements.
/// </summary>
[OpenXmlType(typeof(DXD.ColorReplacement))]
[DataContract]
[XmlRoot("ColorReplacement", Namespace = "DocumentModel.Drawings")]
public partial class ColorReplacement : ColorHolder<DXD.ColorReplacement>, IExtendableElement
{

 /// <summary>
 /// List of extension elements.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ExtensionList))]
 public ExtensionList? ExtensionList
 {
   get => GetElement<ExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
   set => UpdateField(ref _ExtensionList, value);
 }
 private ExtensionList? _ExtensionList;
}