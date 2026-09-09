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
    set => SetProperty(ref _Type, value);
  }
  private Constraint? _Type;

  /// <summary>
  ///   For
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.For))]
  public ConstraintRelationship? For
  {
    get => GetProperty<ConstraintRelationship>(ref _For, GetBackstageElement()?.For);
    set => SetProperty(ref _For, value);
  }
  private ConstraintRelationship? _For;

  /// <summary>
  ///   For Typeface
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.ForName))]
  public string? ForName
  {
    get => GetProperty(ref _ForName, GetBackstageElement()?.ForName);
    set => SetProperty(ref _ForName, value);
  }
  private string? _ForName;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.PointType))]
  public ElementType? PointType
  {
    get => GetProperty<ElementType>(ref _PointType, GetBackstageElement()?.PointType);
    set => SetProperty(ref _PointType, value);
  }
  private ElementType? _PointType;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Val))]
  public Double? Val
  {
    get => GetProperty<Double>(ref _Val, GetBackstageElement()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private Double? _Val;

  /// <summary>
  ///   Factor
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Fact))]
  public Double? Fact
  {
    get => GetProperty<Double>(ref _Fact, GetBackstageElement()?.Fact);
    set => SetProperty(ref _Fact, value);
  }
  private Double? _Fact;

  /// <summary>
  ///   Max Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Rule.Max))]
  public Double? Max
  {
    get => GetProperty<Double>(ref _Max, GetBackstageElement()?.Max);
    set => SetProperty(ref _Max, value);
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
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}