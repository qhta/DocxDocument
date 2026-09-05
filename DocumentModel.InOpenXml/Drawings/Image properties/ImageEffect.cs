namespace DocumentModel.Drawings;

/// <summary>
/// Represents an image effect, including visibility, a variety of artistic effects, image adjustments, and extension options.
/// </summary>
[OpenXmlType(typeof(DXO10D.ImageEffect))]
[DataContract]
[XmlRoot("ImageEffect", Namespace = "DocumentModel.Drawings")]
public partial class ImageEffect: ModelElement<DXO10D.ImageEffect>, IExtendableElement
{
  /// <summary>
  /// Gets or sets a value indicating whether the effect is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.Visible))]
  public bool? Visible
  {
    get => _Visible ??= GetValueProperty<bool>(GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value, nameof(Visible));
  }

  private bool? _Visible;

  /// <summary>
  /// Artistic blur effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticBlur))]
  public ArtisticBlur? ArtisticBlur
  {
    get => GetProperty<ArtisticBlur>(ref _ArtisticBlur, GetBackstageElement()?.ArtisticBlur);
    set => UpdateField(ref _ArtisticBlur, value, nameof(ArtisticBlur));
  }

  private ArtisticBlur? _ArtisticBlur;

  /// <summary>
  /// Artistic cement effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticCement))]
  public ArtisticCement? ArtisticCement
  {
    get => GetProperty<ArtisticCement>(ref _ArtisticCement, GetBackstageElement()?.ArtisticCement);
    set => UpdateField(ref _ArtisticCement, value, nameof(ArtisticCement));
  }

  private ArtisticCement? _ArtisticCement;

  /// <summary>
  /// Artistic chalk sketch effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticChalkSketch))]
  public ArtisticChalkSketch? ArtisticChalkSketch
  {
    get => GetProperty<ArtisticChalkSketch>(ref _ArtisticChalkSketch, GetBackstageElement()?.ArtisticChalkSketch);
    set => UpdateField(ref _ArtisticChalkSketch, value, nameof(ArtisticChalkSketch));
  }

  private ArtisticChalkSketch? _ArtisticChalkSketch;

  /// <summary>
  /// Artistic crisscross etching effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticCrisscrossEtching))]
  public ArtisticCrisscrossEtching? ArtisticCrisscrossEtching
  {
    get => GetProperty<ArtisticCrisscrossEtching>(ref _ArtisticCrisscrossEtching, GetBackstageElement()?.ArtisticCrisscrossEtching);
    set => UpdateField(ref _ArtisticCrisscrossEtching, value, nameof(ArtisticCrisscrossEtching));
  }

  private ArtisticCrisscrossEtching? _ArtisticCrisscrossEtching;

  /// <summary>
  /// Artistic cutout effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticCutout))]
  public ArtisticCutout? ArtisticCutout
  {
    get => GetProperty<ArtisticCutout>(ref _ArtisticCutout, GetBackstageElement()?.ArtisticCutout);
    set => UpdateField(ref _ArtisticCutout, value, nameof(ArtisticCutout));
  }

  private ArtisticCutout? _ArtisticCutout;

  /// <summary>
  /// Artistic film grain effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticFilmGrain))]
  public ArtisticFilmGrain? ArtisticFilmGrain
  {
    get => GetProperty<ArtisticFilmGrain>(ref _ArtisticFilmGrain, GetBackstageElement()?.ArtisticFilmGrain);
    set => UpdateField(ref _ArtisticFilmGrain, value, nameof(ArtisticFilmGrain));
  }

  private ArtisticFilmGrain? _ArtisticFilmGrain;

  /// <summary>
  /// Artistic glass effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticGlass))]
  public ArtisticGlass? ArtisticGlass
  {
    get => GetProperty<ArtisticGlass>(ref _ArtisticGlass, GetBackstageElement()?.ArtisticGlass);
    set => UpdateField(ref _ArtisticGlass, value, nameof(ArtisticGlass));
  }

  private ArtisticGlass? _ArtisticGlass;

  /// <summary>
  /// Artistic diffused glow effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticGlowDiffused))]
  public ArtisticGlowDiffused? ArtisticGlowDiffused
  {
    get => GetProperty<ArtisticGlowDiffused>(ref _ArtisticGlowDiffused, GetBackstageElement()?.ArtisticGlowDiffused);
    set => UpdateField(ref _ArtisticGlowDiffused, value, nameof(ArtisticGlowDiffused));
  }

  private ArtisticGlowDiffused? _ArtisticGlowDiffused;

