namespace DocumentModel.Drawings;

/// <summary>
/// Represents a character bullet, including the bullet character and additional extension options.
/// </summary>
[OpenXmlType(typeof(DXD.CharacterBullet))]
[DataContract]
[XmlRoot("CharacterBullet", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.Diagrams.DiagramAutoBullet))]
[ChildOf(typeof(ParagraphProperties))]
public partial class CharacterBullet: ModelElement<DXD.CharacterBullet>
{
  /// <summary>
  /// Bullet character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.CharacterBullet.Char))]
  public string? Char
  {
    get => GetProperty(ref _Char, GetBackstageObject()?.Char);
    set => SetProperty(ref _Char, value);
  }
  private string? _Char;
}