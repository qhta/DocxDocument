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
    get => _UniqueId ??= (string?)GetProperty<string?>(GetBackstageElement()?.UniqueId);
    set => UpdateField(ref _UniqueId, value, nameof(UniqueId));
  }

  private string? _UniqueId;

  /// <summary>
  ///   minVer
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutDefinition.MinVersion))]
  public string? MinVersion
  {
    get => _MinVersion ??= (string?)GetProperty<string?>(GetBackstageElement()?.MinVersion);
    set => UpdateField(ref _MinVersion, value, nameof(MinVersion));
  }

  private string? _MinVersion;

  /// <summary>
  ///   defStyle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.LayoutDefinition.DefaultStyle))]
  public string? DefaultStyle
  {
    get => _DefaultStyle ??= (string?)GetProperty<string?>(GetBackstageElement()?.DefaultStyle);
    set => UpdateField(ref _DefaultStyle, value, nameof(DefaultStyle));
  }

  private string? _DefaultStyle;

  /// <summary>
  /// Titles.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Title))]
  public Titles? Titles
  {
    get => _Titles ??= GetElement<Titles, DXDD.Title>(GetBackstageElement());
    set => UpdateField(ref _Titles, value, nameof(Titles));
  }

  private Titles? _Titles;

  /// <summary>
  /// Descriptions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Description))]
  public Descriptions? Descriptions
  {
    get => _Descriptions ??= GetElement<Descriptions, DXDD.Description>(GetBackstageElement());
    set => UpdateField(ref _Descriptions, value, nameof(Descriptions));
  }

  private Descriptions? _Descriptions;

  /// <summary>
  /// Category List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.CategoryList))]
  public CategoryList? CategoryList
  {
    get => _CategoryList ??= GetElement<CategoryList, DXDD.CategoryList>(GetBackstageElement());
    set => UpdateField(ref _CategoryList, value, nameof(CategoryList));
  }

  private CategoryList? _CategoryList;

  /// <summary>
  /// Sample Data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.SampleData))]
  public SampleData? SampleData
  {
    get => _SampleData ??= GetElement<SampleData, DXDD.SampleData>(GetBackstageElement());
    set => UpdateField(ref _SampleData, value, nameof(SampleData));
  }

  private SampleData? _SampleData;

  /// <summary>
  /// Style Data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleData))]
  public StyleData? StyleData
  {
    get => _StyleData ??= GetElement<StyleData, DXDD.StyleData>(GetBackstageElement());
    set => UpdateField(ref _StyleData, value, nameof(StyleData));
  }

  private StyleData? _StyleData;

  /// <summary>
  /// Color Data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorData))]
  public ColorData? ColorData
  {
    get => _ColorData ??= GetElement<ColorData, DXDD.ColorData>(GetBackstageElement());
    set => UpdateField(ref _ColorData, value, nameof(ColorData));
  }

  private ColorData? _ColorData;

  /// <summary>
  /// Layout Node.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.LayoutNode))]
  public LayoutNode? LayoutNode
  {
    get => _LayoutNode ??= GetElement<LayoutNode, DXDD.LayoutNode>(GetBackstageElement());
    set => UpdateField(ref _LayoutNode, value, nameof(LayoutNode));
  }

  private LayoutNode? _LayoutNode;

  /// <summary>
  /// Diagram Definition Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.DiagramDefinitionExtensionList))]
  public DiagramDefinitionExtensionList? DiagramDefinitionExtensionList
  {
    get => _DiagramDefinitionExtensionList ??=
      GetElement<DiagramDefinitionExtensionList, DXDD.DiagramDefinitionExtensionList>(GetBackstageElement());
    set => UpdateField(ref _DiagramDefinitionExtensionList, value, nameof(DiagramDefinitionExtensionList));
  }

  private DiagramDefinitionExtensionList? _DiagramDefinitionExtensionList;
}