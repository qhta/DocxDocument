namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Defines the DiagramAutoBullet Class.
/// </summary>
[OpenXmlType(typeof(DXO19DD1.DiagramAutoBullet))]
[DataContract]
[XmlRoot("DiagramAutoBullet", Namespace = "DocumentModel.Drawings.Diagram1")]
[ChildOf(typeof(NumberDiagramInfo))]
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
    get => GetProperty(ref _AutoBulletPrefix, GetBackstageObject()?.AutoBulletPrefix);
    set => SetProperty(ref _AutoBulletPrefix, value);
  }
  private string? _AutoBulletPrefix;

  /// <summary>
  ///   leadZeros
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.LeadZeros))]
  public bool? LeadZeros
  {
    get => GetProperty<bool>(ref _LeadZeros, GetBackstageObject()?.LeadZeros);
    set => SetProperty(ref _LeadZeros, value);
  }
  private bool? _LeadZeros;

  /// <summary>
  ///   No Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.NoBullet))]
  public bool? NoBullet
  {
    get => GetProperty<bool>(ref _NoBullet, GetBackstageObject()?.NoBullet);
    set => SetProperty(ref _NoBullet, value);
  }
  private bool? _NoBullet;

  /// <summary>
  ///   Auto-Numbered Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.AutoNumberedBullet))]
  public AutoNumberedBullet? AutoNumberedBullet
  {
    get => GetProperty<AutoNumberedBullet>(ref _AutoNumberedBullet, GetBackstageObject()?.AutoNumberedBullet);
    set => SetProperty(ref _AutoNumberedBullet, value);
  }
  private AutoNumberedBullet? _AutoNumberedBullet;

  /// <summary>
  ///   Character Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.CharacterBullet))]
  public CharacterBullet? CharacterBullet
  {
    get => GetProperty<CharacterBullet>(ref _CharacterBullet, GetBackstageObject()?.CharacterBullet);
    set => SetProperty(ref _CharacterBullet, value);
  }
  private CharacterBullet? _CharacterBullet;

  /// <summary>
  ///   Picture Bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DD1.DiagramAutoBullet.PictureBullet))]
  public PictureBullet? PictureBullet
  {
    get => GetProperty<PictureBullet>(ref _PictureBullet, GetBackstageObject()?.PictureBullet);
    set => SetProperty(ref _PictureBullet, value);
  }
  private PictureBullet? _PictureBullet;
}