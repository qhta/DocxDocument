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
    get => GetStringProperty(ref _AutoBulletPrefix, GetBackstageElement()?.AutoBulletPrefix);
    set => UpdateStringField(ref _AutoBulletPrefix, value);
  }

  private string? _AutoBulletPrefix;

  /// <summary>
  ///   leadZeros
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.LeadZeros))]
  public bool? LeadZeros
  {
    get => GetValueProperty<bool>(ref _LeadZeros, GetBackstageElement()?.LeadZeros);
    set => UpdateField(ref _LeadZeros, value);
  }

  private bool? _LeadZeros;

  /// <summary>
  ///   No Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.NoBullet))]
  public bool? NoBullet
  {
    get => GetValueProperty<bool>(ref _NoBullet, GetBackstageElement()?.NoBullet);
    set => UpdateField(ref _NoBullet, value);
  }

  private bool? _NoBullet;

  /// <summary>
  ///   Auto-Numbered Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.AutoNumberedBullet))]
  public AutoNumberedBullet? AutoNumberedBullet
  {
    get => GetProperty<AutoNumberedBullet>(ref _AutoNumberedBullet, GetBackstageElement()?.AutoNumberedBullet);
    set => UpdateField(ref _AutoNumberedBullet, value);
  }

  private AutoNumberedBullet? _AutoNumberedBullet;

  /// <summary>
  ///   Character Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.CharacterBullet))]
  public CharacterBullet? CharacterBullet
  {
    get => GetProperty<CharacterBullet>(ref _CharacterBullet, GetBackstageElement()?.CharacterBullet);
    set => UpdateField(ref _CharacterBullet, value);
  }

  private CharacterBullet? _CharacterBullet;

  /// <summary>
  ///   Picture Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.PictureBullet))]
  public PictureBullet? PictureBullet
  {
    get => GetProperty<PictureBullet>(ref _PictureBullet, GetBackstageElement()?.PictureBullet);
    set => UpdateField(ref _PictureBullet, value);
  }

  private PictureBullet? _PictureBullet;
}