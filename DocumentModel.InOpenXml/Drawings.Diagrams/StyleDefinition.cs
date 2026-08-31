namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   GroupStyle Definition.
/// </summary>
[OpenXmlType(typeof(DXDD.StyleDefinition))]
[DataContract]
[XmlRoot("StyleDefinition", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class StyleDefinition: ModelElement<DXDD.StyleDefinition>
{
  /// <summary>
  ///   Unique GroupStyle ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinition.UniqueId))]
  public string? UniqueId
  {
    get => _UniqueId ??= GetObjectProperty<string>(GetBackstageElement()?.UniqueId);
    set => UpdateField(ref _UniqueId, value, nameof(UniqueId));
  }

  private string? _UniqueId;

  /// <summary>
  ///   Minimum Version
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinition.MinVersion))]
  public string? MinVersion
  {
    get => _MinVersion ??= GetObjectProperty<string>(GetBackstageElement()?.MinVersion);
    set => UpdateField(ref _MinVersion, value, nameof(MinVersion));
  }

  private string? _MinVersion;

  /// <summary>
  /// GroupStyle Definition Titles.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleDefinitionTitle))]
  public StyleDefinitionTitles? StyleDefinitionTitles
  {
    get => _StyleDefinitionTitles ??=
      GetElement<StyleDefinitionTitles, DXDD.StyleDefinitionTitle>(GetBackstageElement());
    set => UpdateField(ref _StyleDefinitionTitles, value, nameof(StyleDefinitionTitles));
  }

  private StyleDefinitionTitles? _StyleDefinitionTitles;

  /// <summary>
  /// GroupStyle Label Descriptions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleLabelDescription))]
  public StyleLabelDescriptions? StyleLabelDescriptions
  {
    get => _StyleLabelDescriptions ??=
      GetElement<StyleLabelDescriptions, DXDD.StyleLabelDescription>(GetBackstageElement());
    set => UpdateField(ref _StyleLabelDescriptions, value, nameof(StyleLabelDescriptions));
  }

  private StyleLabelDescriptions? _StyleLabelDescriptions;

  /// <summary>
  /// GroupStyle Display Categories.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleDisplayCategories))]
  public StyleDisplayCategories? StyleDisplayCategories
  {
    get => _StyleDisplayCategories ??=
      GetElement<StyleDisplayCategories, DXDD.StyleDisplayCategories>(GetBackstageElement());
    set => UpdateField(ref _StyleDisplayCategories, value, nameof(StyleDisplayCategories));
  }

  private StyleDisplayCategories? _StyleDisplayCategories;

  /// <summary>
  /// Scene3 D.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Scene3D))]
  public Scene3D? Scene3D
  {
    get => _Scene3D ??= GetElement<Scene3D, DXDD.Scene3D>(GetBackstageElement());
    set => UpdateField(ref _Scene3D, value, nameof(Scene3D));
  }

  private Scene3D? _Scene3D;

  /// <summary>
  /// GroupStyle Label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleLabel))]
  public StyleLabel? StyleLabel
  {
    get => _StyleLabel ??= GetElement<StyleLabel, DXDD.StyleLabel>(GetBackstageElement());
    set => UpdateField(ref _StyleLabel, value, nameof(StyleLabel));
  }

  private StyleLabel? _StyleLabel;

  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= GetElement<IExtensionList, DXDD.ExtensionList>(GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}