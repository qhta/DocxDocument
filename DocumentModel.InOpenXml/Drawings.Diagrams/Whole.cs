namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Whole E2O Formatting.
/// </summary>
[OpenXmlType(typeof(DXDD.Whole))]
[DataContract]
[XmlRoot("Whole", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Whole : ModelElement<DXDD.Whole>
{
  /// <summary>
  ///   Outline.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Whole.Outline))]
  public LineProperties? Outline
  {
    get => GetProperty<LineProperties>(ref _Outline, GetBackstageElement()?.Outline);
    set => UpdateField(ref _Outline, value);
  }
  private LineProperties? _Outline;

  /// <summary>
  /// Effect List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement<EffectList, DXD.EffectList>(ref _EffectList, GetBackstageElement());
    set => UpdateField(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  /// Effect Dag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement<EffectDag, DXD.EffectDag>(ref _EffectDag, GetBackstageElement());
    set => UpdateField(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;
}