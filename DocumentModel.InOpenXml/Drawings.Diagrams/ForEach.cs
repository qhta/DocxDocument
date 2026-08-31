namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   For Each.
/// </summary>
[OpenXmlType(typeof(DXDD.ForEach))]
[DataContract]
[XmlRoot("ForEach", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ForEach : ModelElement<DXDD.ForEach>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Name))]
  public string? Name
  {
    get => _Name ??= (string?)GetProperty<string?>(GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value, nameof(Name));
  }
  private string? _Name;

  /// <summary>
  ///   Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Reference))]
  public string? Reference
  {
    get => _Reference ??= (string?)GetProperty<string?>(GetBackstageElement()?.Reference);
    set => UpdateField(ref _Reference, value, nameof(Reference));
  }
  private string? _Reference;

  /// <summary>
  ///   Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Axis))]
  public List<AxisType>? Axis
  {
    get => _Axis ??= (List<AxisType>?)GetProperty<List<AxisType>?>(GetBackstageElement()?.Axis);
    set => UpdateField(ref _Axis, value, nameof(Axis));
  }
  private List<AxisType>? _Axis;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.PointType))]
  public List<ElementType>? PointType
  {
    get => _PointType ??= (List<ElementType>?)GetProperty<List<ElementType>?>(GetBackstageElement()?.PointType);
    set => UpdateField(ref _PointType, value, nameof(PointType));
  }
  private List<ElementType>? _PointType;

  /// <summary>
  ///   Hide Last Transition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.HideLastTrans))]
  public Boolean? HideLastTrans
  {
    get => _HideLastTrans ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.HideLastTrans);
    set => UpdateField(ref _HideLastTrans, value, nameof(HideLastTrans));
  }
  private Boolean? _HideLastTrans;

  /// <summary>
  ///   Start
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Start))]
  public Int32? Start
  {
    get => _Start ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Start);
    set => UpdateField(ref _Start, value, nameof(Start));
  }
  private Int32? _Start;

  /// <summary>
  ///   Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Count))]
  public UInt32? Count
  {
    get => _Count ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Count);
    set => UpdateField(ref _Count, value, nameof(Count));
  }
  private UInt32? _Count;

  /// <summary>
  ///   Step
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Step))]
  public Int32? Step
  {
    get => _Step ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Step);
    set => UpdateField(ref _Step, value, nameof(Step));
  }
  private Int32? _Step;

  /// <summary>
  /// Algorithm.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Algorithm))]
  public Algorithm? Algorithm
  {
    get => _Algorithm ??= GetElement<Algorithm, DXDD.Algorithm>(GetBackstageElement());
    set => UpdateField(ref _Algorithm, value, nameof(Algorithm));
  }
  private Algorithm? _Algorithm;

  /// <summary>
  /// Shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Shape))]
  public Shape? Shape
  {
    get => _Shape ??= GetElement<Shape, DXDD.Shape>(GetBackstageElement());
    set => UpdateField(ref _Shape, value, nameof(Shape));
  }
  private Shape? _Shape;

  /// <summary>
  /// Presentation Of.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.PresentationOf))]
  public PresentationOf? PresentationOf
  {
    get => _PresentationOf ??= GetElement<PresentationOf, DXDD.PresentationOf>(GetBackstageElement());
    set => UpdateField(ref _PresentationOf, value, nameof(PresentationOf));
  }
  private PresentationOf? _PresentationOf;

  /// <summary>
  /// Constraints.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Constraints))]
  public Constraints? Constraints
  {
    get => _Constraints ??= GetElement<Constraints, DXDD.Constraints>(GetBackstageElement());
    set => UpdateField(ref _Constraints, value, nameof(Constraints));
  }
  private Constraints? _Constraints;

  /// <summary>
  /// Rule List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.RuleList))]
  public RuleList? RuleList
  {
    get => _RuleList ??= GetElement<RuleList, DXDD.RuleList>(GetBackstageElement());
    set => UpdateField(ref _RuleList, value, nameof(RuleList));
  }
  private RuleList? _RuleList;

  /// <summary>
  /// Child For Each.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ForEach))]
  public ForEach? ChildForEach
  {
    get => _ChildForEach ??= GetElement<ForEach, DXDD.ForEach>(GetBackstageElement());
    set => UpdateField(ref _ChildForEach, value, nameof(ChildForEach));
  }
  private ForEach? _ChildForEach;

  /// <summary>
  /// Layout Node.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.LayoutNode))]
  public LayoutNode? LayoutNode
  {
    get => _LayoutNode ??= GetElement<LayoutNode, DXDD.LayoutNode>(GetBackstageElement());
    set => UpdateField(ref _LayoutNode, value, nameof(LayoutNode));
  }
  private LayoutNode? _LayoutNode;

  /// <summary>
  /// Choose.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Choose))]
  public Choose? Choose
  {
    get => _Choose ??= GetElement<Choose, DXDD.Choose>(GetBackstageElement());
    set => UpdateField(ref _Choose, value, nameof(Choose));
  }
  private Choose? _Choose;

  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= GetElement<IExtensionList, DXDD.ExtensionList>(GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }
  private IExtensionList? _ExtensionList;
}