  /// <summary>
  /// Artistic glow edges effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticGlowEdges))]
  public ArtisticGlowEdges? ArtisticGlowEdges
  {
    get => GetProperty<ArtisticGlowEdges>(ref _ArtisticGlowEdges, GetBackstageElement()?.ArtisticGlowEdges);
    set => UpdateField(ref _ArtisticGlowEdges, value, nameof(ArtisticGlowEdges));
  }

  private ArtisticGlowEdges? _ArtisticGlowEdges;

  /// <summary>
  /// Artistic light screen effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticLightScreen))]
  public ArtisticLightScreen? ArtisticLightScreen
  {
    get => GetProperty<ArtisticLightScreen>(ref _ArtisticLightScreen, GetBackstageElement()?.ArtisticLightScreen);
    set => UpdateField(ref _ArtisticLightScreen, value, nameof(ArtisticLightScreen));
  }

  private ArtisticLightScreen? _ArtisticLightScreen;

  /// <summary>
  /// Artistic line drawing effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticLineDrawing))]
  public ArtisticLineDrawing? ArtisticLineDrawing
  {
    get => GetProperty<ArtisticLineDrawing>(ref _ArtisticLineDrawing, GetBackstageElement()?.ArtisticLineDrawing);
    set => UpdateField(ref _ArtisticLineDrawing, value, nameof(ArtisticLineDrawing));
  }

  private ArtisticLineDrawing? _ArtisticLineDrawing;

  /// <summary>
  /// Artistic marker effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticMarker))]
  public ArtisticMarker? ArtisticMarker
  {
    get => GetProperty<ArtisticMarker>(ref _ArtisticMarker, GetBackstageElement()?.ArtisticMarker);
    set => UpdateField(ref _ArtisticMarker, value, nameof(ArtisticMarker));
  }

  private ArtisticMarker? _ArtisticMarker;

  /// <summary>
  /// Artistic mosaic bubbles effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticMosaicBubbles))]
  public ArtisticMosaicBubbles? ArtisticMosaicBubbles
  {
    get => GetProperty<ArtisticMosaicBubbles>(ref _ArtisticMosaicBubbles, GetBackstageElement()?.ArtisticMosaicBubbles);
    set => UpdateField(ref _ArtisticMosaicBubbles, value, nameof(ArtisticMosaicBubbles));
  }

  private ArtisticMosaicBubbles? _ArtisticMosaicBubbles;

  /// <summary>
  /// Artistic paint strokes effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPaintStrokes))]
  public ArtisticPaintStrokes? ArtisticPaintStrokes
  {
    get => GetProperty<ArtisticPaintStrokes>(ref _ArtisticPaintStrokes, GetBackstageElement()?.ArtisticPaintStrokes);
    set => UpdateField(ref _ArtisticPaintStrokes, value, nameof(ArtisticPaintStrokes));
  }

  private ArtisticPaintStrokes? _ArtisticPaintStrokes;

  /// <summary>
  /// Artistic paint brush effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPaintBrush))]
  public ArtisticPaintBrush? ArtisticPaintBrush
  {
    get => GetProperty<ArtisticPaintBrush>(ref _ArtisticPaintBrush, GetBackstageElement()?.ArtisticPaintBrush);
    set => UpdateField(ref _ArtisticPaintBrush, value, nameof(ArtisticPaintBrush));
  }

  private ArtisticPaintBrush? _ArtisticPaintBrush;

  /// <summary>
  /// Artistic pastels smooth effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPastelsSmooth))]
  public ArtisticPastelsSmooth? ArtisticPastelsSmooth
  {
    get => GetProperty<ArtisticPastelsSmooth>(ref _ArtisticPastelsSmooth, GetBackstageElement()?.ArtisticPastelsSmooth);
    set => UpdateField(ref _ArtisticPastelsSmooth, value, nameof(ArtisticPastelsSmooth));
  }

  private ArtisticPastelsSmooth? _ArtisticPastelsSmooth;

  /// <summary>
  /// Artistic pencil grayscale effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPencilGrayscale))]
  public ArtisticPencilGrayscale? ArtisticPencilGrayscale
  {
    get => GetProperty<ArtisticPencilGrayscale>(ref _ArtisticPencilGrayscale, GetBackstageElement()?.ArtisticPencilGrayscale);
    set => UpdateField(ref _ArtisticPencilGrayscale, value, nameof(ArtisticPencilGrayscale));
  }

  private ArtisticPencilGrayscale? _ArtisticPencilGrayscale;

