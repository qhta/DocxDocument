namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Layout Definition.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.CategoryList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.ColorData</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.Description</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.DiagramDefinitionExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.LayoutNode</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.SampleData</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.StyleData</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.Title</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.LayoutDefinition))]
[DataContract]
[XmlRoot("LayoutDefinition", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class LayoutDefinition: ModelElement<DXDD.LayoutDefinition>
{
  /// <summary>
  ///   uniqueId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutDefinition.UniqueId))]
  public string? UniqueId
  {
    get => GetProperty(ref _UniqueId, GetBackstageObject()?.UniqueId);
    set => SetProperty(ref _UniqueId, value);
  }
  private string? _UniqueId;

  /// <summary>
  ///   minVer
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutDefinition.MinVersion))]
  public string? MinVersion
  {
    get => GetProperty(ref _MinVersion, GetBackstageObject()?.MinVersion);
    set => SetProperty(ref _MinVersion, value);
  }
  private string? _MinVersion;

  /// <summary>
  ///   defStyle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutDefinition.DefaultStyle))]
  public string? DefaultStyle
  {
    get => GetProperty(ref _DefaultStyle, GetBackstageObject()?.DefaultStyle);
    set => SetProperty(ref _DefaultStyle, value);
  }
  private string? _DefaultStyle;

  /// <summary>
  /// Titles.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Title))]
  public Titles? Titles
  {
    get => GetElement<Titles, DXDD.Title>(ref _Titles, GetBackstageObject());
    set => SetProperty(ref _Titles, value);
  }
  private Titles? _Titles;

  /// <summary>
  /// Descriptions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Description))]
  public Descriptions? Descriptions
  {
    get => GetElement<Descriptions, DXDD.Description>(ref _Descriptions, GetBackstageObject());
    set => SetProperty(ref _Descriptions, value);
  }
  private Descriptions? _Descriptions;

  /// <summary>
  /// Category List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.CategoryList))]
  public CategoryList? CategoryList
  {
    get => GetElement<CategoryList, DXDD.CategoryList>(ref _CategoryList, GetBackstageObject());
    set => SetProperty(ref _CategoryList, value);
  }
  private CategoryList? _CategoryList;

  /// <summary>
  /// Sample Data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.SampleData))]
  public SampleData? SampleData
  {
    get => GetElement<SampleData, DXDD.SampleData>(ref _SampleData, GetBackstageObject());
    set => SetProperty(ref _SampleData, value);
  }
  private SampleData? _SampleData;

  /// <summary>
  /// GroupStyle Data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleData))]
  public StyleData? StyleData
  {
    get => GetElement<StyleData, DXDD.StyleData>(ref _StyleData, GetBackstageObject());
    set => SetProperty(ref _StyleData, value);
  }
  private StyleData? _StyleData;

  /// <summary>
  /// Color Data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorData))]
  public ColorData? ColorData
  {
    get => GetElement<ColorData, DXDD.ColorData>(ref _ColorData, GetBackstageObject());
    set => SetProperty(ref _ColorData, value);
  }
  private ColorData? _ColorData;

  /// <summary>
  /// Layout Node.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.LayoutNode))]
  public LayoutNode? LayoutNode
  {
    get => GetElement<LayoutNode, DXDD.LayoutNode>(ref _LayoutNode, GetBackstageObject());
    set => SetProperty(ref _LayoutNode, value);
  }
  private LayoutNode? _LayoutNode;

  /// <summary>
  /// Diagram Definition Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.DiagramDefinitionExtensionList))]
  public DiagramDefinitionExtensionList? DiagramDefinitionExtensionList
  {
    get => GetElement<DiagramDefinitionExtensionList, DXDD.DiagramDefinitionExtensionList>(ref _DiagramDefinitionExtensionList, GetBackstageObject());
    set => SetProperty(ref _DiagramDefinitionExtensionList, value);
  }
  private DiagramDefinitionExtensionList? _DiagramDefinitionExtensionList;
}
