namespace DocumentModel.Vml;

/// <summary>
/// Represents a VML rule, including rule type, alignment, shape reference, and proxies.
/// </summary>
[OpenXmlType(typeof(DXVO.Rule))]
[DataContract]
[XmlRoot("Rule", Namespace = "DocumentModel.Vml")]
public partial class Rule: ModelElement<DXVO.Rule>
{
  /// <summary>
  /// Rule identifier string.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  /// Specifies the rule type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.Type))]
  public RuleType? Type
  {
    get => GetValueProperty<RuleType>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private RuleType? _Type;

  /// <summary>
  /// Specifies the alignment rule type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.How))]
  public Alignment? How
  {
    get => GetValueProperty<Alignment>(ref _How, GetBackstageElement()?.How);
    set => UpdateField(ref _How, value);
  }

  private Alignment? _How;

  /// <summary>
  /// Reference to the shape associated with this rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.ShapeReference))]
  public string? ShapeReference
  {
    get => GetStringProperty(ref _ShapeReference, GetBackstageElement()?.ShapeReference);
    set => UpdateStringField(ref _ShapeReference, value);
  }

  private string? _ShapeReference;

  /// <summary>
  /// Proxies collection associated with this rule.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXVO.Proxy))]
  public Proxies? Proxies { get => _Proxies; set => UpdateField(ref _Proxies, value); }

  private Proxies? _Proxies;
}