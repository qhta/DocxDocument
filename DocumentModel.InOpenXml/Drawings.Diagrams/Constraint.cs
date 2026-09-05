namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Constraint.
/// </summary>
[OpenXmlType(typeof(DXDD.Constraint))]
[DataContract]
[XmlRoot("Constraint", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Constraint: ModelElement<DXDD.Constraint>
{
  /// <summary>
  ///   Constraint Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.Type))]
  public ConstraintType? Type
  {
    get => _Type ??= GetValueProperty<ConstraintType>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private ConstraintType? _Type;

  /// <summary>
  ///   For
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.For))]
  public ConstraintRelationship? For
  {
    get => _For ??= GetValueProperty<ConstraintRelationship>(GetBackstageElement()?.For);
    set => UpdateField(ref _For, value);
  }

  private ConstraintRelationship? _For;

  /// <summary>
  ///   For Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ForName))]
  public string? ForName
  {
    get => _ForName ??= GetStringProperty(GetBackstageElement()?.ForName);
    set => UpdateStringField(ref _ForName, value);
  }

  private string? _ForName;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.PointType))]
  public ElementType? PointType
  {
    get => _PointType ??= GetValueProperty<ElementType>(GetBackstageElement()?.PointType);
    set => UpdateField(ref _PointType, value);
  }

  private ElementType? _PointType;

  /// <summary>
  ///   Reference Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ReferenceType))]
  public Constraint? ReferenceType
  {
    get => GetProperty<Constraint>(ref _ReferenceType, GetBackstageElement()?.ReferenceType);
    set => UpdateField(ref _ReferenceType, value);
  }

  private Constraint? _ReferenceType;

  /// <summary>
  ///   Reference For
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ReferenceFor))]
  public ConstraintRelationship? ReferenceFor
  {
    get => _ReferenceFor ??= GetValueProperty<ConstraintRelationship>(GetBackstageElement()?.ReferenceFor);
    set => UpdateField(ref _ReferenceFor, value);
  }

  private ConstraintRelationship? _ReferenceFor;

  /// <summary>
  ///   Reference For Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ReferenceForName))]
  public string? ReferenceForName
  {
    get => _ReferenceForName ??= GetStringProperty(GetBackstageElement()?.ReferenceForName);
    set => UpdateStringField(ref _ReferenceForName, value);
  }

  private string? _ReferenceForName;

  /// <summary>
  ///   Reference Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ReferencePointType))]
  public ElementType? ReferencePointType
  {
    get => _ReferencePointType ??= GetValueProperty<ElementType>(GetBackstageElement()?.ReferencePointType);
    set => UpdateField(ref _ReferencePointType, value);
  }

  private ElementType? _ReferencePointType;

  /// <summary>
  ///   Operator
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.Operator))]
  public BoolOperator? Operator
  {
    get => _Operator ??= GetValueProperty<BoolOperator>(GetBackstageElement()?.Operator);
    set => UpdateField(ref _Operator, value);
  }

  private BoolOperator? _Operator;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.Val))]
  public Double? Val
  {
    get => _Val ??= GetValueProperty<Double>(GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value);
  }

  private Double? _Val;

  /// <summary>
  ///   Factor
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.Fact))]
  public Double? Fact
  {
    get => _Fact ??= GetValueProperty<Double>(GetBackstageElement()?.Fact);
    set => UpdateField(ref _Fact, value);
  }

  private Double? _Fact;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}