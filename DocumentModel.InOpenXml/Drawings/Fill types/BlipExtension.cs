using DocumentModel.Drawings.Office.OEmbed;
using DocumentModel.Drawings.SVG;
using DocumentModel.Wordprocessing.OEmbed;

namespace DocumentModel.Drawings;

/// <summary>
/// Represents an extension for a blip (binary large image or picture), providing additional properties and metadata for enhanced image handling.
/// </summary>
[OpenXmlType(typeof(DXD.Extension))]
[DataContract]
[XmlRoot("BlipExtension", Namespace = "DocumentModel.Drawings")]
public partial class BlipExtension: ModelElement<DXD.BlipExtension>, IExtension
{
  /// <summary>
  /// Gets or sets the image properties associated with the blip extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.ImageProperties))]
  public ImageProperties? ImageProperties
  {
    get => _ImageProperties;
    set => UpdateField(ref _ImageProperties, value);
  }

  private ImageProperties? _ImageProperties;

  /// <summary>
  /// Gets or sets a value indicating whether to use the local DPI (dots per inch) setting for image rendering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.UseLocalDpi))]
  public bool? UseLocalDpi { get => _UseLocalDpi; set => UpdateField(ref _UseLocalDpi, value); }

  private bool? _UseLocalDpi;

  /// <summary>
  /// Gets or sets the web video property, which provides metadata for embedded web videos.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13WD.WebVideoProperty))]
  public WebVideoProperty? WebVideoProperty
  {
    get => _WebVideoProperty;
    set => UpdateField(ref _WebVideoProperty, value);
  }

  private WebVideoProperty? _WebVideoProperty;

  /// <summary>
  /// Gets or sets the SVG blip, which contains SVG image data for the extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO19DS.SVGBlip))]
  public SVGBlip? SVGBlip { get => _SVGBlip; set => UpdateField(ref _SVGBlip, value); }

  private SVGBlip? _SVGBlip;

  /// <summary>
  /// Gets or sets the picture attribution source URL, which provides attribution information for the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO19D.PictureAttributionSourceURL))]
  public PictureAttributionSourceURL? PictureAttributionSourceURL
  {
    get => _PictureAttributionSourceURL;
    set => UpdateField(ref _PictureAttributionSourceURL, value);
  }

  private PictureAttributionSourceURL? _PictureAttributionSourceURL;

  /// <summary>
  /// Gets or sets the OEmbed data, which provides embedded content information using the OEmbed standard.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOWY20OE.OEmbed))]
  public OEmbed? OEmbed { get => _OEmbed; set => UpdateField(ref _OEmbed, value); }

  private OEmbed? _OEmbed;

  /// <summary>
  /// Gets or sets the shared OEmbed data, which provides shared embedded content information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXODY21OE.OEmbedShared))]
  public OEmbedShared? OEmbedShared
  {
    get => _OEmbedShared;
    set => UpdateField(ref _OEmbedShared, value);
  }

  private OEmbedShared? _OEmbedShared;

  /// <summary>
  /// Uri string associated with the blip extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Extension.Uri))]
  public UriString? Uri
  {
    get => GetProperty<UriString>(ref _Uri, GetBackstageElement()?.Uri);
    set => UpdateField(ref _Uri, value);
  }

  private UriString? _Uri;
}