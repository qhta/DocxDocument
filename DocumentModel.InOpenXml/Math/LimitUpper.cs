namespace DocumentModel.Math;
/// <summary>
///   This element specifies the Upper-Limit object, consisting of text on the baseline and reduced-size text immediately above it.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.Limit</description></item>
/// <item><description>DocumentModel.Math.LimitUpperProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.LimitUpper))]
[DataContract]
[XmlRoot("LimitUpper", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Base))]
[ChildOf(typeof(Degree))]
[ChildOf(typeof(Denominator))]
[ChildOf(typeof(FunctionName))]
[ChildOf(typeof(Limit))]
[ChildOf(typeof(Numerator))]
[ChildOf(typeof(OfficeMath))]
[ChildOf(typeof(SubArgument))]
[ChildOf(typeof(SuperArgument))]
[ChildOf(typeof(DMW.BidirectionalEmbedding))]
[ChildOf(typeof(DMW.BidirectionalOverride))]
[ChildOf(typeof(DMW.Hyperlink))]
[ChildOf(typeof(DMW.HyperlinkRuby))]
[ChildOf(typeof(DMW.Paragraph))]
[ChildOf(typeof(DMW.RubyBase))]
[ChildOf(typeof(DMW.RunTrackChangeType))]
[ChildOf(typeof(DMW.SimpleField))]
[ChildOf(typeof(DMW.SimpleFieldRuby))]
public partial class LimitUpper : ModelElement<DXM.LimitUpper>, ICommonMathContent
{
  /// <summary>
  ///   Upper Limit Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitUpper.LimitUpperProperties))]
  public LimitUpperProperties? LimitUpperProperties
  {
    get => GetProperty<LimitUpperProperties>(ref _LimitUpperProperties, GetBackstageObject()?.LimitUpperProperties);
    set => SetProperty(ref _LimitUpperProperties, value);
  }
  private LimitUpperProperties? _LimitUpperProperties;

  /// <summary>
  ///   Specifies the argument of limit-upper function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitUpper.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;

  /// <summary>
  ///   Limit (Upper).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitUpper.Limit))]
  public Limit? Limit
  {
    get => GetProperty<Limit>(ref _Limit, GetBackstageObject()?.Limit);
    set => SetProperty(ref _Limit, value);
  }
  private Limit? _Limit;
}
