namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Layout Node.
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
/// <item><description>DocumentModel.Drawings.Diagrams.VariableList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.LayoutNode))]
[DataContract]
[XmlRoot("LayoutNode", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DiagramChooseElse))]
[ChildOf(typeof(DiagramChooseIf))]
[ChildOf(typeof(ForEach))]
[ChildOf(typeof(LayoutDefinition))]
[ChildOf(typeof(LayoutNode))]
public partial class LayoutNode : ModelElement<DXDD.LayoutNode>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutNode.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   GroupStyle Label
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutNode.StyleLabel))]
  public string? StyleLabel
  {
    get => GetProperty(ref _StyleLabel, GetBackstageObject()?.StyleLabel);
    set => SetProperty(ref _StyleLabel, value);
  }
  private string? _StyleLabel;

  /// <summary>
  ///   Child Order
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutNode.ChildOrder))]
  public ChildOrder? ChildOrder
  {
    get => GetProperty<ChildOrder>(ref _ChildOrder, GetBackstageObject()?.ChildOrder);
    set => SetProperty(ref _ChildOrder, value);
  }
  private ChildOrder? _ChildOrder;

  /// <summary>
  ///   Move With
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutNode.MoveWith))]
  public string? MoveWith
  {
    get => GetProperty(ref _MoveWith, GetBackstageObject()?.MoveWith);
    set => SetProperty(ref _MoveWith, value);
  }
  private string? _MoveWith;

  /// <summary>
  /// Algorithm.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Algorithm))]
  public Algorithm? Algorithm
  {
    get => GetElement<Algorithm, DXDD.Algorithm>(ref _Algorithm, GetBackstageObject());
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
    get => GetElement<Shape, DXDD.Shape>(ref _Shape, GetBackstageObject());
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
    get => GetElement<PresentationOf, DXDD.PresentationOf>(ref _PresentationOf, GetBackstageObject());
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
    get => GetElement<Constraints, DXDD.Constraints>(ref _Constraints, GetBackstageObject());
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
    get => GetElement<RuleList, DXDD.RuleList>(ref _RuleList, GetBackstageObject());
    set => SetProperty(ref _RuleList, value);
  }
  private RuleList? _RuleList;

  /// <summary>
  /// Variable List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.VariableList))]
  public VariableList? VariableList
  {
    get => GetElement<VariableList, DXDD.VariableList>(ref _VariableList, GetBackstageObject());
    set => SetProperty(ref _VariableList, value);
  }
  private VariableList? _VariableList;

  /// <summary>
  /// For Each.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ForEach))]
  public ForEach? ForEach
  {
    get => GetElement<ForEach, DXDD.ForEach>(ref _ForEach, GetBackstageObject());
    set => SetProperty(ref _ForEach, value);
  }
  private ForEach? _ForEach;

  /// <summary>
  /// Child Layout Node.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.LayoutNode))]
  public LayoutNode? ChildLayoutNode
  {
    get => GetElement<LayoutNode, DXDD.LayoutNode>(ref _ChildLayoutNode, GetBackstageObject());
    set => SetProperty(ref _ChildLayoutNode, value);
  }
  private LayoutNode? _ChildLayoutNode;

  /// <summary>
  /// Choose.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Choose))]
  public Choose? Choose
  {
    get => GetElement<Choose, DXDD.Choose>(ref _Choose, GetBackstageObject());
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
    get => GetElement<IExtensionList, DXDD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
