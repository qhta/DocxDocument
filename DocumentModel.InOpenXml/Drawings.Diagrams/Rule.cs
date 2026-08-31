namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Rule.
/// </summary>
[OpenXmlType(typeof(DXDD.Rule))]
[DataContract]
[XmlRoot("Rule", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Rule: ModelElement<DXDD.Rule>
{
  /// <summary>
  ///   Constraint Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Type))]
  public Constraint? Type
  {
    get => _Type ??= (Constraint?)GetProperty<Constraint?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private Constraint? _Type;

  /// <summary>
  ///   For
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.For))]
  public ConstraintRelationship? For
  {
    get => _For ??= (ConstraintRelationship?)GetProperty<ConstraintRelationship?>(GetBackstageElement()?.For);
    set => UpdateField(ref _For, value, nameof(For));
  }

  private ConstraintRelationship? _For;

  /// <summary>
  ///   For Typeface
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.ForName))]
  public string? ForName
  {
    get => _ForName ??= (string?)GetProperty<string?>(GetBackstageElement()?.ForName);
    set => UpdateField(ref _ForName, value, nameof(ForName));
  }

  private string? _ForName;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.PointType))]
  public ElementType? PointType
  {
    get => _PointType ??= (ElementType?)GetProperty<ElementType?>(GetBackstageElement()?.PointType);
    set => UpdateField(ref _PointType, value, nameof(PointType));
  }

  private ElementType? _PointType;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Val))]
  public Double? Val
  {
    get => _Val ??= (Double?)GetProperty<Double?>(GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value, nameof(Val));
  }

  private Double? _Val;

  /// <summary>
  ///   Factor
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Fact))]
  public Double? Fact
  {
    get => _Fact ??= (Double?)GetProperty<Double?>(GetBackstageElement()?.Fact);
    set => UpdateField(ref _Fact, value, nameof(Fact));
  }

  private Double? _Fact;

  /// <summary>
  ///   Max Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Max))]
  public Double? Max
  {
    get => _Max ??= (Double?)GetProperty<Double?>(GetBackstageElement()?.Max);
    set => UpdateField(ref _Max, value, nameof(Max));
  }

  private Double? _Max;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}