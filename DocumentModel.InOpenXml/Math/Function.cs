namespace DocumentModel.Math;

/// <summary>
///   This element specifies the Function-Apply object, which consists of a function name and an argument element (e) acted upon. 
///   It is often applied using a form of linear format. 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Base</description></item>
/// <item><description>DocumentModel.Math.FunctionName</description></item>
/// <item><description>DocumentModel.Math.FunctionProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.MathFunction))]
[DataContract]
[XmlRoot("Function", Namespace = "DocumentModel.Math")]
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
public partial class Function: ModelElement<DXM.MathFunction>, ICommonMathContent
{
  /// <summary>
  ///   Function Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.MathFunction.FunctionProperties))]
  public FunctionProperties? FunctionProperties
  {
    get => GetProperty<FunctionProperties>(ref _FunctionProperties, GetBackstageObject()?.FunctionProperties);
    set => SetProperty(ref _FunctionProperties, value);
  }
  private FunctionProperties? _FunctionProperties;

  /// <summary>
  ///   Function name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.MathFunction.FunctionName))]
  public FunctionName? FunctionName
  {
    get => GetProperty<FunctionName>(ref _FunctionName, GetBackstageObject()?.FunctionName);
    set => SetProperty(ref _FunctionName, value);
  }
  private FunctionName? _FunctionName;

  /// <summary>
  ///   Specifies the argument of math function.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.MathFunction.Base))]
  public Base? Base
  {
    get => GetProperty<Base>(ref _Base, GetBackstageObject()?.Base);
    set => SetProperty(ref _Base, value);
  }
  private Base? _Base;
}
