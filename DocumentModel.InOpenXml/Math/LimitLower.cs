namespace DocumentModel.Math;

/// <summary>
///   This element specifies the Lower-Limit object, consisting of text on the baseline 
///   and reduced-size text immediately below it. Examples of limLow include lim and max.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.Limit</description></item>
/// <item><description>DocumentModel.Math.LimitLowerProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.LimitLower))]
[DataContract]
[XmlRoot("LimitLower", Namespace = "DocumentModel.Math")]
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
public partial class LimitLower: ModelElement<DXM.LimitLower>, ICommonMathContent
{
  /// <summary>
  ///   Lower Limit Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitLower.LimitLowerProperties))]
  public LimitLowerProperties? LimitLowerProperties
  {
    get => GetProperty<LimitLowerProperties>(ref _LimitLowerProperties, GetBackstageObject()?.LimitLowerProperties);
    set => SetProperty(ref _LimitLowerProperties, value);
  }
  private LimitLowerProperties? _LimitLowerProperties;

  /// <summary>
  ///   Specifies the argument of limit-lower function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitLower.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;

  /// <summary>
  ///   Limit (lower.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitLower.Limit))]
  public Limit? Limit
  {
    get => GetProperty<Limit>(ref _Limit, GetBackstageObject()?.Limit);
    set => SetProperty(ref _Limit, value);
  }
  private Limit? _Limit;
}
