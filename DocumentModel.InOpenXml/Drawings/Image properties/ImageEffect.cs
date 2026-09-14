namespace DocumentModel.Drawings;

/// <summary>
/// Represents an image effect, including visibility, a variety of artistic effects, image adjustments, and extension options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ArtisticBlur</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticCement</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticChalkSketch</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticCrisscrossEtching</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticCutout</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticFilmGrain</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticGlass</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticGlowDiffused</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticGlowEdges</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticLightScreen</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticLineDrawing</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticMarker</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticMosaicBubbles</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticPaintBrush</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticPaintStrokes</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticPastelsSmooth</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticPencilGrayscale</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticPencilSketch</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticPhotocopy</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticPlasticWrap</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticTexturizer</description></item>
/// <item><description>DocumentModel.Drawings.ArtisticWatercolorSponge</description></item>
/// <item><description>DocumentModel.Drawings.BackgroundRemoval</description></item>
/// <item><description>DocumentModel.Drawings.BrightnessContrast</description></item>
/// <item><description>DocumentModel.Drawings.ColorTemperature</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10D.ImageEffect))]
[DataContract]
[XmlRoot("ImageEffect", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageLayer))]
public partial class ImageEffect: ModelElement<DXO10D.ImageEffect>
{
  /// <summary>
  /// Gets or sets a value indicating whether the effect is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.Visible))]
  public bool? Visible
  {
    get => GetProperty<bool>(ref _Visible, GetBackstageObject()?.Visible);
    set => SetProperty(ref _Visible, value);
  }
  private bool? _Visible;

  /// <summary>
  /// Artistic blur effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticBlur))]
  public ArtisticBlur? ArtisticBlur
  {
    get => GetProperty<ArtisticBlur>(ref _ArtisticBlur, GetBackstageObject()?.ArtisticBlur);
    set => SetProperty(ref _ArtisticBlur, value);
  }
  private ArtisticBlur? _ArtisticBlur;

  /// <summary>
  /// Artistic cement effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticCement))]
  public ArtisticCement? ArtisticCement
  {
    get => GetProperty<ArtisticCement>(ref _ArtisticCement, GetBackstageObject()?.ArtisticCement);
    set => SetProperty(ref _ArtisticCement, value);
  }
  private ArtisticCement? _ArtisticCement;

  /// <summary>
  /// Artistic chalk sketch effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticChalkSketch))]
  public ArtisticChalkSketch? ArtisticChalkSketch
  {
    get => GetProperty<ArtisticChalkSketch>(ref _ArtisticChalkSketch, GetBackstageObject()?.ArtisticChalkSketch);
    set => SetProperty(ref _ArtisticChalkSketch, value);
  }
  private ArtisticChalkSketch? _ArtisticChalkSketch;

  /// <summary>
  /// Artistic crisscross etching effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticCrisscrossEtching))]
  public ArtisticCrisscrossEtching? ArtisticCrisscrossEtching
  {
    get => GetProperty<ArtisticCrisscrossEtching>(ref _ArtisticCrisscrossEtching, GetBackstageObject()?.ArtisticCrisscrossEtching);
    set => SetProperty(ref _ArtisticCrisscrossEtching, value);
  }
  private ArtisticCrisscrossEtching? _ArtisticCrisscrossEtching;

  /// <summary>
  /// Artistic cutout effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticCutout))]
  public ArtisticCutout? ArtisticCutout
  {
    get => GetProperty<ArtisticCutout>(ref _ArtisticCutout, GetBackstageObject()?.ArtisticCutout);
    set => SetProperty(ref _ArtisticCutout, value);
  }
  private ArtisticCutout? _ArtisticCutout;

  /// <summary>
  /// Artistic film grain effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticFilmGrain))]
  public ArtisticFilmGrain? ArtisticFilmGrain
  {
    get => GetProperty<ArtisticFilmGrain>(ref _ArtisticFilmGrain, GetBackstageObject()?.ArtisticFilmGrain);
    set => SetProperty(ref _ArtisticFilmGrain, value);
  }
  private ArtisticFilmGrain? _ArtisticFilmGrain;

  /// <summary>
  /// Artistic glass effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticGlass))]
  public ArtisticGlass? ArtisticGlass
  {
    get => GetProperty<ArtisticGlass>(ref _ArtisticGlass, GetBackstageObject()?.ArtisticGlass);
    set => SetProperty(ref _ArtisticGlass, value);
  }
  private ArtisticGlass? _ArtisticGlass;

