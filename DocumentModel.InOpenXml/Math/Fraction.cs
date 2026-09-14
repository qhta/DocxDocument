namespace DocumentModel.Math;

/// <summary>
///   This element specifies the fraction object, consisting of a numerator and denominator separated by a fraction bar. 
///   The fraction bar can be horizontal or diagonal, depending on the fraction properties. 
///   The fraction object is also used to represent the stack function, which places one element above another, with no fraction bar. .
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Denominator</description></item>
/// <item><description>DocumentModel.Math.FractionProperties</description></item>
/// <item><description>DocumentModel.Math.Numerator</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Fraction))]
[DataContract]
[XmlRoot("Fraction", Namespace = "DocumentModel.Math")]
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
public partial class Fraction: ModelElement<DXM.Fraction>, ICommonMathContent
{
  /// <summary>
  ///   Fraction Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Fraction.FractionProperties))]
  public FractionProperties? FractionProperties
  {
    get => GetProperty<FractionProperties>(ref _FractionProperties, GetBackstageObject()?.FractionProperties);
    set => SetProperty(ref _FractionProperties, value);
  }
  private FractionProperties? _FractionProperties;

  /// <summary>
  ///   Numerator.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Fraction.Numerator))]
  public Numerator? Numerator
  {
    get => GetProperty<Numerator>(ref _Numerator, GetBackstageObject()?.Numerator);
    set => SetProperty(ref _Numerator, value);
  }
  private Numerator? _Numerator;

  /// <summary>
  ///   Denominator.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Fraction.Denominator))]
  public Denominator? Denominator
  {
    get => GetProperty<Denominator>(ref _Denominator, GetBackstageObject()?.Denominator);
    set => SetProperty(ref _Denominator, value);
  }
  private Denominator? _Denominator;
}
