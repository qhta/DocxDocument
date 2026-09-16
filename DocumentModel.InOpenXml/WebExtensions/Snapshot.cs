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
public class Snapshot: ModelElement<DXO13WE.Snapshot>
{
  /// <summary>
  /// Specifies the relationship identifier for embedded image data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.Snapshot.Embed))]
  public string? Embed
  {
    get => GetProperty(ref _Embed, GetBackstageObject()?.Embed);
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
    get => GetProperty(ref _Link, GetBackstageObject()?.Link);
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
    get => GetProperty(ref _CompressionState, GetBackstageObject()?.CompressionState);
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
    get => GetElement(ref _AlphaBiLevel, GetBackstageObject(), typeof(DXD.AlphaBiLevel));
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
    get => GetElement(ref _AlphaCeiling, GetBackstageObject(), typeof(DXD.AlphaCeiling));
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
    get => GetElement(ref _AlphaFloor, GetBackstageObject(), typeof(DXD.AlphaFloor));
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
    get => GetElement(ref _AlphaInverse, GetBackstageObject(), typeof(DXD.AlphaInverse));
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
    get => GetElement(ref _AlphaModulationEffect, GetBackstageObject(), typeof(DXD.AlphaModulationEffect));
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
    get => GetElement(ref _AlphaModulationFixed, GetBackstageObject(), typeof(DXD.AlphaModulationFixed));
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
    get => GetElement(ref _AlphaReplace, GetBackstageObject(), typeof(DXD.AlphaReplace));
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
    get => GetElement(ref _BiLevel, GetBackstageObject(), typeof(DXD.BiLevel));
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
    get => GetElement(ref _Blur, GetBackstageObject(), typeof(DXD.Blur));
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
    get => GetElement(ref _ColorChange, GetBackstageObject(), typeof(DXD.ColorChange));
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
    get => GetElement(ref _ColorReplacement, GetBackstageObject(), typeof(DXD.ColorReplacement));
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
    get => GetElement(ref _Duotone, GetBackstageObject(), typeof(DXD.Duotone));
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
    get => GetElement(ref _FillOverlay, GetBackstageObject(), typeof(DXD.FillOverlay));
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
    get => GetElement(ref _Grayscale, GetBackstageObject(), typeof(DXD.Grayscale));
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
    get => GetElement(ref _Hsl, GetBackstageObject(), typeof(DXD.Hsl));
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
    get => GetElement(ref _LuminanceEffect, GetBackstageObject(), typeof(DXD.LuminanceEffect));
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
    get => GetElement(ref _TintEffect, GetBackstageObject(), typeof(DXD.TintEffect));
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
    get => GetElement(ref _BlipExtensionList, GetBackstageObject(), typeof(DXD.BlipExtensionList));
    set => SetProperty(ref _BlipExtensionList, value);
  }
  private DMD.BlipExtensionList? _BlipExtensionList;
}

