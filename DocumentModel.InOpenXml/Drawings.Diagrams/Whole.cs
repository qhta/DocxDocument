namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Whole E2O Formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.EffectDag</description></item>
/// <item><description>DocumentModel.Drawings.EffectList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.Whole))]
[DataContract]
[XmlRoot("Whole", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DataModel))]
[ChildOf(typeof(DataModelRoot))]
public partial class Whole : ModelElement<DXDD.Whole>
{
  /// <summary>
  ///   Outline.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Whole.Outline))]
  public Outline? Outline
  {
    get => GetProperty(ref _Outline, GetBackstageObject()?.Outline);
    set => SetProperty(ref _Outline, value);
  }
  private Outline? _Outline;

  /// <summary>
  /// Effect List.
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
  /// Effect Dag.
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

