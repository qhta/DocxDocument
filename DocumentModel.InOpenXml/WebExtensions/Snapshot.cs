namespace DocumentModel.WebExtensions;

/// <summary>
///   Defines the Snapshot Class.
/// </summary>
[OpenXmlType(typeof(DXO13WE.Snapshot))]
[DataContract]
[XmlRoot("Snapshot", Namespace = "DocumentModel.WebExtensions")]
public class Snapshot: ModelElement<DXO13WE.Snapshot>
{
  /// <summary>
  /// Specifies the relationship identifier for embedded image data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.Snapshot.Embed))]
  public string? Embed
  {
    get => GetProperty(ref _Embed, GetBackstageElement()?.Embed);
    set => UpdateField(ref _Embed, value);
  }
  private string? _Embed;

  /// <summary>
  /// Specifies the relationship identifier for linked image data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.Snapshot.Link))]
  public string? Link
  {
    get => GetProperty(ref _Link, GetBackstageElement()?.Link);
    set => UpdateField(ref _Link, value);
  }
  private string? _Link;

  /// <summary>
  /// Specifies the compression setting applied to the image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.Snapshot.CompressionState))]
  public DMD.BlipCompression? CompressionState
  {
    get => GetProperty<DMD.BlipCompression>(ref _CompressionState, GetBackstageElement()?.CompressionState);
    set => UpdateField(ref _CompressionState, value);
  }
  private DMD.BlipCompression? _CompressionState;

  /// <summary>
  /// Specifies the alpha bi-level effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaBiLevel))]
  public DMD.AlphaBiLevel? AlphaBiLevel
  {
    get => GetElement<DMD.AlphaBiLevel?, DXD.AlphaBiLevel>(ref _AlphaBiLevel, GetBackstageElement());
    set => UpdateField(ref _AlphaBiLevel, value);
  }
  private DMD.AlphaBiLevel? _AlphaBiLevel;

  /// <summary>
  /// Specifies whether alpha values are clipped at the upper bound.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaCeiling))]
  public bool? AlphaCeiling
  {
    get => GetElement<bool?, DXD.AlphaCeiling>(ref _AlphaCeiling, GetBackstageElement());
    set => UpdateField(ref _AlphaCeiling, value);
  }
  private bool? _AlphaCeiling;

  /// <summary>
  /// Specifies whether alpha values are clipped at the lower bound.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaFloor))]
  public bool? AlphaFloor
  {
    get => GetElement<bool?, DXD.AlphaFloor>(ref _AlphaFloor, GetBackstageElement());
    set => UpdateField(ref _AlphaFloor, value);
  }
  private bool? _AlphaFloor;

  /// <summary>
  /// Specifies the alpha inversion effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaInverse))]
  public DMD.AlphaInverse? AlphaInverse
  {
    get => GetElement<DMD.AlphaInverse?, DXD.AlphaInverse>(ref _AlphaInverse, GetBackstageElement());
    set => UpdateField(ref _AlphaInverse, value);
  }
  private DMD.AlphaInverse? _AlphaInverse;

  /// <summary>
  /// Specifies the alpha modulation effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaModulationEffect))]
  public DMD.AlphaModulationEffect? AlphaModulationEffect
  {
    get => GetElement<DMD.AlphaModulationEffect?, DXD.AlphaModulationEffect>(ref _AlphaModulationEffect, GetBackstageElement());
    set => UpdateField(ref _AlphaModulationEffect, value);
  }
  private DMD.AlphaModulationEffect? _AlphaModulationEffect;

  /// <summary>
  /// Specifies the fixed alpha modulation effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaModulationFixed))]
  public DMD.AlphaModulationFixed? AlphaModulationFixed
  {
    get => GetElement<DMD.AlphaModulationFixed?, DXD.AlphaModulationFixed>(ref _AlphaModulationFixed, GetBackstageElement());
    set => UpdateField(ref _AlphaModulationFixed, value);
  }
  private DMD.AlphaModulationFixed? _AlphaModulationFixed;

  /// <summary>
  /// Specifies the alpha replacement effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaReplace))]
  public DMD.AlphaReplace? AlphaReplace
  {
    get => GetElement<DMD.AlphaReplace?, DXD.AlphaReplace>(ref _AlphaReplace, GetBackstageElement());
    set => UpdateField(ref _AlphaReplace, value);
  }
  private DMD.AlphaReplace? _AlphaReplace;

