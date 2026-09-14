namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   GroupStyle Definition.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Scene3D</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.StyleDefinitionTitle</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.StyleDisplayCategories</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.StyleLabel</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.StyleLabelDescription</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.StyleDefinition))]
[DataContract]
[XmlRoot("StyleDefinition", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class StyleDefinition: ModelElement<DXDD.StyleDefinition>
{
  /// <summary>
  ///   Unique GroupStyle ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinition.UniqueId))]
  public string? UniqueId
  {
    get => GetProperty(ref _UniqueId, GetBackstageObject()?.UniqueId);
    set => SetProperty(ref _UniqueId, value);
  }
  private string? _UniqueId;

  /// <summary>
  ///   Minimum Version
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinition.MinVersion))]
  public string? MinVersion
  {
    get => GetProperty(ref _MinVersion, GetBackstageObject()?.MinVersion);
    set => SetProperty(ref _MinVersion, value);
  }
  private string? _MinVersion;

  /// <summary>
  /// GroupStyle Definition Titles.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleDefinitionTitle))]
  public StyleDefinitionTitles? StyleDefinitionTitles
  {
    get => GetElement<StyleDefinitionTitles, DXDD.StyleDefinitionTitle>(ref _StyleDefinitionTitles, GetBackstageObject());
    set => SetProperty(ref _StyleDefinitionTitles, value);
  }
  private StyleDefinitionTitles? _StyleDefinitionTitles;

  /// <summary>
  /// GroupStyle Label Descriptions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleLabelDescription))]
  public StyleLabelDescriptions? StyleLabelDescriptions
  {
    get => GetElement<StyleLabelDescriptions, DXDD.StyleLabelDescription>(ref _StyleLabelDescriptions, GetBackstageObject());
    set => SetProperty(ref _StyleLabelDescriptions, value);
  }
  private StyleLabelDescriptions? _StyleLabelDescriptions;

  /// <summary>
  /// GroupStyle Display Categories.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleDisplayCategories))]
  public StyleDisplayCategories? StyleDisplayCategories
  {
    get => GetElement<StyleDisplayCategories, DXDD.StyleDisplayCategories>(ref _StyleDisplayCategories, GetBackstageObject());
    set => SetProperty(ref _StyleDisplayCategories, value);
  }
  private StyleDisplayCategories? _StyleDisplayCategories;

  /// <summary>
  /// Scene3 D.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Scene3D))]
  public Scene3D? Scene3D
  {
    get => GetElement<Scene3D, DXDD.Scene3D>(ref _Scene3D, GetBackstageObject());
    set => SetProperty(ref _Scene3D, value);
  }
  private Scene3D? _Scene3D;

  /// <summary>
  /// GroupStyle Label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleLabel))]
  public StyleLabel? StyleLabel
  {
    get => GetElement<StyleLabel, DXDD.StyleLabel>(ref _StyleLabel, GetBackstageObject());
    set => SetProperty(ref _StyleLabel, value);
  }
  private StyleLabel? _StyleLabel;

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
