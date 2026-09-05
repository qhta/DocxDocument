namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Layout Node.
/// </summary>
[OpenXmlType(typeof(DXDD.LayoutNode))]
[DataContract]
[XmlRoot("LayoutNode", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class LayoutNode : ModelElement<DXDD.LayoutNode>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutNode.Name))]
  public string? Name { get => _Name ??= GetStringProperty(GetBackstageElement()?.Name); set => UpdateStringField(ref _Name, value, nameof(Name)); }
  private string? _Name;

  /// <summary>
  ///   GroupStyle Label
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutNode.StyleLabel))]
  public string? StyleLabel { get => _StyleLabel ??= GetStringProperty(GetBackstageElement()?.StyleLabel); set => UpdateStringField(ref _StyleLabel, value, nameof(StyleLabel)); }
  private string? _StyleLabel;

  /// <summary>
  ///   Child Order
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutNode.ChildOrder))]
  public ChildOrder? ChildOrder { get => _ChildOrder ??= GetValueProperty<ChildOrder>(GetBackstageElement()?.ChildOrder); set => UpdateField(ref _ChildOrder, value, nameof(ChildOrder)); }
  private ChildOrder? _ChildOrder;

  /// <summary>
  ///   Move With
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutNode.MoveWith))]
  public string? MoveWith { get => _MoveWith ??= GetStringProperty(GetBackstageElement()?.MoveWith); set => UpdateStringField(ref _MoveWith, value, nameof(MoveWith)); }
  private string? _MoveWith;

  /// <summary>
  /// Algorithm.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Algorithm))]
  public Algorithm? Algorithm { get => GetElement<Algorithm, DXDD.Algorithm>(ref _Algorithm, GetBackstageElement()); set => UpdateField(ref _Algorithm, value, nameof(Algorithm)); }
  private Algorithm? _Algorithm;

  /// <summary>
  /// Shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Shape))]
  public Shape? Shape { get => GetElement<Shape, DXDD.Shape>(ref _Shape, GetBackstageElement()); set => UpdateField(ref _Shape, value, nameof(Shape)); }
  private Shape? _Shape;

  /// <summary>
  /// Presentation Of.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.PresentationOf))]
  public PresentationOf? PresentationOf { get => GetElement<PresentationOf, DXDD.PresentationOf>(ref _PresentationOf, GetBackstageElement()); set => UpdateField(ref _PresentationOf, value, nameof(PresentationOf)); }
  private PresentationOf? _PresentationOf;

  /// <summary>
  /// Constraints.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Constraints))]
  public Constraints? Constraints { get => GetElement<Constraints, DXDD.Constraints>(ref _Constraints, GetBackstageElement()); set => UpdateField(ref _Constraints, value, nameof(Constraints)); }
  private Constraints? _Constraints;

  /// <summary>
  /// Rule List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.RuleList))]
  public RuleList? RuleList { get => GetElement<RuleList, DXDD.RuleList>(ref _RuleList, GetBackstageElement()); set => UpdateField(ref _RuleList, value, nameof(RuleList)); }
  private RuleList? _RuleList;

  /// <summary>
  /// Variable List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.VariableList))]
  public VariableList? VariableList { get => GetElement<VariableList, DXDD.VariableList>(ref _VariableList, GetBackstageElement()); set => UpdateField(ref _VariableList, value, nameof(VariableList)); }
  private VariableList? _VariableList;

  /// <summary>
  /// For Each.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ForEach))]
  public ForEach? ForEach { get => GetElement<ForEach, DXDD.ForEach>(ref _ForEach, GetBackstageElement()); set => UpdateField(ref _ForEach, value, nameof(ForEach)); }
  private ForEach? _ForEach;

  /// <summary>
  /// Child Layout Node.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.LayoutNode))]
  public LayoutNode? ChildLayoutNode { get => GetElement<LayoutNode, DXDD.LayoutNode>(ref _ChildLayoutNode, GetBackstageElement()); set => UpdateField(ref _ChildLayoutNode, value, nameof(ChildLayoutNode)); }
  private LayoutNode? _ChildLayoutNode;

  /// <summary>
  /// Choose.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Choose))]
  public Choose? Choose { get => GetElement<Choose, DXDD.Choose>(ref _Choose, GetBackstageElement()); set => UpdateField(ref _Choose, value, nameof(Choose)); }
  private Choose? _Choose;

  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList))]
  public IExtensionList? ExtensionList { get => GetElement<IExtensionList, DXDD.ExtensionList>(ref _ExtensionList, GetBackstageElement()); set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList)); }
  private IExtensionList? _ExtensionList;
}