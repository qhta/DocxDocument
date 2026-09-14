namespace DocumentModel.Math;
/// <summary>
///   This element specifies properties on control characters; that is, object characters that cannot be selected. 
///   Examples of control characters are n-ary operators (excluding their limits and bases), 
///   fraction bars (excluding the numerator and denominator), and grouping characters (excluding the base). 
///   ControlProperties allows formatting properties to be stored on these control characters. 
///   The control character inherits its formatting from the paragraph formatting; 
///   ControlProperties contains the formatting differences between the control character and the paragraph formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DeletedMathControl</description></item>
/// <item><description>DocumentModel.Wordprocessing.InsertedMathControl</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromMathControl</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToMathControl</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.ControlProperties))]
[DataContract]
[DirectAccess]
[XmlRoot("ControlProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(AccentProperties))]
[ChildOf(typeof(BarProperties))]
[ChildOf(typeof(Base))]
[ChildOf(typeof(BorderBoxProperties))]
[ChildOf(typeof(BoxProperties))]
[ChildOf(typeof(Degree))]
[ChildOf(typeof(DelimiterProperties))]
[ChildOf(typeof(Denominator))]
[ChildOf(typeof(EquationArrayProperties))]
[ChildOf(typeof(FractionProperties))]
[ChildOf(typeof(FunctionName))]
[ChildOf(typeof(FunctionProperties))]
[ChildOf(typeof(GroupCharProperties))]
[ChildOf(typeof(Limit))]
[ChildOf(typeof(LimitLowerProperties))]
[ChildOf(typeof(LimitUpperProperties))]
[ChildOf(typeof(MatrixProperties))]
[ChildOf(typeof(NaryProperties))]
[ChildOf(typeof(Numerator))]
[ChildOf(typeof(PhantomProperties))]
[ChildOf(typeof(PreSubSuperProperties))]
[ChildOf(typeof(RadicalProperties))]
[ChildOf(typeof(SubArgument))]
[ChildOf(typeof(SubscriptProperties))]
[ChildOf(typeof(SubSuperscriptProperties))]
[ChildOf(typeof(SuperArgument))]
[ChildOf(typeof(SuperscriptProperties))]
public partial class ControlProperties : ModelElement<DXM.ControlProperties>
{
  /// <summary>
  /// Specifies formatting differences between the control character and the paragraph formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunProperties))]
  public DMW.RunProperties? RunProperties
  {
    get
    {
      var result = GetElement<DMW.RunProperties, DXW.RunProperties>(ref _RunProperties, GetBackstageObject());
      return result;
    }
    set => SetProperty(ref _RunProperties, value);
  }
  private DMW.RunProperties? _RunProperties;

  /// <summary>
  /// Specifies revision information about inserted ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.InsertedMathControl))]
  public DMW.InsertedMathControl? InsertedMathControl
  {
    get => GetElement<DMW.InsertedMathControl, DXW.InsertedMathControl>(ref _InsertedMathControl, GetBackstageObject());
    set => SetProperty(ref _InsertedMathControl, value);
  }
  private DMW.InsertedMathControl? _InsertedMathControl;

  /// <summary>
  /// Specifies revision information about deleted ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DeletedMathControl))]
  public DMW.DeletedMathControl? DeletedMathControl
  {
    get => GetElement<DMW.DeletedMathControl, DXW.DeletedMathControl>(ref _DeletedMathControl, GetBackstageObject());
    set => SetProperty(ref _DeletedMathControl, value);
  }
  private DMW.DeletedMathControl? _DeletedMathControl;

  /// <summary>
  /// Specifies revision information about move source of ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MoveFromMathControl))]
  public DMW.MoveFromMathControl? MoveFromMathControl
  {
    get => GetElement<DMW.MoveFromMathControl, DXW.MoveFromMathControl>(ref _MoveFromMathControl, GetBackstageObject());
    set => SetProperty(ref _MoveFromMathControl, value);
  }
  private DMW.MoveFromMathControl? _MoveFromMathControl;

  /// <summary>
  /// Specifies revision information about move target of ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MoveToMathControl))]
  public DMW.MoveToMathControl? MoveToMathControl
  {
    get => GetElement<DMW.MoveToMathControl, DXW.MoveToMathControl>(ref _MoveToMathControl, GetBackstageObject());
    set => SetProperty(ref _MoveToMathControl, value);
  }
  private DMW.MoveToMathControl? _MoveToMathControl;
}
