namespace DocumentModel.Drawings;

/// <summary>
/// Represents a character bullet, including the bullet character and additional extension options.
/// </summary>
[OpenXmlType(typeof(DXD.CharacterBullet))]
[DataContract]
[XmlRoot("CharacterBullet", Namespace = "DocumentModel.Drawings")]
public partial class CharacterBullet: ModelElement<DXD.CharacterBullet>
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
}