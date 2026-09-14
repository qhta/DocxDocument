namespace DocumentModel.Math;

/// <summary>
///   Subscript Function.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.SubArgument</description></item>
/// <item><description>DocumentModel.Math.SubscriptProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Subscript))]
[DataContract]
[XmlRoot("Subscript", Namespace = "DocumentModel.Math")]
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
public partial class Subscript : ModelElement<DXM.Subscript>, ICommonMathContent
{
  /// <summary>
  ///   Subscript Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Subscript.SubscriptProperties))]
  public SubscriptProperties? SubscriptProperties
  {
    get
    {
      var result = GetProperty<SubscriptProperties>(ref _SubscriptProperties, GetBackstageObject()?.SubscriptProperties);
      return result;
    }
    set => SetProperty(ref _SubscriptProperties, value);
  }
  private SubscriptProperties? _SubscriptProperties;

  /// <summary>
  ///   Specifies the argument of subscript function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Subscript.Base))]
  public Base? Base
  {
    get
    {
      var result = GetProperty<Base>(ref _Base, GetBackstageObject()?.Base); 
      return result;
    }
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;

  /// <summary>
  ///   Subscript (Subscript function).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Subscript.SubArgument))]
  public SubArgument? SubArgument
  {
    get => GetProperty<SubArgument>(ref _SubArgument, GetBackstageObject()?.SubArgument);
    set => SetProperty(ref _SubArgument, value);
  }
  private SubArgument? _SubArgument;
}
