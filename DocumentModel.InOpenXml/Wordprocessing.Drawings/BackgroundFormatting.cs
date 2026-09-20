using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents background formatting settings for a drawing element in a Wordprocessing document.
/// This class provides properties for configuring fill, visual effects, and effect graphs applied to the background, enabling advanced visual customization.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.EffectDag</description></item>
/// <item><description>DocumentModel.Drawings.EffectList</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.GroupFill</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDC.BackgroundFormatting))]
[DataContract]
[XmlRoot("BackgroundFormatting", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordprocessingCanvas))]
public partial class BackgroundFormatting : ModelElement<DXO10WDC.BackgroundFormatting>
{
  /// <summary>
  /// Fill settings for the background, specifying color, gradient, or pattern fills.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipFill))]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.GroupFill))]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public Fill? Fill
  {
    get => GetElement(ref _Fill, GetBackstageObject(), 
      typeof(DXD.BlipFill),
      typeof(DXD.GradientFill),
      typeof(DXD.GroupFill),
      typeof(DXD.NoFill),
      typeof(DXD.PatternFill),
      typeof(DXD.SolidFill));
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  /// List of visual effects applied to the background, such as shadows, glows, and reflections.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement(ref _EffectList, GetBackstageObject(), typeof(DXD.EffectList));
    set => SetProperty(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  /// Effect DAG (Directed Acyclic Graph) for advanced effect sequencing and layering on the background.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement(ref _EffectDag, GetBackstageObject(), typeof(DXD.EffectDag));
    set => SetProperty(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;
}
