namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   If.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Algorithm</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.Choose</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.Constraints</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.ForEach</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.LayoutNode</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.PresentationOf</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.RuleList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.Shape</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.DiagramChooseIf))]
[DataContract]
[XmlRoot("DiagramChooseIf", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(Choose))]
public partial class DiagramChooseIf: ModelElement<DXDD.DiagramChooseIf>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Axis))]
  public AxisType? Axis
  {
    get => GetProperty(ref _Axis);
    set => SetProperty(ref _Axis, value);
  }
  private AxisType? _Axis;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.PointType))]
  public ElementType? PointType
  {
    get => GetProperty(ref _PointType);
    set => SetProperty(ref _PointType, value);
  }
  private ElementType? _PointType;

  /// <summary>
  ///   Hide Last Transition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.HideLastTrans))]
  public bool? HideLastTrans
  {
    get => GetProperty(ref _HideLastTrans);
    set => SetProperty(ref _HideLastTrans, value);
  }
  private bool? _HideLastTrans;

  /// <summary>
  ///   Start
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Start))]
  public Int32? Start
  {
    get => GetProperty(ref _Start);
    set => SetProperty(ref _Start, value);
  }
  private Int32? _Start;

  /// <summary>
  ///   Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Count))]
  public UInt32? Count
  {
    get => GetProperty(ref _Count);
    set => SetProperty(ref _Count, value);
  }
  private UInt32? _Count;

  /// <summary>
  ///   Step
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Step))]
  public Int32? Step
  {
    get => GetProperty(ref _Step);
    set => SetProperty(ref _Step, value);
  }
  private Int32? _Step;

  /// <summary>
  ///   Function
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Function))]
  public Function? Function
  {
    get => GetProperty(ref _Function);
    set => SetProperty(ref _Function, value);
  }
  private Function? _Function;

  /// <summary>
  ///   Argument
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Argument))]
  public string? Argument
  {
    get => GetProperty(ref _Argument);
    set => SetProperty(ref _Argument, value);
  }
  private string? _Argument;

  /// <summary>
  ///   Operator
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Operator))]
  public FunctionOperator? Operator
  {
    get => GetProperty(ref _Operator);
    set => SetProperty(ref _Operator, value);
  }
  private FunctionOperator? _Operator;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseIf.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;

  /// <summary>
  /// Algorithm.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Algorithm))]
  public Algorithm? Algorithm
  {
    get => GetProperty(ref _Algorithm);
    set => SetProperty(ref _Algorithm, value);
  }
  private Algorithm? _Algorithm;

  /// <summary>
  /// Shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Shape))]
  public Shape? Shape
  {
    get => GetProperty(ref _Shape);
    set => SetProperty(ref _Shape, value);
  }
  private Shape? _Shape;

  /// <summary>
  /// Presentation Of.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.PresentationOf))]
  public PresentationOf? PresentationOf
  {
    get => GetProperty(ref _PresentationOf);
    set => SetProperty(ref _PresentationOf, value);
  }
  private PresentationOf? _PresentationOf;

  /// <summary>
  /// Constraints.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Constraints))]
  public Constraints? Constraints
  {
    get => GetProperty(ref _Constraints);
    set => SetProperty(ref _Constraints, value);
  }
  private Constraints? _Constraints;

  /// <summary>
  /// Rule List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.RuleList))]
  public RuleList? RuleList
  {
    get => GetProperty(ref _RuleList);
    set => SetProperty(ref _RuleList, value);
  }
  private RuleList? _RuleList;

  /// <summary>
  /// For Each.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ForEach))]
  public ForEach? ForEach
  {
    get => GetProperty(ref _ForEach);
    set => SetProperty(ref _ForEach, value);
  }
  private ForEach? _ForEach;

  /// <summary>
  /// Layout Node.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.LayoutNode))]
  public LayoutNode? LayoutNode
  {
    get => GetProperty(ref _LayoutNode);
    set => SetProperty(ref _LayoutNode, value);
  }
  private LayoutNode? _LayoutNode;

  /// <summary>
  /// Choose.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Choose))]
  public Choose? Choose
  {
    get => GetProperty(ref _Choose);
    set => SetProperty(ref _Choose, value);
  }
  private Choose? _Choose;

  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}

