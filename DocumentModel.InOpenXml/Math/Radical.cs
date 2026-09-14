namespace DocumentModel.Math;

/// <summary>
///   This element specifies the radical object, consisting of a radical, a base e and an optional degree deg.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.Degree</description></item>
/// <item><description>DocumentModel.Math.RadicalProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Radical))]
[DataContract]
[XmlRoot("Radical", Namespace = "DocumentModel.Math")]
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
public partial class Radical: ModelElement<DXM.Radical>, ICommonMathContent
{
  /// <summary>
  ///   Radical Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Radical.RadicalProperties))]
  public RadicalProperties? RadicalProperties
  {
    get => GetProperty<RadicalProperties>(ref _RadicalProperties, GetBackstageObject()?.RadicalProperties);
    set => SetProperty(ref _RadicalProperties, value);
  }
  private RadicalProperties? _RadicalProperties;

  /// <summary>
  ///   Degree.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Radical.Degree))]
  public Degree? Degree
  {
    get => GetProperty<Degree>(ref _Degree, GetBackstageObject()?.Degree);
    set => SetProperty(ref _Degree, value);
  }
  private Degree? _Degree;

  /// <summary>
  ///   Specifies the argument of radical function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Radical.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
