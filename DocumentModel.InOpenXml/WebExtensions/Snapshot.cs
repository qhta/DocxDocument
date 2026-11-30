namespace DocumentModel.WebExtensions;

/// <summary>
///   Defines the Snapshot Class.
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
[OpenXmlType(typeof(DXO13WE.Snapshot))]
[DataContract]
[XmlRoot("Snapshot", Namespace = "DocumentModel.WebExtensions")]
[ChildOf(typeof(WebExtension))]
public partial class Snapshot: ModelElement<DXO13WE.Snapshot>
{
  /// <summary>
  /// Specifies the relationship identifier for embedded image data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.Snapshot.Embed))]
  public string? Embed
  {
    get => GetProperty(ref _Embed);
    set => SetProperty(ref _Embed, value);
  }
  private string? _Embed;

  /// <summary>
  /// Specifies the relationship identifier for linked image data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.Snapshot.Link))]
  public string? Link
  {
    get => GetProperty(ref _Link);
    set => SetProperty(ref _Link, value);
  }
  private string? _Link;

  /// <summary>
  /// Specifies the compression setting applied to the image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.Snapshot.CompressionState))]
  public DMD.BlipCompression? CompressionState
  {
    get => GetProperty(ref _CompressionState);
    set => SetProperty(ref _CompressionState, value);
  }
  private DMD.BlipCompression? _CompressionState;

  /// <summary>
  /// Specifies the alpha bi-level effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaBiLevel))]
  public DMD.AlphaBiLevel? AlphaBiLevel
  {
    get => GetProperty(ref _AlphaBiLevel);
    set => SetProperty(ref _AlphaBiLevel, value);
  }
  private DMD.AlphaBiLevel? _AlphaBiLevel;

  /// <summary>
  /// Specifies whether alpha values are clipped at the upper bound.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaCeiling))]
  public bool? AlphaCeiling
  {
    get => GetProperty(ref _AlphaCeiling);
    set => SetProperty(ref _AlphaCeiling, value);
  }
  private bool? _AlphaCeiling;

  /// <summary>
  /// Specifies whether alpha values are clipped at the lower bound.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaFloor))]
  public bool? AlphaFloor
  {
    get => GetProperty(ref _AlphaFloor);
    set => SetProperty(ref _AlphaFloor, value);
  }
  private bool? _AlphaFloor;

  /// <summary>
  /// Specifies the alpha inversion effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaInverse))]
  public DMD.AlphaInverse? AlphaInverse
  {
    get => GetProperty(ref _AlphaInverse);
    set => SetProperty(ref _AlphaInverse, value);
  }
  private DMD.AlphaInverse? _AlphaInverse;

  /// <summary>
  /// Specifies the alpha modulation effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaModulationEffect))]
  public DMD.AlphaModulationEffect? AlphaModulationEffect
  {
    get => GetProperty(ref _AlphaModulationEffect);
    set => SetProperty(ref _AlphaModulationEffect, value);
  }
  private DMD.AlphaModulationEffect? _AlphaModulationEffect;

  /// <summary>
  /// Specifies the fixed alpha modulation effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaModulationFixed))]
  public DMD.AlphaModulationFixed? AlphaModulationFixed
  {
    get => GetProperty(ref _AlphaModulationFixed);
    set => SetProperty(ref _AlphaModulationFixed, value);
  }
  private DMD.AlphaModulationFixed? _AlphaModulationFixed;

  /// <summary>
  /// Specifies the alpha replacement effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AlphaReplace))]
  public DMD.AlphaReplace? AlphaReplace
  {
    get => GetProperty(ref _AlphaReplace);
    set => SetProperty(ref _AlphaReplace, value);
  }
  private DMD.AlphaReplace? _AlphaReplace;

  /// <summary>
  /// Specifies the bi-level effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BiLevel))]
  public DMD.BiLevel? BiLevel
  {
    get => GetProperty(ref _BiLevel);
    set => SetProperty(ref _BiLevel, value);
  }
  private DMD.BiLevel? _BiLevel;

  /// <summary>
  /// Specifies the blur effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Blur))]
  public DMD.Blur? Blur
  {
    get => GetProperty(ref _Blur);
    set => SetProperty(ref _Blur, value);
  }
  private DMD.Blur? _Blur;

  /// <summary>
  /// Specifies the color change effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorChange))]
  public DMD.ColorChange? ColorChange
  {
    get => GetProperty(ref _ColorChange);
    set => SetProperty(ref _ColorChange, value);
  }
  private DMD.ColorChange? _ColorChange;

  /// <summary>
  /// Specifies the color replacement effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorReplacement))]
  public DMD.ColorReplacement? ColorReplacement
  {
    get => GetProperty(ref _ColorReplacement);
    set => SetProperty(ref _ColorReplacement, value);
  }
  private DMD.ColorReplacement? _ColorReplacement;

  /// <summary>
  /// Specifies the duotone effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Duotone))]
  public DMD.Duotone? Duotone
  {
    get => GetProperty(ref _Duotone);
    set => SetProperty(ref _Duotone, value);
  }
  private DMD.Duotone? _Duotone;

  /// <summary>
  /// Specifies the fill overlay effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.FillOverlay))]
  public DMD.FillOverlay? FillOverlay
  {
    get => GetProperty(ref _FillOverlay);
    set => SetProperty(ref _FillOverlay, value);
  }
  private DMD.FillOverlay? _FillOverlay;

  /// <summary>
  /// Specifies whether grayscale rendering is applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Grayscale))]
  public Boolean? Grayscale
  {
    get => GetProperty(ref _Grayscale);
    set => SetProperty(ref _Grayscale, value);
  }
  private Boolean? _Grayscale;

  /// <summary>
  /// Specifies the hue-saturation-luminance effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Hsl))]
  public DMD.Hsl? Hsl
  {
    get => GetProperty(ref _Hsl);
    set => SetProperty(ref _Hsl, value);
  }
  private DMD.Hsl? _Hsl;

  /// <summary>
  /// Specifies the luminance effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LuminanceEffect))]
  public DMD.LuminanceEffect? LuminanceEffect
  {
    get => GetProperty(ref _LuminanceEffect);
    set => SetProperty(ref _LuminanceEffect, value);
  }
  private DMD.LuminanceEffect? _LuminanceEffect;

  /// <summary>
  /// Specifies the tint effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TintEffect))]
  public DMD.TintEffect? TintEffect
  {
    get => GetProperty(ref _TintEffect);
    set => SetProperty(ref _TintEffect, value);
  }
  private DMD.TintEffect? _TintEffect;

  /// <summary>
  /// Specifies the list of blip extensions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipExtensionList))]
  public DMD.BlipExtensionList? BlipExtensionList
  {
    get => GetProperty(ref _BlipExtensionList);
    set => SetProperty(ref _BlipExtensionList, value);
  }
  private DMD.BlipExtensionList? _BlipExtensionList;
}