  /// <summary>
  /// Artistic diffused glow effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticGlowDiffused))]
  public ArtisticGlowDiffused? ArtisticGlowDiffused
  {
    get => GetProperty<ArtisticGlowDiffused>(ref _ArtisticGlowDiffused, GetBackstageObject()?.ArtisticGlowDiffused);
    set => SetProperty(ref _ArtisticGlowDiffused, value);
  }
  private ArtisticGlowDiffused? _ArtisticGlowDiffused;

  /// <summary>
  /// Artistic glow edges effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticGlowEdges))]
  public ArtisticGlowEdges? ArtisticGlowEdges
  {
    get => GetProperty<ArtisticGlowEdges>(ref _ArtisticGlowEdges, GetBackstageObject()?.ArtisticGlowEdges);
    set => SetProperty(ref _ArtisticGlowEdges, value);
  }
  private ArtisticGlowEdges? _ArtisticGlowEdges;

  /// <summary>
  /// Artistic light screen effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticLightScreen))]
  public ArtisticLightScreen? ArtisticLightScreen
  {
    get => GetProperty<ArtisticLightScreen>(ref _ArtisticLightScreen, GetBackstageObject()?.ArtisticLightScreen);
    set => SetProperty(ref _ArtisticLightScreen, value);
  }
  private ArtisticLightScreen? _ArtisticLightScreen;

  /// <summary>
  /// Artistic line drawing effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticLineDrawing))]
  public ArtisticLineDrawing? ArtisticLineDrawing
  {
    get => GetProperty<ArtisticLineDrawing>(ref _ArtisticLineDrawing, GetBackstageObject()?.ArtisticLineDrawing);
    set => SetProperty(ref _ArtisticLineDrawing, value);
  }
  private ArtisticLineDrawing? _ArtisticLineDrawing;

  /// <summary>
  /// Artistic marker effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticMarker))]
  public ArtisticMarker? ArtisticMarker
  {
    get => GetProperty<ArtisticMarker>(ref _ArtisticMarker, GetBackstageObject()?.ArtisticMarker);
    set => SetProperty(ref _ArtisticMarker, value);
  }
  private ArtisticMarker? _ArtisticMarker;

  /// <summary>
  /// Artistic mosaic bubbles effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticMosaicBubbles))]
  public ArtisticMosaicBubbles? ArtisticMosaicBubbles
  {
    get => GetProperty<ArtisticMosaicBubbles>(ref _ArtisticMosaicBubbles, GetBackstageObject()?.ArtisticMosaicBubbles);
    set => SetProperty(ref _ArtisticMosaicBubbles, value);
  }
  private ArtisticMosaicBubbles? _ArtisticMosaicBubbles;

  /// <summary>
  /// Artistic paint strokes effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPaintStrokes))]
  public ArtisticPaintStrokes? ArtisticPaintStrokes
  {
    get => GetProperty<ArtisticPaintStrokes>(ref _ArtisticPaintStrokes, GetBackstageObject()?.ArtisticPaintStrokes);
    set => SetProperty(ref _ArtisticPaintStrokes, value);
  }
  private ArtisticPaintStrokes? _ArtisticPaintStrokes;

  /// <summary>
  /// Artistic paint brush effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPaintBrush))]
  public ArtisticPaintBrush? ArtisticPaintBrush
  {
    get => GetProperty<ArtisticPaintBrush>(ref _ArtisticPaintBrush, GetBackstageObject()?.ArtisticPaintBrush);
    set => SetProperty(ref _ArtisticPaintBrush, value);
  }
  private ArtisticPaintBrush? _ArtisticPaintBrush;

  /// <summary>
  /// Artistic pastels smooth effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPastelsSmooth))]
  public ArtisticPastelsSmooth? ArtisticPastelsSmooth
  {
    get => GetProperty<ArtisticPastelsSmooth>(ref _ArtisticPastelsSmooth, GetBackstageObject()?.ArtisticPastelsSmooth);
    set => SetProperty(ref _ArtisticPastelsSmooth, value);
  }
  private ArtisticPastelsSmooth? _ArtisticPastelsSmooth;

