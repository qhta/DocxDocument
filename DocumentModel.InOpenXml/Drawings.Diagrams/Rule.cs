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
    get => GetProperty<Constraint>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private Constraint? _Type;

  /// <summary>
  ///   For
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.For))]
  public ConstraintRelationship? For
  {
    get => GetValueProperty<ConstraintRelationship>(ref _For, GetBackstageElement()?.For);
    set => UpdateField(ref _For, value);
  }

  private ConstraintRelationship? _For;

  /// <summary>
  ///   For Typeface
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.ForName))]
  public string? ForName
  {
    get => GetStringProperty(ref _ForName, GetBackstageElement()?.ForName);
    set => UpdateStringField(ref _ForName, value);
  }

  private string? _ForName;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.PointType))]
  public ElementType? PointType
  {
    get => GetValueProperty<ElementType>(ref _PointType, GetBackstageElement()?.PointType);
    set => UpdateField(ref _PointType, value);
  }

  private ElementType? _PointType;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Val))]
  public Double? Val
  {
    get => GetValueProperty<Double>(ref _Val, GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value);
  }

  private Double? _Val;

  /// <summary>
  ///   Factor
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Fact))]
  public Double? Fact
  {
    get => GetValueProperty<Double>(ref _Fact, GetBackstageElement()?.Fact);
    set => UpdateField(ref _Fact, value);
  }

  private Double? _Fact;

  /// <summary>
  ///   Max Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Max))]
  public Double? Max
  {
    get => GetValueProperty<Double>(ref _Max, GetBackstageElement()?.Max);
    set => UpdateField(ref _Max, value);
  }

  private Double? _Max;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}