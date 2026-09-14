using DocumentModel.Drawings.Office;
using DocumentModel.Drawings.SVG;
using DocumentModel.Wordprocessing;

namespace DocumentModel.Drawings;

/// <summary>
/// Represents an extension for a blip (binary large image or picture), providing additional properties and metadata for enhanced image handling.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ImageProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.OEmbedShared</description></item>
/// <item><description>DocumentModel.Drawings.PictureAttributionSourceURL</description></item>
/// <item><description>DocumentModel.Drawings.SVG.SVGBlip</description></item>
/// <item><description>DocumentModel.Drawings.WebVideoProperty</description></item>
/// <item><description>DocumentModel.Wordprocessing.OEmbed</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.BlipExtension))]
[DataContract]
[XmlRoot("BlipExtension", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BlipExtensionList))]
public partial class BlipExtension: ModelElement<DXD.BlipExtension>, IExtension
{
  /// <summary>
  /// Gets or sets the image properties associated with the blip extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.ImageProperties))]
  public ImageProperties? ImageProperties
  {
    get => GetElement<ImageProperties?, DXO10D.ImageProperties>(ref _ImageProperties, GetBackstageObject());
    set => SetProperty(ref _ImageProperties, value);
  }
  private ImageProperties? _ImageProperties;

  /// <summary>
  /// Gets or sets a value indicating whether to use the local DPI (dots per inch) setting for image rendering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.UseLocalDpi))]
  public bool? UseLocalDpi
  {
    get => GetElement<bool?, DXO10D.UseLocalDpi>(ref _UseLocalDpi, GetBackstageObject());
    set => SetProperty(ref _UseLocalDpi, value);
  }
  private bool? _UseLocalDpi;

  /// <summary>
  /// Gets or sets the web video property, which provides metadata for embedded web videos.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13WD.WebVideoProperty))]
  public WebVideoProperty? WebVideoProperty
  {
    get => GetElement<WebVideoProperty?, DXO13WD.WebVideoProperty>(ref _WebVideoProperty, GetBackstageObject());
    set => SetProperty(ref _WebVideoProperty, value);
  }
  private WebVideoProperty? _WebVideoProperty;

  /// <summary>
  /// Gets or sets the SVG blip, which contains SVG image data for the extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO19DS.SVGBlip))]
  public SVGBlip? SVGBlip
  {
    get => GetElement<SVGBlip?, DXO19DS.SVGBlip>(ref _SVGBlip, GetBackstageObject());
    set => SetProperty(ref _SVGBlip, value);
  }
  private SVGBlip? _SVGBlip;

  /// <summary>
  /// Gets or sets the picture attribution source URL, which provides attribution information for the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO19D.PictureAttributionSourceURL))]
  public PictureAttributionSourceURL? PictureAttributionSourceURL
  {
    get => GetElement<PictureAttributionSourceURL?, DXO19D.PictureAttributionSourceURL>(ref _PictureAttributionSourceURL, GetBackstageObject());
    set => SetProperty(ref _PictureAttributionSourceURL, value);
  }
  private PictureAttributionSourceURL? _PictureAttributionSourceURL;

  /// <summary>
  /// Gets or sets the OEmbed data, which provides embedded content information using the OEmbed standard.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOWY20OE.OEmbed))]
  public OEmbed? OEmbed
  {
    get => GetElement<OEmbed?, DXOWY20OE.OEmbed>(ref _OEmbed, GetBackstageObject());
    set => SetProperty(ref _OEmbed, value);
  }
  private OEmbed? _OEmbed;

  /// <summary>
  /// Gets or sets the shared OEmbed data, which provides shared embedded content information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXODY21OE.OEmbedShared))]
  public OEmbedShared? OEmbedShared
  {
    get => GetElement<OEmbedShared?, DXODY21OE.OEmbedShared>(ref _OEmbedShared, GetBackstageObject());
    set => SetProperty(ref _OEmbedShared, value);
  }
  private OEmbedShared? _OEmbedShared;

  /// <summary>
  /// Uri string associated with the blip extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BlipExtension.Uri))]
  public UriString? Uri
  {
    get => GetProperty<UriString>(ref _Uri, GetBackstageObject()?.Uri);
    set => SetProperty(ref _Uri, value);
  }
  private UriString? _Uri;
}
