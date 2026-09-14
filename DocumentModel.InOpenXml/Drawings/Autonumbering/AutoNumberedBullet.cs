namespace DocumentModel.Drawings;

/// <summary>
/// Represents an auto-numbered bullet, specifying the numbering scheme and starting value for bullet lists.
/// </summary>
[OpenXmlType(typeof(DXD.AutoNumberedBullet))]
[DataContract]
[XmlRoot("AutoNumberedBullet", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.Diagrams.DiagramAutoBullet))]
[ChildOf(typeof(ParagraphProperties))]
public partial class AutoNumberedBullet: ModelElement<DXD.AutoNumberedBullet>
{
  /// <summary>
  /// Bullet autonumbering type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AutoNumberedBullet.Type))]
  public TextAutoNumberSchemeType? Type
  {
    get => GetProperty<TextAutoNumberSchemeType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private TextAutoNumberSchemeType? _Type;

  /// <summary>
  /// Starting value for numbering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AutoNumberedBullet.StartAt))]
  public Int32? StartAt
  {
    get => GetProperty<int>(ref _StartAt, GetBackstageObject()?.StartAt);
    set => SetProperty(ref _StartAt, value);
  }
  private Int32? _StartAt;
}