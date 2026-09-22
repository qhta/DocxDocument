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
    get => GetProperty(ref _Type);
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
    get => GetProperty(ref _For);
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
    get => GetProperty(ref _ForName);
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
    get => GetProperty(ref _PointType);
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
    get => GetProperty(ref _ReferenceType);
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
    get => GetProperty(ref _ReferenceFor);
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
    get => GetProperty(ref _ReferenceForName);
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
    get => GetProperty(ref _ReferencePointType);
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
    get => GetProperty(ref _Operator);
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
    get => GetProperty(ref _Val);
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
    get => GetProperty(ref _Fact);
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
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
