namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Else.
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
[OpenXmlType(typeof(DXDD.DiagramChooseElse))]
[DataContract]
[XmlRoot("DiagramChooseElse", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(Choose))]
public partial class DiagramChooseElse: ModelElement<DXDD.DiagramChooseElse>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DiagramChooseElse.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Algorithm.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Algorithm))]
  public Algorithm? Algorithm
  {
    get => GetElement(ref _Algorithm, GetBackstageObject(), typeof(DXDD.Algorithm));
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
    get => GetElement(ref _Shape, GetBackstageObject(), typeof(DXDD.Shape));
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
    get => GetElement(ref _PresentationOf, GetBackstageObject(), typeof(DXDD.PresentationOf));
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
    get => GetElement(ref _Constraints, GetBackstageObject(), typeof(DXDD.Constraints));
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
    get => GetElement(ref _RuleList, GetBackstageObject(), typeof(DXDD.RuleList));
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
    get => GetElement(ref _ForEach, GetBackstageObject(), typeof(DXDD.ForEach));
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
    get => GetElement(ref _LayoutNode, GetBackstageObject(), typeof(DXDD.LayoutNode));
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
    get => GetElement(ref _Choose, GetBackstageObject(), typeof(DXDD.Choose));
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
    get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXDD.ExtensionList));
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
