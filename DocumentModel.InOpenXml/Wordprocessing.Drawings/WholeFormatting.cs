using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents formatting settings that apply to an entire drawing element in a Wordprocessing document.
/// This class provides properties for configuring outline, visual effects, and effect graphs, enabling consistent and advanced appearance for the whole drawing object.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.EffectDag</description></item>
/// <item><description>DocumentModel.Drawings.EffectList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDC.WholeFormatting))]
[DataContract]
[XmlRoot("WholeFormatting", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordprocessingCanvas))]
public partial class WholeFormatting : ModelElement<DXO10WDC.WholeFormatting>
{
  /// <summary>
  /// Outline properties for the drawing element, including line style, color, and width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDC.WholeFormatting.Outline))]
  public LineProperties? Outline
  {
    get => GetProperty(ref _Outline, GetBackstageObject()?.Outline);
    set => SetProperty(ref _Outline, value);
  }
  private LineProperties? _Outline;

  /// <summary>
  /// List of visual effects applied to the drawing element, such as shadows, glows, and reflections.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement<EffectList?, DXD.EffectList>(ref _EffectList, GetBackstageObject());
    set => SetProperty(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  /// Effect DAG (Directed Acyclic Graph) for advanced effect sequencing and layering on the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement<EffectDag?, DXD.EffectDag>(ref _EffectDag, GetBackstageObject());
    set => SetProperty(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;
}
