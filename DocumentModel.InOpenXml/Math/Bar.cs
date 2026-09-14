namespace DocumentModel.Math;

/// <summary>
///   This element specifies the bar function, consisting of a base argument and an overbar or underbar, as in ÂŻa and _đť‘Ž.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.BarProperties</description></item>
/// <item><description>DocumentModel.Math.Base</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Bar))]
[DataContract]
[XmlRoot("Bar", Namespace = "DocumentModel.Math")]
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
public partial class Bar: ModelElement<DXM.Bar>, ICommonMathContent
{
  /// <summary>
  ///   Specifies formatting properties of bar function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Bar.BarProperties))]
  public BarProperties? BarProperties
  {
    get => GetProperty<BarProperties>(ref _BarProperties, GetBackstageObject()?.BarProperties);
    set => SetProperty(ref _BarProperties, value);
  }
  private BarProperties? _BarProperties;

  /// <summary>
  ///   Specifies the argument of bar function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Bar.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
