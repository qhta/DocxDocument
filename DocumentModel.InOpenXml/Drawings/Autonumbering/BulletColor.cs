using DocumentFormat.OpenXml.EMMA;

namespace DocumentModel.Drawings;
/// <summary>
/// Represents a specified color for bullets, supporting multiple color models and extension options.
/// </summary>
[OpenXmlType(typeof(DXD.BulletColor))]
[DataContract]
[XmlRoot("BulletColor", Namespace = "DocumentModel.Drawings")]
public partial class BulletColor : ColorHolder<DXD.BulletColor>, IExtendableElement
{
  /// <summary>
  /// List of extensions for the bullet color.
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