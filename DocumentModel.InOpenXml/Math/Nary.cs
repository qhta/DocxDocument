namespace DocumentModel.Math;

/// <summary>
///   This element specifies an n-ary object, consisting of an n-ary object, a base (or operand) and optional upper and lower limits.
///   Examples of n-ary objects are: integral, sum, product.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.NaryProperties</description></item>
/// <item><description>DocumentModel.Math.SubArgument</description></item>
/// <item><description>DocumentModel.Math.SuperArgument</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Nary))]
[DataContract]
[XmlRoot("Nary", Namespace = "DocumentModel.Math")]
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
public partial class Nary: ModelElement<DXM.Nary>, ICommonMathContent
{
  /// <summary>
  ///   n-ary Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Nary.NaryProperties))]
  public NaryProperties? NaryProperties
  {
    get => GetProperty<NaryProperties>(ref _NaryProperties, GetBackstageObject()?.NaryProperties);
    set => SetProperty(ref _NaryProperties, value);
  }
  private NaryProperties? _NaryProperties;

  /// <summary>
  ///   Lower limit (n-ary) .
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Nary.SubArgument))]
  public SubArgument? SubArgument
  {
    get => GetProperty<SubArgument>(ref _SubArgument, GetBackstageObject()?.SubArgument);
    set => SetProperty(ref _SubArgument, value);
  }
  private SubArgument? _SubArgument;

  /// <summary>
  ///   Upper limit (n-ary).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Nary.SuperArgument))]
  public SuperArgument? SuperArgument
  {
    get => GetProperty<SuperArgument>(ref _SuperArgument, GetBackstageObject()?.SuperArgument);
    set => SetProperty(ref _SuperArgument, value);
  }
  private SuperArgument? _SuperArgument;

  /// <summary>
  ///   Specifies the argument of N-ary function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Nary.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
