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
    get => GetValueProperty<ConstraintType>(ref _Type, GetBackstageElement()?.Type);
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
    get => GetValueProperty<ConstraintRelationship>(ref _For, GetBackstageElement()?.For);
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
    get => GetStringProperty(ref _ForName, GetBackstageElement()?.ForName);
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
    get => GetValueProperty<ElementType>(ref _PointType, GetBackstageElement()?.PointType);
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
    get => GetValueProperty<ConstraintRelationship>(ref _ReferenceFor, GetBackstageElement()?.ReferenceFor);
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
    get => GetStringProperty(ref _ReferenceForName, GetBackstageElement()?.ReferenceForName);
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
    get => GetValueProperty<ElementType>(ref _ReferencePointType, GetBackstageElement()?.ReferencePointType);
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
    get => GetValueProperty<BoolOperator>(ref _Operator, GetBackstageElement()?.Operator);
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
    get => GetValueProperty<Double>(ref _Val, GetBackstageElement()?.Val);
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
    get => GetValueProperty<Double>(ref _Fact, GetBackstageElement()?.Fact);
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