  /// <summary>
  /// Specifies the bi-level effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BiLevel))]
  public DMD.BiLevel? BiLevel
  {
    get => GetElement<DMD.BiLevel?, DXD.BiLevel>(ref _BiLevel, GetBackstageElement());
    set => UpdateField(ref _BiLevel, value);
  }
  private DMD.BiLevel? _BiLevel;

  /// <summary>
  /// Specifies the blur effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Blur))]
  public DMD.Blur? Blur
  {
    get => GetElement<DMD.Blur?, DXD.Blur>(ref _Blur, GetBackstageElement());
    set => UpdateField(ref _Blur, value);
  }
  private DMD.Blur? _Blur;

  /// <summary>
  /// Specifies the color change effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorChange))]
  public DMD.ColorChange? ColorChange
  {
    get => GetElement<DMD.ColorChange?, DXD.ColorChange>(ref _ColorChange, GetBackstageElement());
    set => UpdateField(ref _ColorChange, value);
  }
  private DMD.ColorChange? _ColorChange;

  /// <summary>
  /// Specifies the color replacement effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorReplacement))]
  public DMD.ColorReplacement? ColorReplacement
  {
    get => GetElement<DMD.ColorReplacement?, DXD.ColorReplacement>(ref _ColorReplacement, GetBackstageElement());
    set => UpdateField(ref _ColorReplacement, value);
  }
  private DMD.ColorReplacement? _ColorReplacement;

  /// <summary>
  /// Specifies the duotone effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Duotone))]
  public DMD.Duotone? Duotone
  {
    get => GetElement<DMD.Duotone?, DXD.Duotone>(ref _Duotone, GetBackstageElement());
    set => UpdateField(ref _Duotone, value);
  }
  private DMD.Duotone? _Duotone;

  /// <summary>
  /// Specifies the fill overlay effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.FillOverlay))]
  public DMD.FillOverlay? FillOverlay
  {
    get => GetElement<DMD.FillOverlay?, DXD.FillOverlay>(ref _FillOverlay, GetBackstageElement());
    set => UpdateField(ref _FillOverlay, value);
  }
  private DMD.FillOverlay? _FillOverlay;

  /// <summary>
  /// Specifies whether grayscale rendering is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Grayscale))]
  public Boolean? Grayscale
  {
    get => GetElement<Boolean?, DXD.Grayscale>(ref _Grayscale, GetBackstageElement());
    set => UpdateField(ref _Grayscale, value);
  }
  private Boolean? _Grayscale;

  /// <summary>
  /// Specifies the hue-saturation-luminance effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Hsl))]
  public DMD.Hsl? Hsl
  {
    get => GetElement<DMD.Hsl?, DXD.Hsl>(ref _Hsl, GetBackstageElement());
    set => UpdateField(ref _Hsl, value);
  }
  private DMD.Hsl? _Hsl;

  /// <summary>
  /// Specifies the luminance effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LuminanceEffect))]
  public DMD.LuminanceEffect? LuminanceEffect
  {
    get => GetElement<DMD.LuminanceEffect?, DXD.LuminanceEffect>(ref _LuminanceEffect, GetBackstageElement());
    set => UpdateField(ref _LuminanceEffect, value);
  }
  private DMD.LuminanceEffect? _LuminanceEffect;

  /// <summary>
  /// Specifies the tint effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TintEffect))]
  public DMD.TintEffect? TintEffect
  {
    get => GetElement<DMD.TintEffect?, DXD.TintEffect>(ref _TintEffect, GetBackstageElement());
    set => UpdateField(ref _TintEffect, value);
  }
  private DMD.TintEffect? _TintEffect;

  /// <summary>
  /// Specifies the list of blip extensions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipExtensionList))]
  public DMD.BlipExtensionList? BlipExtensionList
  {
    get => GetElement<DMD.BlipExtensionList?, DXD.BlipExtensionList>(ref _BlipExtensionList, GetBackstageElement());
    set => UpdateField(ref _BlipExtensionList, value);
  }
  private DMD.BlipExtensionList? _BlipExtensionList;
}