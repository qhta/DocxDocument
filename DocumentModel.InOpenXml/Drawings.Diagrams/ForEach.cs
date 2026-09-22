namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   For Each.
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
[OpenXmlType(typeof(DXDD.ForEach))]
[DataContract]
[XmlRoot("ForEach", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DiagramChooseElse))]
[ChildOf(typeof(DiagramChooseIf))]
[ChildOf(typeof(ForEach))]
[ChildOf(typeof(LayoutNode))]
public partial class ForEach : ModelElement<DXDD.ForEach>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Reference))]
  public string? Reference
  {
    get => GetProperty(ref _Reference);
    set => SetProperty(ref _Reference, value);
  }
  private string? _Reference;

  /// <summary>
  ///   Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Axis))]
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
  [OpenXmlProperty(nameof(DXDD.ForEach.PointType))]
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
  [OpenXmlProperty(nameof(DXDD.ForEach.HideLastTrans))]
  public Boolean? HideLastTrans
  {
    get => GetProperty(ref _HideLastTrans);
    set => SetProperty(ref _HideLastTrans, value);
  }
  private Boolean? _HideLastTrans;

  /// <summary>
  ///   Start
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Start))]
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
  [OpenXmlProperty(nameof(DXDD.ForEach.Count))]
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
  [OpenXmlProperty(nameof(DXDD.ForEach.Step))]
  public Int32? Step
  {
    get => GetProperty(ref _Step);
    set => SetProperty(ref _Step, value);
  }
  private Int32? _Step;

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
  /// Child For Each.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ForEach))]
  public ForEach? ChildForEach
  {
    get => GetProperty(ref _ChildForEach);
    set => SetProperty(ref _ChildForEach, value);
  }
  private ForEach? _ChildForEach;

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

