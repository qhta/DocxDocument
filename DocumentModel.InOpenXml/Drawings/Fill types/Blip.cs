namespace DocumentModel.Drawings;
/// <summary>
/// Represents a blip (binary large image or picture), providing references and effects for embedded or linked images in a drawing.
/// </summary>
[OpenXmlType(typeof(DXD.Blip))]
[DataContract]
[XmlRoot("Blip", Namespace = "DocumentModel.Drawings")]
public partial class Blip : ModelElement<DXD.Blip>, IExtendableElement
{
  /// <summary>
  /// Gets or sets the reference to an embedded picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blip.Embed))]
  public string? Embed
  {
    get => GetProperty(ref _Embed, GetBackstageElement()?.Embed);
    set => SetProperty(ref _Embed, value);
  }
  private string? _Embed;

  /// <summary>
  /// Gets or sets the reference to a linked picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blip.Link))]
  public string? Link
  {
    get => GetProperty(ref _Link, GetBackstageElement()?.Link);
    set => SetProperty(ref _Link, value);
  }
  private string? _Link;

  /// <summary>
  /// Gets or sets the compression state for the blip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blip.CompressionState))]
  public BlipCompression? CompressionState
  {
    get => GetProperty<BlipCompression>(ref _CompressionState, GetBackstageElement()?.CompressionState);
    set => SetProperty(ref _CompressionState, value);
  }
  private BlipCompression? _CompressionState;

  /// <summary>
  /// Gets or sets the alpha bi-level effect, which applies a threshold to the alpha channel.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaBiLevel))]
  public AlphaBiLevel? AlphaBiLevel
  {
    get => GetElement<AlphaBiLevel?, DXD.AlphaBiLevel>(ref _AlphaBiLevel, GetBackstageElement());
    set => SetProperty(ref _AlphaBiLevel, value);
  }
  private AlphaBiLevel? _AlphaBiLevel;

  /// <summary>
  /// Gets or sets a value indicating whether the alpha ceiling effect is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaCeiling))]
  public bool? AlphaCeiling
  {
    get => GetElement<bool?, DXD.AlphaCeiling>(ref _AlphaCeiling, GetBackstageElement());
    set => SetProperty(ref _AlphaCeiling, value);
  }
  private bool? _AlphaCeiling;

  /// <summary>
  /// Gets or sets a value indicating whether the alpha floor effect is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaFloor))]
  public bool? AlphaFloor
  {
    get => GetElement<bool?, DXD.AlphaFloor>(ref _AlphaFloor, GetBackstageElement());
    set => SetProperty(ref _AlphaFloor, value);
  }
  private bool? _AlphaFloor;

  /// <summary>
  /// Gets or sets the alpha inverse effect, which inverts the alpha channel.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaInverse))]
  public AlphaInverse? AlphaInverse
  {
    get => GetElement<AlphaInverse?, DXD.AlphaInverse>(ref _AlphaInverse, GetBackstageElement());
    set => SetProperty(ref _AlphaInverse, value);
  }
  private AlphaInverse? _AlphaInverse;

  /// <summary>
  /// Gets or sets the alpha modulation effect, which modulates the alpha channel using an effect container.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaModulationEffect))]
  public AlphaModulationEffect? AlphaModulationEffect
  {
    get => GetElement<AlphaModulationEffect?, DXD.AlphaModulationEffect>(ref _AlphaModulationEffect, GetBackstageElement());
    set => SetProperty(ref _AlphaModulationEffect, value);
  }
  private AlphaModulationEffect? _AlphaModulationEffect;

  /// <summary>
  /// Gets or sets the alpha modulation fixed effect, which modulates the alpha channel by a fixed amount.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaModulationFixed))]
  public AlphaModulationFixed? AlphaModulationFixed
  {
    get => GetElement<AlphaModulationFixed?, DXD.AlphaModulationFixed>(ref _AlphaModulationFixed, GetBackstageElement());
    set => SetProperty(ref _AlphaModulationFixed, value);
  }
  private AlphaModulationFixed? _AlphaModulationFixed;

