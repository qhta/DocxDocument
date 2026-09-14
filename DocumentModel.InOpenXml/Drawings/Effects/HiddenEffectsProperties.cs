namespace DocumentModel.Drawings;

/// <summary>
///   Represents hidden effects properties for a drawing element, including effect containers.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.EffectDag</description></item>
/// <item><description>DocumentModel.Drawings.EffectList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10D.HiddenEffectsProperties))]
[DataContract]
[XmlRoot("HiddenEffectsProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(ShapePropertiesExtension))]
public partial class HiddenEffectsProperties: ModelElement<DXO10D.HiddenEffectsProperties>
{
  /// <summary>
  ///   List of effects applied to the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenEffectsProperties.EffectList))]
  public EffectList? EffectList
  {
    get => GetProperty<EffectList>(ref _EffectList, GetBackstageObject()?.EffectList);
    set => SetProperty(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  ///   Effect DAG (Directed Acyclic Graph) for advanced effect composition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenEffectsProperties.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetProperty<EffectDag>(ref _EffectDag, GetBackstageObject()?.EffectDag);
    set => SetProperty(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;
}
