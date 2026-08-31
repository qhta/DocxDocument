namespace DocumentModel.Drawings.Diagram1;

/// <summary>
///   Defines the DiagramAutoBullet Class.
/// </summary>
[OpenXmlType(typeof(DXO19DD1.DiagramAutoBullet))]
[DataContract]
[XmlRoot("DiagramAutoBullet", Namespace = "DocumentModel.Drawings.Diagram1")]
public partial class
  DiagramAutoBullet: ModelElement<DocumentFormat.OpenXml.Office2019.Drawing.Diagram11.DiagramAutoBullet>
{
  /// <summary>
  ///   prefix
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.AutoBulletPrefix))]
  public string? AutoBulletPrefix
  {
    get => _AutoBulletPrefix ??= (string?)GetProperty<string?>(GetBackstageElement()?.AutoBulletPrefix);
    set => UpdateField(ref _AutoBulletPrefix, value, nameof(AutoBulletPrefix));
  }

  private string? _AutoBulletPrefix;

  /// <summary>
  ///   leadZeros
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.LeadZeros))]
  public bool? LeadZeros
  {
    get => _LeadZeros ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.LeadZeros);
    set => UpdateField(ref _LeadZeros, value, nameof(LeadZeros));
  }

  private bool? _LeadZeros;

  /// <summary>
  ///   No Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.NoBullet))]
  public bool? NoBullet
  {
    get => _NoBullet ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoBullet);
    set => UpdateField(ref _NoBullet, value, nameof(NoBullet));
  }

  private bool? _NoBullet;

  /// <summary>
  ///   Auto-Numbered Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.AutoNumberedBullet))]
  public AutoNumberedBullet? AutoNumberedBullet
  {
    get => _AutoNumberedBullet ??= (AutoNumberedBullet?)GetProperty<AutoNumberedBullet?>(GetBackstageElement()?.AutoNumberedBullet);
    set => UpdateField(ref _AutoNumberedBullet, value, nameof(AutoNumberedBullet));
  }

  private AutoNumberedBullet? _AutoNumberedBullet;

  /// <summary>
  ///   Character Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.CharacterBullet))]
  public CharacterBullet? CharacterBullet
  {
    get => _CharacterBullet ??= (CharacterBullet?)GetProperty<CharacterBullet?>(GetBackstageElement()?.CharacterBullet);
    set => UpdateField(ref _CharacterBullet, value, nameof(CharacterBullet));
  }

  private CharacterBullet? _CharacterBullet;

  /// <summary>
  ///   Picture Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.PictureBullet))]
  public PictureBullet? PictureBullet
  {
    get => _PictureBullet ??= (PictureBullet?)GetProperty<PictureBullet?>(GetBackstageElement()?.PictureBullet);
    set => UpdateField(ref _PictureBullet, value, nameof(PictureBullet));
  }

  private PictureBullet? _PictureBullet;
}