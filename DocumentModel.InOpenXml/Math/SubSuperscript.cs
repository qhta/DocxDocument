namespace DocumentModel.Math;

/// <summary>
///   Sub-Superscript Function.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.SubArgument</description></item>
/// <item><description>DocumentModel.Math.SubSuperscriptProperties</description></item>
/// <item><description>DocumentModel.Math.SuperArgument</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.SubSuperscript))]
[DataContract]
[XmlRoot("SubSuperscript", Namespace = "DocumentModel.Math")]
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
public partial class SubSuperscript: ModelElement<DXM.SubSuperscript>, ICommonMathContent
{
  /// <summary>
  ///   Sub-Superscript Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscript.SubSuperscriptProperties))]
  public SubSuperscriptProperties? SubSuperscriptProperties
  {
    get => GetProperty<SubSuperscriptProperties>(ref _SubSuperscriptProperties, GetBackstageObject()?.SubSuperscriptProperties);
    set => SetProperty(ref _SubSuperscriptProperties, value);
  }
  private SubSuperscriptProperties? _SubSuperscriptProperties;

  /// <summary>
  ///   Specifies the argument of sub-superscript function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscript.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;

  /// <summary>
  ///   Subscript (Sub-Superscript).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscript.SubArgument))]
  public SubArgument? SubArgument
  {
    get => GetProperty<SubArgument>(ref _SubArgument, GetBackstageObject()?.SubArgument);
    set => SetProperty(ref _SubArgument, value);
  }
  private SubArgument? _SubArgument;

  /// <summary>
  ///   Superscript (Sub-Superscript function).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscript.SuperArgument))]
  public SuperArgument? SuperArgument
  {
    get => GetProperty<SuperArgument>(ref _SuperArgument, GetBackstageObject()?.SuperArgument);
    set => SetProperty(ref _SuperArgument, value);
  }
  private SuperArgument? _SuperArgument;
}
