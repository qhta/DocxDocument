namespace DocumentModel.Vml;

/// <summary>
/// Represents a VML rule, including rule type, alignment, shape reference, and proxies.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Proxy</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXVO.Rule))]
[DataContract]
[XmlRoot("Rule", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(Rules))]
public partial class Rule: ModelElement<DXVO.Rule>
{
  /// <summary>
  /// Rule identifier string.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Specifies the rule type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.Type))]
  public RuleType? Type
  {
    get => GetProperty<RuleType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private RuleType? _Type;

  /// <summary>
  /// Specifies the alignment rule type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.How))]
  public Alignment? How
  {
    get => GetProperty<Alignment>(ref _How, GetBackstageObject()?.How);
    set => SetProperty(ref _How, value);
  }
  private Alignment? _How;

  /// <summary>
  /// Reference to the shape associated with this rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Rule.ShapeReference))]
  public string? ShapeReference
  {
    get => GetProperty(ref _ShapeReference, GetBackstageObject()?.ShapeReference);
    set => SetProperty(ref _ShapeReference, value);
  }
  private string? _ShapeReference;

  /// <summary>
  /// Proxies collection associated with this rule.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXVO.Proxy))]
  public Proxies? Proxies
  {
    get => _Proxies;
    set => SetProperty(ref _Proxies, value);
  }
  private Proxies? _Proxies;
}
