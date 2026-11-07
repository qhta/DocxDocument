namespace DocumentModel.Drawings;
/// <summary>
/// Represents a blip (binary large image or picture), providing references and effects for embedded or linked images in a drawing.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.AlphaBiLevel</description></item>
/// <item><description>DocumentModel.Drawings.AlphaInverse</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulationEffect</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulationFixed</description></item>
/// <item><description>DocumentModel.Drawings.AlphaReplace</description></item>
/// <item><description>DocumentModel.Drawings.BiLevel</description></item>
/// <item><description>DocumentModel.Drawings.BlipExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Blur</description></item>
/// <item><description>DocumentModel.Drawings.ColorChange</description></item>
/// <item><description>DocumentModel.Drawings.ColorReplacement</description></item>
/// <item><description>DocumentModel.Drawings.Duotone</description></item>
/// <item><description>DocumentModel.Drawings.FillOverlay</description></item>
/// <item><description>DocumentModel.Drawings.Grayscale</description></item>
/// <item><description>DocumentModel.Drawings.Hsl</description></item>
/// <item><description>DocumentModel.Drawings.LuminanceEffect</description></item>
/// <item><description>DocumentModel.Drawings.TintEffect</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Blip))]
[DataContract]
[XmlRoot("Blip", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BlipFill))]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(PictureBullet))]
[ChildOf(typeof(DMD.Pictures.BlipFill))]
public partial class Blip : ModelElement<DXD.Blip>
{
  /// <summary>
  /// Gets or sets the reference to an embedded picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blip.Embed))]
  public string? Embed { get => GetProperty(ref _Embed); set => SetProperty(ref _Embed, value); }
  private string? _Embed;

  /// <summary>
  /// Gets or sets the reference to a linked picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blip.Link))]
  public string? Link { get => GetProperty(ref _Link); set => SetProperty(ref _Link, value); }
  private string? _Link;

  /// <summary>
  /// Gets or sets the compression state for the blip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blip.CompressionState))]
  public BlipCompression? CompressionState
  {
    get => GetProperty(ref _CompressionState); set => SetProperty(ref _CompressionState, value);
  }
  private BlipCompression? _CompressionState;

  /// <summary>
  /// AlphaBiLevel effect applied to the blip, with a threshold to the alpha channel of an image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaBiLevel))]
  public AlphaBiLevel? AlphaBiLevel
  {
    get => GetProperty(ref _AlphaBiLevel); set => SetProperty(ref _AlphaBiLevel, value);
  }
  private AlphaBiLevel? _AlphaBiLevel;

  /// <summary>
  /// AlphaInverse effect applied to the blip, inverting the alpha channel of an image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaInverse))]
  public AlphaInverse? AlphaInverse
  {
    get => GetProperty(ref _AlphaInverse); set => SetProperty(ref _AlphaInverse, value);
  }
  private AlphaInverse? _AlphaInverse;

  /// <summary>
  /// AlphaModulationEffect applied to the blip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaModulationEffect))]
  public AlphaModulationEffect? AlphaModulationEffect
  {
    get => GetProperty(ref _AlphaModulationEffect); set => SetProperty(ref _AlphaModulationEffect, value);
  }
  private AlphaModulationEffect? _AlphaModulationEffect;

  /// <summary>
  /// AlphaModulationFixed effect applied to the blip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaModulationFixed))]
  public AlphaModulationFixed? AlphaModulationFixed
  {
    get => GetProperty(ref _AlphaModulationFixed); set => SetProperty(ref _AlphaModulationFixed, value);
  }
  private AlphaModulationFixed? _AlphaModulationFixed;

  /// <summary>
  /// AlphaReplace effect applied to the blip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaReplace))]
  public AlphaReplace? AlphaReplace
  {
    get => GetProperty(ref _AlphaReplace); set => SetProperty(ref _AlphaReplace, value);
  }
  private AlphaReplace? _AlphaReplace;

  /// <summary>
  /// BiLevel effect applied to the blip, with a threshold to convert an image or shape to strictly two levels (e.g., black and white).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BiLevel))]
  public BiLevel? BiLevel
  {
    get => GetProperty(ref _BiLevel); set => SetProperty(ref _BiLevel, value);
  }
  private BiLevel? _BiLevel;

  /// <summary>
  /// Blur effect applied to the blip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Blur))]
  public Blur? Blur
  {
    get => GetProperty(ref _Blur); set => SetProperty(ref _Blur, value);
  }
  private Blur? _Blur;

  /// <summary>
  /// ColorChange effect applied to the blip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorChange))]
  public ColorChange? ColorChange
  {
    get => GetProperty(ref _ColorChange); set => SetProperty(ref _ColorChange, value);
  }
  private ColorChange? _ColorChange;

  /// <summary>
  /// ColorReplacement effect applied to the blip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorReplacement))]
  public ColorReplacement? ColorReplacement
  {
    get => GetProperty(ref _ColorReplacement); set => SetProperty(ref _ColorReplacement, value);
  }
  private ColorReplacement? _ColorReplacement;

  /// <summary>
  /// Duotone effect applied to the blip, allowing colorization using two colors specified in various color models.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Duotone))]
  public Duotone? Duotone
  {
    get => GetProperty(ref _Duotone); set => SetProperty(ref _Duotone, value);
  }
  private Duotone? _Duotone;

  /// <summary>
  /// FillOverlay effect applied to the blip, which overlay an additional fill layer on top of a shape or image and blend the two layers together
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.FillOverlay))]
  public FillOverlay? FillOverlay
  {
    get => GetProperty(ref _FillOverlay); set => SetProperty(ref _FillOverlay, value);
  }
  private FillOverlay? _FillOverlay;

  /// <summary>
  /// Grayscale effect applied to the blip, converting all effect color values to shades of gray corresponding to their luminance. Effect alpha (opacity) values remain unaffected.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Grayscale))]
  public Grayscale? Grayscale
  {
    get => GetProperty(ref _Grayscale); set => SetProperty(ref _Grayscale, value);
  }
  private Grayscale? _Grayscale;

  /// <summary>
  /// Hsl effect applied to the blip, changing Hue, Saturation, and Luminance values of the blip's colors.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Hsl))]
  public Hsl? Hsl
  {
    get => GetProperty(ref _Hsl); set => SetProperty(ref _Hsl, value);
  }
  private Hsl? _Hsl;

  /// <summary>
  /// Luminance effect applied to the blip, allowing adjustment of brightness and contrast for the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LuminanceEffect))]
  public LuminanceEffect? LuminanceEffect
  {
    get => GetProperty(ref _LuminanceEffect); set => SetProperty(ref _LuminanceEffect, value);
  }
  private LuminanceEffect? _LuminanceEffect;

  /// <summary>
  /// Tint effect applied to the blip, allowing adjustment of hue and amount for color modification.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TintEffect))]
  public TintEffect? TintEffect
  {
    get => GetProperty(ref _TintEffect); set => SetProperty(ref _TintEffect, value);
  }
  private TintEffect? _TintEffect;

  /// <summary>
  /// List of extensions for the blip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipExtensionList))]
  public BlipExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList); 
    set => SetProperty(ref _ExtensionList, value);
  }
  private BlipExtensionList? _ExtensionList;

}