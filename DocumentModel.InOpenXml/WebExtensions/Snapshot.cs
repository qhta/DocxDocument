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
    get => _AlphaBiLevel;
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
    get => _AlphaCeiling;
    set => UpdateField(ref _AlphaCeiling, value);
  }

  private bool? _AlphaCeiling;

  /// <summary>
  /// Specifies whether alpha values are clipped at the lower bound.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaFloor))]
  public bool? AlphaFloor { get => _AlphaFloor; set => UpdateField(ref _AlphaFloor, value); }

  private bool? _AlphaFloor;

  /// <summary>
  /// Specifies the alpha inversion effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaInverse))]
  public DMD.AlphaInverse? AlphaInverse
  {
    get => _AlphaInverse;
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
    get => _AlphaModulationEffect;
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
    get => _AlphaModulationFixed;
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
    get => _AlphaReplace;
    set => UpdateField(ref _AlphaReplace, value);
  }

  private DMD.AlphaReplace? _AlphaReplace;

  /// <summary>
  /// Specifies the bi-level effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BiLevel))]
  public DMD.BiLevel? BiLevel { get => _BiLevel; set => UpdateField(ref _BiLevel, value); }

  private DMD.BiLevel? _BiLevel;

  /// <summary>
  /// Specifies the blur effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Blur))]
  public DMD.Blur? Blur { get => _Blur; set => UpdateField(ref _Blur, value); }

  private DMD.Blur? _Blur;

  /// <summary>
  /// Specifies the color change effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorChange))]
  public DMD.ColorChange? ColorChange
  {
    get => _ColorChange;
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
    get => _ColorReplacement;
    set => UpdateField(ref _ColorReplacement, value);
  }

  private DMD.ColorReplacement? _ColorReplacement;

  /// <summary>
  /// Specifies the duotone effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Duotone))]
  public DMD.Duotone? Duotone { get => _Duotone; set => UpdateField(ref _Duotone, value); }

  private DMD.Duotone? _Duotone;

  /// <summary>
  /// Specifies the fill overlay effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.FillOverlay))]
  public DMD.FillOverlay? FillOverlay
  {
    get => _FillOverlay;
    set => UpdateField(ref _FillOverlay, value);
  }

  private DMD.FillOverlay? _FillOverlay;

  /// <summary>
  /// Specifies whether grayscale rendering is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Grayscale))]
  public Boolean? Grayscale { get => _Grayscale; set => UpdateField(ref _Grayscale, value); }

  private Boolean? _Grayscale;

  /// <summary>
  /// Specifies the hue-saturation-luminance effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Hsl))]
  public DMD.Hsl? Hsl { get => _Hsl; set => UpdateField(ref _Hsl, value); }

  private DMD.Hsl? _Hsl;

  /// <summary>
  /// Specifies the luminance effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LuminanceEffect))]
  public DMD.LuminanceEffect? LuminanceEffect
  {
    get => _LuminanceEffect;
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
    get => _TintEffect;
    set => UpdateField(ref _TintEffect, value);
  }

  private DMD.TintEffect? _TintEffect;

  /// <summary>
  /// Specifies the list of blip extensions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DMD.BlipExtensionList))]
  public DMD.BlipExtensionList? BlipExtensionList
  {
    get => _BlipExtensionList;
    set => UpdateField(ref _BlipExtensionList, value);
  }

  private DMD.BlipExtensionList? _BlipExtensionList;
}