namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Constraint.
/// </summary>
[OpenXmlType(typeof(DXDD.Constraint))]
[DataContract]
[XmlRoot("Constraint", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(Constraints))]
public partial class Constraint: ModelElement<DXDD.Constraint>
{
  /// <summary>
  ///   Constraint Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.Type))]
  public ConstraintType? Type
  {
    get => GetProperty<ConstraintType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private ConstraintType? _Type;

  /// <summary>
  ///   For
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.For))]
  public ConstraintRelationship? For
  {
    get => GetProperty<ConstraintRelationship>(ref _For, GetBackstageObject()?.For);
    set => SetProperty(ref _For, value);
  }
  private ConstraintRelationship? _For;

  /// <summary>
  ///   For Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ForName))]
  public string? ForName
  {
    get => GetProperty(ref _ForName, GetBackstageObject()?.ForName);
    set => SetProperty(ref _ForName, value);
  }
  private string? _ForName;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.PointType))]
  public ElementType? PointType
  {
    get => GetProperty<ElementType>(ref _PointType, GetBackstageObject()?.PointType);
    set => SetProperty(ref _PointType, value);
  }
  private ElementType? _PointType;

  /// <summary>
  ///   Reference Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ReferenceType))]
  public Constraint? ReferenceType
  {
    get => GetProperty<Constraint>(ref _ReferenceType, GetBackstageObject()?.ReferenceType);
    set => SetProperty(ref _ReferenceType, value);
  }
  private Constraint? _ReferenceType;

  /// <summary>
  ///   Reference For
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ReferenceFor))]
  public ConstraintRelationship? ReferenceFor
  {
    get => GetProperty<ConstraintRelationship>(ref _ReferenceFor, GetBackstageObject()?.ReferenceFor);
    set => SetProperty(ref _ReferenceFor, value);
  }
  private ConstraintRelationship? _ReferenceFor;

  /// <summary>
  ///   Reference For Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ReferenceForName))]
  public string? ReferenceForName
  {
    get => GetProperty(ref _ReferenceForName, GetBackstageObject()?.ReferenceForName);
    set => SetProperty(ref _ReferenceForName, value);
  }
  private string? _ReferenceForName;

  /// <summary>
  ///   Reference Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ReferencePointType))]
  public ElementType? ReferencePointType
  {
    get => GetProperty<ElementType>(ref _ReferencePointType, GetBackstageObject()?.ReferencePointType);
    set => SetProperty(ref _ReferencePointType, value);
  }
  private ElementType? _ReferencePointType;

  /// <summary>
  ///   Operator
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.Operator))]
  public BoolOperator? Operator
  {
    get => GetProperty<BoolOperator>(ref _Operator, GetBackstageObject()?.Operator);
    set => SetProperty(ref _Operator, value);
  }
  private BoolOperator? _Operator;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.Val))]
  public Double? Val
  {
    get => GetProperty<Double>(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private Double? _Val;

  /// <summary>
  ///   Factor
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.Fact))]
  public Double? Fact
  {
    get => GetProperty<Double>(ref _Fact, GetBackstageObject()?.Fact);
    set => SetProperty(ref _Fact, value);
  }
  private Double? _Fact;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Constraint.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}