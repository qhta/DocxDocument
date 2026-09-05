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
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Reference))]
  public string? Reference
  {
    get => GetStringProperty(ref _Reference, GetBackstageElement()?.Reference);
    set => UpdateStringField(ref _Reference, value);
  }
  private string? _Reference;

  /// <summary>
  ///   Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Axis))]
  public AxisType? Axis
  {
    get => GetValueProperty<AxisType>(ref _Axis, GetBackstageElement()?.Axis);
    set => UpdateField(ref _Axis, value);
  }
  private AxisType? _Axis;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.PointType))]
  public ElementType? PointType
  {
    get => GetValueProperty<ElementType>(ref _PointType, GetBackstageElement()?.PointType);
    set => UpdateField(ref _PointType, value);
  }
  private ElementType? _PointType;

  /// <summary>
  ///   Hide Last Transition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.HideLastTrans))]
  public Boolean? HideLastTrans
  {
    get => GetValueProperty<bool>(ref _HideLastTrans, GetBackstageElement()?.HideLastTrans);
    set => UpdateField(ref _HideLastTrans, value);
  }
  private Boolean? _HideLastTrans;

  /// <summary>
  ///   Start
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Start))]
  public Int32? Start
  {
    get => GetValueProperty<int>(ref _Start, GetBackstageElement()?.Start);
    set => UpdateField(ref _Start, value);
  }
  private Int32? _Start;

  /// <summary>
  ///   Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Count))]
  public UInt32? Count
  {
    get => GetValueProperty<uint>(ref _Count, GetBackstageElement()?.Count);
    set => UpdateField(ref _Count, value);
  }
  private UInt32? _Count;

  /// <summary>
  ///   Step
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ForEach.Step))]
  public Int32? Step
  {
    get => GetValueProperty<int>(ref _Step, GetBackstageElement()?.Step);
    set => UpdateField(ref _Step, value);
  }
  private Int32? _Step;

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
  /// Child For Each.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ForEach))]
  public ForEach? ChildForEach
  {
    get => GetElement<ForEach, DXDD.ForEach>(ref _ChildForEach, GetBackstageElement());
    set => UpdateField(ref _ChildForEach, value);
  }
  private ForEach? _ChildForEach;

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