  /// <summary>
  /// Artistic pencil sketch effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPencilSketch))]
  public ArtisticPencilSketch? ArtisticPencilSketch
  {
    get => GetProperty<ArtisticPencilSketch>(ref _ArtisticPencilSketch, GetBackstageElement()?.ArtisticPencilSketch);
    set => UpdateField(ref _ArtisticPencilSketch, value, nameof(ArtisticPencilSketch));
  }

  private ArtisticPencilSketch? _ArtisticPencilSketch;

  /// <summary>
  /// Artistic photocopy effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPhotocopy))]
  public ArtisticPhotocopy? ArtisticPhotocopy
  {
    get => GetProperty<ArtisticPhotocopy>(ref _ArtisticPhotocopy, GetBackstageElement()?.ArtisticPhotocopy);
    set => UpdateField(ref _ArtisticPhotocopy, value, nameof(ArtisticPhotocopy));
  }

  private ArtisticPhotocopy? _ArtisticPhotocopy;

  /// <summary>
  /// Artistic plastic wrap effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticPlasticWrap))]
  public ArtisticPlasticWrap? ArtisticPlasticWrap
  {
    get => GetProperty<ArtisticPlasticWrap>(ref _ArtisticPlasticWrap, GetBackstageElement()?.ArtisticPlasticWrap);
    set => UpdateField(ref _ArtisticPlasticWrap, value, nameof(ArtisticPlasticWrap));
  }

  private ArtisticPlasticWrap? _ArtisticPlasticWrap;

  /// <summary>
  /// Artistic texturizer effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticTexturizer))]
  public ArtisticTexturizer? ArtisticTexturizer
  {
    get => GetProperty<ArtisticTexturizer>(ref _ArtisticTexturizer, GetBackstageElement()?.ArtisticTexturizer);
    set => UpdateField(ref _ArtisticTexturizer, value, nameof(ArtisticTexturizer));
  }

  private ArtisticTexturizer? _ArtisticTexturizer;

  /// <summary>
  /// Artistic watercolor sponge effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ArtisticWatercolorSponge))]
  public ArtisticWatercolorSponge? ArtisticWatercolorSponge
  {
    get => GetProperty<ArtisticWatercolorSponge>(ref _ArtisticWatercolorSponge, GetBackstageElement()?.ArtisticWatercolorSponge);
    set => UpdateField(ref _ArtisticWatercolorSponge, value, nameof(ArtisticWatercolorSponge));
  }

  private ArtisticWatercolorSponge? _ArtisticWatercolorSponge;

  /// <summary>
  /// Background removal effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.BackgroundRemoval))]
  public BackgroundRemoval? BackgroundRemoval
  {
    get => GetProperty<BackgroundRemoval>(ref _BackgroundRemoval, GetBackstageElement()?.BackgroundRemoval);
    set => UpdateField(ref _BackgroundRemoval, value, nameof(BackgroundRemoval));
  }

  private BackgroundRemoval? _BackgroundRemoval;

  /// <summary>
  /// Brightness and contrast adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.BrightnessContrast))]
  public BrightnessContrast? BrightnessContrast
  {
    get => GetProperty<BrightnessContrast>(ref _BrightnessContrast, GetBackstageElement()?.BrightnessContrast);
    set => UpdateField(ref _BrightnessContrast, value, nameof(BrightnessContrast));
  }

  private BrightnessContrast? _BrightnessContrast;

  /// <summary>
  /// Color temperature adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.ColorTemperature))]
  public ColorTemperature? ColorTemperature
  {
    get => GetProperty<ColorTemperature>(ref _ColorTemperature, GetBackstageElement()?.ColorTemperature);
    set => UpdateField(ref _ColorTemperature, value, nameof(ColorTemperature));
  }

  private ColorTemperature? _ColorTemperature;

  /// <summary>
  /// Saturation adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.Saturation))]
  public Percentage? Saturation
  {
    get => _Saturation ??= GetValueProperty<Percentage>(GetBackstageElement()?.Saturation);
    set => UpdateField(ref _Saturation, value, nameof(Saturation));
  }

  private Percentage? _Saturation;

  /// <summary>
  /// Sharpen or soften adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageEffect.SharpenSoften))]
  public Int32? SharpenSoften
  {
    get => _SharpenSoften ??= GetValueProperty<int>(GetBackstageElement()?.SharpenSoften);
    set => UpdateField(ref _SharpenSoften, value, nameof(SharpenSoften));
  }

  private Int32? _SharpenSoften;

  /// <summary>
  /// List of extensions for the image effect.
  /// </summary>
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList;
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}