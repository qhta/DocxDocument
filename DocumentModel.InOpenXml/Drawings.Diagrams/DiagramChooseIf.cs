namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   If.
/// </summary>
[OpenXmlType(typeof(DXDD.DiagramChooseIf))]
[DataContract]
[XmlRoot("DiagramChooseIf", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class DiagramChooseIf: ModelElement<DXDD.DiagramChooseIf>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Name))]
  public string? Name
  {
    get => _Name ??= (string?)GetProperty<string?>(GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  ///   Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Axis))]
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
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.PointType))]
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
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.HideLastTrans))]
  public List<Boolean>? HideLastTrans
  {
    get => _HideLastTrans ??= (List<Boolean>?)GetProperty<List<Boolean>?>(GetBackstageElement()?.HideLastTrans);
    set => UpdateField(ref _HideLastTrans, value, nameof(HideLastTrans));
  }

  private List<Boolean>? _HideLastTrans;

  /// <summary>
  ///   Start
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Start))]
  public List<Int32>? Start
  {
    get => _Start ??= (List<Int32>?)GetProperty<List<Int32>?>(GetBackstageElement()?.Start);
    set => UpdateField(ref _Start, value, nameof(Start));
  }

  private List<Int32>? _Start;

  /// <summary>
  ///   Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Count))]
  public List<UInt32>? Count
  {
    get => _Count ??= (List<UInt32>?)GetProperty<List<UInt32>?>(GetBackstageElement()?.Count);
    set => UpdateField(ref _Count, value, nameof(Count));
  }

  private List<UInt32>? _Count;

  /// <summary>
  ///   Step
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Step))]
  public List<Int32>? Step
  {
    get => _Step ??= (List<Int32>?)GetProperty<List<Int32>?>(GetBackstageElement()?.Step);
    set => UpdateField(ref _Step, value, nameof(Step));
  }

  private List<Int32>? _Step;

  /// <summary>
  ///   Function
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Function))]
  public Function? Function
  {
    get => _Function ??= (Function?)GetProperty<Function?>(GetBackstageElement()?.Function);
    set => UpdateField(ref _Function, value, nameof(Function));
  }

  private Function? _Function;

  /// <summary>
  ///   Argument
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Argument))]
  public string? Argument
  {
    get => _Argument ??= (string?)GetProperty<string?>(GetBackstageElement()?.Argument);
    set => UpdateField(ref _Argument, value, nameof(Argument));
  }

  private string? _Argument;

  /// <summary>
  ///   Operator
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Operator))]
  public FunctionOperator? Operator
  {
    get => _Operator ??= (FunctionOperator?)GetProperty<FunctionOperator?>(GetBackstageElement()?.Operator);
    set => UpdateField(ref _Operator, value, nameof(Operator));
  }

  private FunctionOperator? _Operator;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Val))]
  public string? Val
  {
    get => _Val ??= (string?)GetProperty<string?>(GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value, nameof(Val));
  }

  private string? _Val;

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
  /// For Each.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ForEach))]
  public ForEach? ForEach
  {
    get => _ForEach ??= GetElement<ForEach, DXDD.ForEach>(GetBackstageElement());
    set => UpdateField(ref _ForEach, value, nameof(ForEach));
  }

  private ForEach? _ForEach;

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