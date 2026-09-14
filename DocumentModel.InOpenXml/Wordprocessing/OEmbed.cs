namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents an oEmbed element for embedding external media content in a Wordprocessing document.
/// This class provides properties for specifying the oEmbed URL, media type, and picture locking behavior for embedded content.
/// </summary>
[OpenXmlType(typeof(DXOWY20OE.OEmbed))]
[DataContract]
[XmlRoot("OEmbed", Namespace = "DocumentModel.Wordprocessing.OEmbed")]
[ChildOf(typeof(DMD.BlipExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class OEmbed : ModelElement<DXOWY20OE.OEmbed>
{
  /// <summary>
  /// The URL used for oEmbed, referencing the external media resource to be embedded in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOWY20OE.OEmbed.OEmbedUrl))]
  public string? OEmbedUrl
  {
    get => GetProperty(ref _OEmbedUrl, GetBackstageObject()?.OEmbedUrl);
    set => SetProperty(ref _OEmbedUrl, value);
  }
  private string? _OEmbedUrl;

  /// <summary>
  /// The media type of the embedded content, such as image, video, or rich media.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOWY20OE.OEmbed.MediaType))]
  public string? MediaType
  {
    get => GetProperty(ref _MediaType, GetBackstageObject()?.MediaType);
    set => SetProperty(ref _MediaType, value);
  }
  private string? _MediaType;

  /// <summary>
  /// Indicates whether picture locking is automatically applied for oEmbed content, controlling edit restrictions on the embedded media.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOWY20OE.OEmbed.PicLocksAutoForOEmbed))]
  public bool? PicLocksAutoForOEmbed
  {
    get => GetProperty(ref _PicLocksAutoForOEmbed, GetBackstageObject()?.PicLocksAutoForOEmbed);
    set => SetProperty(ref _PicLocksAutoForOEmbed, value);
  }
  private bool? _PicLocksAutoForOEmbed;
}