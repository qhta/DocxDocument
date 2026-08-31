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
    get => _Char ??= (string?)GetProperty<string?>(GetBackstageElement()?.Char);
    set => UpdateField(ref _Char, value, nameof(Char));
  }

  private string? _Char;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList;
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}