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
    get => GetProperty(ref _Name);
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
    get => GetProperty(ref _StyleLabel);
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
    get => GetProperty(ref _ChildOrder);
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
    get => GetProperty(ref _MoveWith);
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
  /// Variable List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.VariableList))]
  public VariableList? VariableList
  {
    get => GetProperty(ref _VariableList);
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
    get => GetProperty(ref _ForEach);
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
    get => GetProperty(ref _ChildLayoutNode);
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

