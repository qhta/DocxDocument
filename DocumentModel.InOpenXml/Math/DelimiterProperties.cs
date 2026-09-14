namespace DocumentModel.Math;

/// <summary>
///   Specifies the properties of <see cref = "Delimiter"/>, including the enclosing and separating characters, 
///   and the properties that affect the shape of the delimiters.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.DelimiterProperties))]
[DataContract]
[XmlRoot("DelimiterProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Delimiter))]
public partial class DelimiterProperties: ModelElement<DXM.DelimiterProperties>
{
  /// <summary>
  ///   Delimiter Beginning Character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.BeginChar))]
  public string? BeginChar
  {
    get => GetProperty(ref _BeginChar, GetBackstageObject()?.BeginChar);
    set => SetProperty(ref _BeginChar, value);
  }
  private string? _BeginChar;

  /// <summary>
  ///   Delimiter Separator Character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.SeparatorChar))]
  public string? SeparatorChar
  {
    get => GetProperty(ref _SeparatorChar, GetBackstageObject()?.SeparatorChar);
    set => SetProperty(ref _SeparatorChar, value);
  }
  private string? _SeparatorChar;

  /// <summary>
  ///   Delimiter Ending Character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.EndChar))]
  public string? EndChar
  {
    get => GetProperty(ref _EndChar, GetBackstageObject()?.EndChar);
    set => SetProperty(ref _EndChar, value);
  }
  private string? _EndChar;

  /// <summary>
  ///   Allows separators to grow according to operator size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.GrowOperators))]
  public bool? GrowOperators
  {
    get => GetProperty<bool>(ref _GrowOperators, GetBackstageObject()?.GrowOperators);
    set => SetProperty(ref _GrowOperators, value);
  }
  private bool? _GrowOperators;

  /// <summary>
  ///   Specifies if delimiter are vertically centered around the delimited expression,
  ///   or they are matched to the baseline of the expression.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.Shape))]
  public ShapeDelimiter? Shape
  {
    get => GetProperty<ShapeDelimiter>(ref _Shape, GetBackstageObject()?.Shape);
    set => SetProperty(ref _Shape, value);
  }
  private ShapeDelimiter? _Shape;

  /// <summary>
  ///   Specifies formatting of delimiter object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
