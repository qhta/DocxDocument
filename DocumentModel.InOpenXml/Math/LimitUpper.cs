namespace DocumentModel.Math;
/// <summary>
///   This element specifies the Upper-Limit object, consisting of text on the baseline and reduced-size text immediately above it.
/// </summary>
[OpenXmlType(typeof(DXM.LimitUpper))]
[DataContract]
[XmlRoot("LimitUpper", Namespace = "DocumentModel.Math")]
public partial class LimitUpper : ModelElement<DXM.LimitUpper>, ICommonMathContent
{
  /// <summary>
  ///   Upper Limit Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitUpper.LimitUpperProperties))]
  public LimitUpperProperties? LimitUpperProperties { get => _LimitUpperProperties ??= (LimitUpperProperties?)GetProperty<LimitUpperProperties?>(GetBackstageElement()?.LimitUpperProperties); set => UpdateField(ref _LimitUpperProperties, value, nameof(LimitUpperProperties)); }
  private LimitUpperProperties? _LimitUpperProperties;

  /// <summary>
  ///   Specifies the argument of limit-upper function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitUpper.Base))]
  public Base? Base { get => _Base ??= (Base?)GetProperty<Base?>(GetBackstageElement()?.Base); set => UpdateField(ref _Base, value, nameof(Base)); }
  private Base? _Base;

  /// <summary>
  ///   Limit (Upper).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitUpper.Limit))]
  public Limit? Limit { get => _Limit ??= (Limit?)GetProperty<Limit?>(GetBackstageElement()?.Limit); set => UpdateField(ref _Limit, value, nameof(Limit)); }
  private Limit? _Limit;
}