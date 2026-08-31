namespace DocumentModel.Math;

/// <summary>
///   This element specifies the Lower-Limit object, consisting of text on the baseline 
///   and reduced-size text immediately below it. Examples of limLow include lim and max.
/// </summary>
[OpenXmlType(typeof(DXM.LimitLower))]
[DataContract]
[XmlRoot("LimitLower", Namespace = "DocumentModel.Math")]
public partial class LimitLower: ModelElement<DXM.LimitLower>, ICommonMathContent
{
  /// <summary>
  ///   Lower Limit Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitLower.LimitLowerProperties))]
  public LimitLowerProperties? LimitLowerProperties
  {
    get => _LimitLowerProperties ??= (LimitLowerProperties?)GetProperty<LimitLowerProperties?>(GetBackstageElement()?.LimitLowerProperties);
    set => UpdateField(ref _LimitLowerProperties, value, nameof(LimitLowerProperties));
  }

  private LimitLowerProperties? _LimitLowerProperties;

  /// <summary>
  ///   Specifies the argument of limit-lower function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitLower.Base))]
  public Base? Base
  {
    get => _Base ??= (Base?)GetProperty<Base?>(GetBackstageElement()?.Base);
    set => UpdateField(ref _Base, value, nameof(Base));
  }

  private Base? _Base;

  /// <summary>
  ///   Limit (lower.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitLower.Limit))]
  public Limit? Limit
  {
    get => _Limit ??= (Limit?)GetProperty<Limit?>(GetBackstageElement()?.Limit);
    set => UpdateField(ref _Limit, value, nameof(Limit));
  }

  private Limit? _Limit;
}