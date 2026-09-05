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
    get => _Name ??= GetStringProperty(GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }

  private string? _Name;

  /// <summary>
  ///   Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Axis))]
  public AxisType? Axis
  {
    get => _Axis ??= GetValueProperty<AxisType>(GetBackstageElement()?.Axis);
    set => UpdateField(ref _Axis, value);
  }

  private AxisType? _Axis;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.PointType))]
  public ElementType? PointType
  {
    get => _PointType ??= GetValueProperty<ElementType>(GetBackstageElement()?.PointType);
    set => UpdateField(ref _PointType, value);
  }

  private ElementType? _PointType;

  /// <summary>
  ///   Hide Last Transition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.HideLastTrans))]
  public bool? HideLastTrans
  {
    get => _HideLastTrans ??= GetValueProperty<bool>(GetBackstageElement()?.HideLastTrans);
    set => UpdateField(ref _HideLastTrans, value);
  }

  private bool? _HideLastTrans;

  /// <summary>
  ///   Start
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Start))]
  public Int32? Start
  {
    get => _Start ??= GetValueProperty<int>(GetBackstageElement()?.Start);
    set => UpdateField(ref _Start, value);
  }

  private Int32? _Start;

  /// <summary>
  ///   Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Count))]
  public UInt32? Count
  {
    get => _Count ??= GetValueProperty<UInt32>(GetBackstageElement()?.Count);
    set => UpdateField(ref _Count, value);
  }

  private UInt32? _Count;

  /// <summary>
  ///   Step
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Step))]
  public Int32? Step
  {
    get => _Step ??= GetValueProperty<int>(GetBackstageElement()?.Step);
    set => UpdateField(ref _Step, value);
  }

  private Int32? _Step;

  /// <summary>
  ///   Function
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Function))]
  public Function? Function
  {
    get => _Function ??= GetValueProperty<Function>(GetBackstageElement()?.Function);
    set => UpdateField(ref _Function, value);
  }

  private Function? _Function;

  /// <summary>
  ///   Argument
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Argument))]
  public string? Argument
  {
    get => _Argument ??= GetStringProperty(GetBackstageElement()?.Argument);
    set => UpdateStringField(ref _Argument, value);
  }

  private string? _Argument;

  /// <summary>
  ///   Operator
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Operator))]
  public FunctionOperator? Operator
  {
    get => _Operator ??= GetValueProperty<FunctionOperator>(GetBackstageElement()?.Operator);
    set => UpdateField(ref _Operator, value);
  }

  private FunctionOperator? _Operator;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Val))]
  public string? Val
  {
    get => _Val ??= GetStringProperty(GetBackstageElement()?.Val);
    set => UpdateStringField(ref _Val, value);
  }

  private string? _Val;

  /// <summary>
  /// Algorithm.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Algorithm))]
  public Algorithm? Algorithm
  {
    get => GetElement<Algorithm, DXDD.Algorithm>(ref _Algorithm, GetBackstageElement());
    set => UpdateField(ref _Algorithm, value);
  }

  private Algorithm? _Algorithm;

  /// <summary>
  /// Shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Shape))]
  public Shape? Shape
  {
    get => GetElement<Shape, DXDD.Shape>(ref _Shape, GetBackstageElement());
    set => UpdateField(ref _Shape, value);
  }

  private Shape? _Shape;

  /// <summary>
  /// Presentation Of.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.PresentationOf))]
  public PresentationOf? PresentationOf
  {
    get => GetElement<PresentationOf, DXDD.PresentationOf>(ref _PresentationOf, GetBackstageElement());
    set => UpdateField(ref _PresentationOf, value);
  }

  private PresentationOf? _PresentationOf;

  /// <summary>
  /// Constraints.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Constraints))]
  public Constraints? Constraints
  {
    get => GetElement<Constraints, DXDD.Constraints>(ref _Constraints, GetBackstageElement());
    set => UpdateField(ref _Constraints, value);
  }

  private Constraints? _Constraints;

  /// <summary>
  /// Rule List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.RuleList))]
  public RuleList? RuleList
  {
    get => GetElement<RuleList, DXDD.RuleList>(ref _RuleList, GetBackstageElement());
    set => UpdateField(ref _RuleList, value);
  }

  private RuleList? _RuleList;

  /// <summary>
  /// For Each.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ForEach))]
  public ForEach? ForEach
  {
    get => GetElement<ForEach, DXDD.ForEach>(ref _ForEach, GetBackstageElement());
    set => UpdateField(ref _ForEach, value);
  }

  private ForEach? _ForEach;

  /// <summary>
  /// Layout Node.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.LayoutNode))]
  public LayoutNode? LayoutNode
  {
    get => GetElement<LayoutNode, DXDD.LayoutNode>(ref _LayoutNode, GetBackstageElement());
    set => UpdateField(ref _LayoutNode, value);
  }

  private LayoutNode? _LayoutNode;

  /// <summary>
  /// Choose.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Choose))]
  public Choose? Choose
  {
    get => GetElement<Choose, DXDD.Choose>(ref _Choose, GetBackstageElement());
    set => UpdateField(ref _Choose, value);
  }

  private Choose? _Choose;

  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}