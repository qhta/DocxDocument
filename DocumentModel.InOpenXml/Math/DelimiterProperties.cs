namespace DocumentModel.Math;

/// <summary>
///   Specifies the properties of <see cref = "Delimiter"/>, including the enclosing and separating characters, 
///   and the properties that affect the shape of the delimiters.
/// </summary>
[OpenXmlType(typeof(DXM.DelimiterProperties))]
[DataContract]
[XmlRoot("DelimiterProperties", Namespace = "DocumentModel.Math")]
public partial class DelimiterProperties: ModelElement<DXM.DelimiterProperties>
{
  /// <summary>
  ///   Delimiter Beginning Character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.BeginChar))]
  public string? BeginChar
  {
    get => _BeginChar ??= GetStringProperty(GetBackstageElement()?.BeginChar);
    set => UpdateStringField(ref _BeginChar, value, nameof(BeginChar));
  }

  private string? _BeginChar;

  /// <summary>
  ///   Delimiter Separator Character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.SeparatorChar))]
  public string? SeparatorChar
  {
    get => _SeparatorChar ??= GetStringProperty(GetBackstageElement()?.SeparatorChar);
    set => UpdateStringField(ref _SeparatorChar, value, nameof(SeparatorChar));
  }

  private string? _SeparatorChar;

  /// <summary>
  ///   Delimiter Ending Character.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.EndChar))]
  public string? EndChar
  {
    get => _EndChar ??= GetStringProperty(GetBackstageElement()?.EndChar);
    set => UpdateStringField(ref _EndChar, value, nameof(EndChar));
  }

  private string? _EndChar;

  /// <summary>
  ///   Allows separators to grow according to operator size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.GrowOperators))]
  public bool? GrowOperators
  {
    get => _GrowOperators ??= GetValueProperty<bool>(GetBackstageElement()?.GrowOperators);
    set => UpdateField(ref _GrowOperators, value, nameof(GrowOperators));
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
    get => _Shape ??= GetValueProperty<ShapeDelimiter>(GetBackstageElement()?.Shape);
    set => UpdateField(ref _Shape, value, nameof(Shape));
  }

  private ShapeDelimiter? _Shape;

  /// <summary>
  ///   Specifies formatting of delimiter object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.DelimiterProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }

  private ControlProperties? _ControlProperties;
}