  /// <summary>
  /// Gets or sets the alpha replace effect, which replaces the alpha channel with a specified value.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaReplace))]
  public AlphaReplace? AlphaReplace
  {
    get => GetElement<AlphaReplace?, DXD.AlphaReplace>(ref _AlphaReplace, GetBackstageElement());
    set => SetProperty(ref _AlphaReplace, value);
  }
  private AlphaReplace? _AlphaReplace;

  /// <summary>
  /// Gets or sets the bi-level effect, which applies a threshold to the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BiLevel))]
  public BiLevel? BiLevel
  {
    get => GetElement<BiLevel?, DXD.BiLevel>(ref _BiLevel, GetBackstageElement());
    set => SetProperty(ref _BiLevel, value);
  }
  private BiLevel? _BiLevel;

  /// <summary>
  /// Gets or sets the blur effect, which applies a blur to the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Blur))]
  public Blur? Blur
  {
    get => GetElement<Blur?, DXD.Blur>(ref _Blur, GetBackstageElement());
    set => SetProperty(ref _Blur, value);
  }
  private Blur? _Blur;

  /// <summary>
  /// Gets or sets the color change effect, which modifies the colors in the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorChange))]
  public ColorChange? ColorChange
  {
    get => GetElement<ColorChange?, DXD.ColorChange>(ref _ColorChange, GetBackstageElement());
    set => SetProperty(ref _ColorChange, value);
  }
  private ColorChange? _ColorChange;

  /// <summary>
  /// Gets or sets the color replacement effect, which replaces specific colors in the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorReplacement))]
  public ColorReplacement? ColorReplacement
  {
    get => GetElement<ColorReplacement?, DXD.ColorReplacement>(ref _ColorReplacement, GetBackstageElement());
    set => SetProperty(ref _ColorReplacement, value);
  }
  private ColorReplacement? _ColorReplacement;

  /// <summary>
  /// Gets or sets the duotone effect, which applies a two-tone color effect to the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Duotone))]
  public Duotone? Duotone
  {
    get => GetElement<Duotone?, DXD.Duotone>(ref _Duotone, GetBackstageElement());
    set => SetProperty(ref _Duotone, value);
  }
  private Duotone? _Duotone;

  /// <summary>
  /// Gets or sets the fill overlay effect, which overlays a fill on the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.FillOverlay))]
  public FillOverlay? FillOverlay
  {
    get => GetElement<FillOverlay?, DXD.FillOverlay>(ref _FillOverlay, GetBackstageElement());
    set => SetProperty(ref _FillOverlay, value);
  }
  private FillOverlay? _FillOverlay;

  /// <summary>
  /// Gets or sets a value indicating whether the image is rendered in grayscale.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Grayscale))]
  public Boolean? Grayscale
  {
    get => GetElement<Boolean?, DXD.Grayscale>(ref _Grayscale, GetBackstageElement());
    set => SetProperty(ref _Grayscale, value);
  }
  private Boolean? _Grayscale;

  /// <summary>
  /// Gets or sets the HSL (Hue, Saturation, Lightness) effect applied to the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Hsl))]
  public Hsl? Hsl
  {
    get => GetElement<Hsl?, DXD.Hsl>(ref _Hsl, GetBackstageElement());
    set => SetProperty(ref _Hsl, value);
  }
  private Hsl? _Hsl;

  /// <summary>
  /// Gets or sets the luminance effect, which adjusts the brightness and contrast of the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LuminanceEffect))]
  public LuminanceEffect? LuminanceEffect
  {
    get => GetElement<LuminanceEffect?, DXD.LuminanceEffect>(ref _LuminanceEffect, GetBackstageElement());
    set => SetProperty(ref _LuminanceEffect, value);
  }
  private LuminanceEffect? _LuminanceEffect;

  /// <summary>
  /// Gets or sets the tint effect, which applies a tint to the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TintEffect))]
  public TintEffect? TintEffect
  {
    get => GetElement<TintEffect?, DXD.TintEffect>(ref _TintEffect, GetBackstageElement());
    set => SetProperty(ref _TintEffect, value);
  }
  private TintEffect? _TintEffect;

  /// <summary>
  /// List of extensions for the blip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}