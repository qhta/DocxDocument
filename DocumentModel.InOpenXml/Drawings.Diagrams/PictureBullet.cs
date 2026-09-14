namespace DocumentModel.Drawings;

/// <summary>
///   Represents a picture bullet, which uses an image as a bullet in lists or text.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Blip</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.PictureBullet))]
[DataContract]
[XmlRoot("PictureBullet", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.Diagrams.DiagramAutoBullet))]
[ChildOf(typeof(ParagraphProperties))]
public partial class PictureBullet: ModelElement<DXD.PictureBullet>
{
  /// <summary>
  ///   Image used for the picture bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PictureBullet.Blip))]
  public Blip? Blip
  {
    get => GetProperty<Blip>(ref _Blip, GetBackstageObject()?.Blip);
    set => SetProperty(ref _Blip, value);
  }
  private Blip? _Blip;
}
