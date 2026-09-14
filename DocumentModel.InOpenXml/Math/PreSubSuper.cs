namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties such as ctrlPr that can be stored on the Pre-Sub-Superscript objects Pre. 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.PreSubSuperProperties</description></item>
/// <item><description>DocumentModel.Math.SubArgument</description></item>
/// <item><description>DocumentModel.Math.SuperArgument</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.PreSubSuper))]
[DataContract]
[XmlRoot("PreSubSuper", Namespace = "DocumentModel.Math")]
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
public partial class PreSubSuper: ModelElement<DXM.PreSubSuper>, ICommonMathContent
{
  /// <summary>
  ///   Pre-Sub-Superscript Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuper.PreSubSuperProperties))]
  public PreSubSuperProperties? PreSubSuperProperties
  {
    get => GetProperty<PreSubSuperProperties>(ref _PreSubSuperProperties, GetBackstageObject()?.PreSubSuperProperties);
    set => SetProperty(ref _PreSubSuperProperties, value);
  }
  private PreSubSuperProperties? _PreSubSuperProperties;

  /// <summary>
  ///   Subscript (Pre-Sub-Superscript).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuper.SubArgument))]
  public SubArgument? SubArgument
  {
    get => GetProperty<SubArgument>(ref _SubArgument, GetBackstageObject()?.SubArgument);
    set => SetProperty(ref _SubArgument, value);
  }
  private SubArgument? _SubArgument;

  /// <summary>
  ///   Superscript(Pre-Sub-Superscript function).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuper.SuperArgument))]
  public SuperArgument? SuperArgument
  {
    get => GetProperty<SuperArgument>(ref _SuperArgument, GetBackstageObject()?.SuperArgument);
    set => SetProperty(ref _SuperArgument, value);
  }
  private SuperArgument? _SuperArgument;

  /// <summary>
  ///   Specifies the argument of pre-sb-super function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuper.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
