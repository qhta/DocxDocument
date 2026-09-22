namespace DocumentModel.Math;
/// <summary>
///   This element specifies the properties of the n-ary object.
///  These include the n-ary operator character that is used (using the chr element), 
///  the shape and height of the operator (using the grow element), 
///  the location of limits (using the limLoc element) 
///  and whether empty limits display a placeholder character or are hidden (using the subHide and supHide elements). 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.NaryProperties))]
[DataContract]
[XmlRoot("NaryProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Nary))]
public partial class NaryProperties : ModelElement<DXM.NaryProperties>
{
  /// <summary>
  ///  Specifies the n-ary operator character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.NaryProperties.AccentChar))]
  public string? AccentChar
  {
    get => GetProperty(ref _AccentChar);
    set => SetProperty(ref _AccentChar, value);
  }
  private string? _AccentChar;

  /// <summary>
  ///   Specifies the location of limits in n-ary operators. 
  ///   Limits can be either centered above and below the n-ary operator
  ///   or positioned just to the right of the operator.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.NaryProperties.LimitLocation))]
  public LimitLocation? LimitLocation
  {
    get => GetProperty(ref _LimitLocation);
    set => SetProperty(ref _LimitLocation, value);
  }
  private LimitLocation? _LimitLocation;

  /// <summary>
  ///   Specifies the growth property of n-ary operators. 
  ///   When 0 or false, n-ary operators such as integrals and summations do not grow to match the size of their operand height. 
  ///   When 1 or true, the n-ary operator grows vertically to match its operand height. 
  ///   If this property is omitted, grow is set to 0.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.NaryProperties.GrowOperators))]
  public bool? GrowOperators
  {
    get => GetProperty(ref _GrowOperators);
    set => SetProperty(ref _GrowOperators, value);
  }
  private bool? _GrowOperators;

  /// <summary>
  ///   Specifies the n-ary Hide Subscript property. 
  ///   When 1 or true, the lower limit does not appear. If this element is omitted, the lower limit appears.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.NaryProperties.HideSubArgument))]
  public bool? HideSubArgument
  {
    get => GetProperty(ref _HideSubArgument);
    set => SetProperty(ref _HideSubArgument, value);
  }
  private bool? _HideSubArgument;

  /// <summary>
  ///   Specifies the n-ary Hide Superscript property. 
  ///   When 1 or true, the upper limit does not appear. If this element is omitted, the upper limit appears.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.NaryProperties.HideSuperArgument))]
  public bool? HideSuperArgument
  {
    get => GetProperty(ref _HideSuperArgument);
    set => SetProperty(ref _HideSuperArgument, value);
  }
  private bool? _HideSuperArgument;

  /// <summary>
  ///   Specifies formatting of n-ary object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.NaryProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty(ref _ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
