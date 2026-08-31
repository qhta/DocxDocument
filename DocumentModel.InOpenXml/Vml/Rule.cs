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
    get => _Id ??= (string?)GetProperty<string?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  /// Specifies the rule type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.Type))]
  public RuleType? Type
  {
    get => _Type ??= (RuleType?)GetProperty<RuleType?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private RuleType? _Type;

  /// <summary>
  /// Specifies the alignment rule type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.How))]
  public Alignment? How
  {
    get => _How ??= (Alignment?)GetProperty<Alignment?>(GetBackstageElement()?.How);
    set => UpdateField(ref _How, value, nameof(How));
  }

  private Alignment? _How;

  /// <summary>
  /// Reference to the shape associated with this rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.ShapeReference))]
  public string? ShapeReference
  {
    get => _ShapeReference ??= (string?)GetProperty<string?>(GetBackstageElement()?.ShapeReference);
    set => UpdateField(ref _ShapeReference, value, nameof(ShapeReference));
  }

  private string? _ShapeReference;

  /// <summary>
  /// Proxies collection associated with this rule.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXVO.Proxy))]
  public Proxies? Proxies { get => _Proxies; set => UpdateField(ref _Proxies, value, nameof(Proxies)); }

  private Proxies? _Proxies;
}