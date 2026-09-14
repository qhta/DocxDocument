namespace DocumentModel.Math;

/// <summary>
///   This element specifies the accent function, consisting of a base and a combining diacritical mark. 
///   If AccentProperties is omitted, the default accent is U+0302 (COMBINING CIRCUMFLEX ACCENT).
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.AccentProperties</description></item>
/// <item><description>DocumentModel.Math.Base</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Accent))]
[DataContract]
[XmlRoot("Accent", Namespace = "DocumentModel.Math")]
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
public partial class Accent : ModelElement<DXM.Accent>, ICommonMathContent
{
  /// <summary>
  ///   Specifies formatting properties of accent function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Accent.AccentProperties))]
  public AccentProperties? AccentProperties
  {
    get => GetProperty<AccentProperties>(ref _AccentProperties, GetBackstageObject()?.AccentProperties);
    set => SetProperty(ref _AccentProperties, value);
  }
  private AccentProperties? _AccentProperties;

  /// <summary>
  ///   Specifies the argument of accent function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Accent.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