  /// <summary>
  /// Artistic pencil grayscale effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPencilGrayscale))]
  public ArtisticPencilGrayscale? ArtisticPencilGrayscale
  {
    get => GetProperty<ArtisticPencilGrayscale>(ref _ArtisticPencilGrayscale, GetBackstageObject()?.ArtisticPencilGrayscale);
    set => SetProperty(ref _ArtisticPencilGrayscale, value);
  }
  private ArtisticPencilGrayscale? _ArtisticPencilGrayscale;

  /// <summary>
  /// Artistic pencil sketch effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPencilSketch))]
  public ArtisticPencilSketch? ArtisticPencilSketch
  {
    get => GetProperty<ArtisticPencilSketch>(ref _ArtisticPencilSketch, GetBackstageObject()?.ArtisticPencilSketch);
    set => SetProperty(ref _ArtisticPencilSketch, value);
  }
  private ArtisticPencilSketch? _ArtisticPencilSketch;

  /// <summary>
  /// Artistic photocopy effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPhotocopy))]
  public ArtisticPhotocopy? ArtisticPhotocopy
  {
    get => GetProperty<ArtisticPhotocopy>(ref _ArtisticPhotocopy, GetBackstageObject()?.ArtisticPhotocopy);
    set => SetProperty(ref _ArtisticPhotocopy, value);
  }
  private ArtisticPhotocopy? _ArtisticPhotocopy;

  /// <summary>
  /// Artistic plastic wrap effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPlasticWrap))]
  public ArtisticPlasticWrap? ArtisticPlasticWrap
  {
    get => GetProperty<ArtisticPlasticWrap>(ref _ArtisticPlasticWrap, GetBackstageObject()?.ArtisticPlasticWrap);
    set => SetProperty(ref _ArtisticPlasticWrap, value);
  }
  private ArtisticPlasticWrap? _ArtisticPlasticWrap;

  /// <summary>
  /// Artistic texturizer effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticTexturizer))]
  public ArtisticTexturizer? ArtisticTexturizer
  {
    get => GetProperty<ArtisticTexturizer>(ref _ArtisticTexturizer, GetBackstageObject()?.ArtisticTexturizer);
    set => SetProperty(ref _ArtisticTexturizer, value);
  }
  private ArtisticTexturizer? _ArtisticTexturizer;

  /// <summary>
  /// Artistic watercolor sponge effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticWatercolorSponge))]
  public ArtisticWatercolorSponge? ArtisticWatercolorSponge
  {
    get => GetProperty<ArtisticWatercolorSponge>(ref _ArtisticWatercolorSponge, GetBackstageObject()?.ArtisticWatercolorSponge);
    set => SetProperty(ref _ArtisticWatercolorSponge, value);
  }
  private ArtisticWatercolorSponge? _ArtisticWatercolorSponge;

  /// <summary>
  /// Background removal effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.BackgroundRemoval))]
  public BackgroundRemoval? BackgroundRemoval
  {
    get => GetProperty<BackgroundRemoval>(ref _BackgroundRemoval, GetBackstageObject()?.BackgroundRemoval);
    set => SetProperty(ref _BackgroundRemoval, value);
  }
  private BackgroundRemoval? _BackgroundRemoval;

  /// <summary>
  /// Brightness and contrast adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.BrightnessContrast))]
  public BrightnessContrast? BrightnessContrast
  {
    get => GetProperty<BrightnessContrast>(ref _BrightnessContrast, GetBackstageObject()?.BrightnessContrast);
    set => SetProperty(ref _BrightnessContrast, value);
  }
  private BrightnessContrast? _BrightnessContrast;

  /// <summary>
  /// Color temperature adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ColorTemperature))]
  public ColorTemperature? ColorTemperature
  {
    get => GetProperty<ColorTemperature>(ref _ColorTemperature, GetBackstageObject()?.ColorTemperature);
    set => SetProperty(ref _ColorTemperature, value);
  }
  private ColorTemperature? _ColorTemperature;

  /// <summary>
  /// Saturation adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.Saturation))]
  public Percentage? Saturation
  {
    get => GetProperty<Percentage>(ref _Saturation, GetBackstageObject()?.Saturation);
    set => SetProperty(ref _Saturation, value);
  }
  private Percentage? _Saturation;

  /// <summary>
  /// Sharpen or soften adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.SharpenSoften))]
  public Int32? SharpenSoften
  {
    get => GetProperty<int>(ref _SharpenSoften, GetBackstageObject()?.SharpenSoften);
    set => SetProperty(ref _SharpenSoften, value);
  }
  private Int32? _SharpenSoften;

  /// <summary>
  /// List of extensions for the image effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
