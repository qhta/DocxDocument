namespace DocumentModel.Drawings;

/// <summary>
/// Represents an auto-numbered bullet, specifying the numbering scheme and starting value for bullet lists.
/// </summary>
[OpenXmlType(typeof(DXD.AutoNumberedBullet))]
[DataContract]
[XmlRoot("AutoNumberedBullet", Namespace = "DocumentModel.Drawings")]
public partial class AutoNumberedBullet: ModelElement<DXD.AutoNumberedBullet>
{
  /// <summary>
  /// Bullet autonumbering type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AutoNumberedBullet.Type))]
  public TextAutoNumberSchemeType? Type
  {
    get => GetValueProperty<TextAutoNumberSchemeType>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private TextAutoNumberSchemeType? _Type;

  /// <summary>
  /// Starting value for numbering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AutoNumberedBullet.StartAt))]
  public Int32? StartAt
  {
    get => GetValueProperty<int>(ref _StartAt, GetBackstageElement()?.StartAt);
    set => UpdateField(ref _StartAt, value);
  }

  private Int32? _StartAt;
}