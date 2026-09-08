namespace DocumentModel.Drawings;

/// <summary>
/// Represents a character bullet, including the bullet character and additional extension options.
/// </summary>
[OpenXmlType(typeof(DXD.CharacterBullet))]
[DataContract]
[XmlRoot("CharacterBullet", Namespace = "DocumentModel.Drawings")]
public partial class CharacterBullet: ModelElement<DXD.CharacterBullet>, IExtendableElement
{
  /// <summary>
  /// Bullet character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.CharacterBullet.Char))]
  public string? Char
  {
    get => GetProperty(ref _Char, GetBackstageElement()?.Char);
    set => UpdateField(ref _Char, value);
  }

  private string? _Char;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList;
    set => UpdateField(ref _ExtensionList, value);
  }

  private ExtensionList? _ExtensionList;
}