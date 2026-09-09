namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Layout Definition.
/// </summary>
[OpenXmlType(typeof(DXDD.LayoutDefinition))]
[DataContract]
[XmlRoot("LayoutDefinition", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class LayoutDefinition: ModelElement<DXDD.LayoutDefinition>
{
  /// <summary>
  ///   uniqueId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutDefinition.UniqueId))]
  public string? UniqueId
  {
    get => GetProperty(ref _UniqueId, GetBackstageElement()?.UniqueId);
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
    get => GetProperty(ref _MinVersion, GetBackstageElement()?.MinVersion);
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
    get => GetProperty(ref _DefaultStyle, GetBackstageElement()?.DefaultStyle);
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
    get => GetElement<Titles, DXDD.Title>(ref _Titles, GetBackstageElement());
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
    get => GetElement<Descriptions, DXDD.Description>(ref _Descriptions, GetBackstageElement());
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
    get => GetElement<CategoryList, DXDD.CategoryList>(ref _CategoryList, GetBackstageElement());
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
    get => GetElement<SampleData, DXDD.SampleData>(ref _SampleData, GetBackstageElement());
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
    get => GetElement<StyleData, DXDD.StyleData>(ref _StyleData, GetBackstageElement());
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
    get => GetElement<ColorData, DXDD.ColorData>(ref _ColorData, GetBackstageElement());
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
    get => GetElement<LayoutNode, DXDD.LayoutNode>(ref _LayoutNode, GetBackstageElement());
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
    get => GetElement<DiagramDefinitionExtensionList, DXDD.DiagramDefinitionExtensionList>(ref _DiagramDefinitionExtensionList, GetBackstageElement());
    set => SetProperty(ref _DiagramDefinitionExtensionList, value);
  }
  private DiagramDefinitionExtensionList? _DiagramDefinitionExtensionList;
}