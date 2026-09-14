namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Color Transform Definitions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.ColorDefinitionTitle</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.ColorTransformDescription</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.ColorTransformStyleLabel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.ColorsDefinition))]
[DataContract]
[XmlRoot("ColorDefinition", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class ColorDefinition: ModelElement<DXDD.ColorsDefinition>
{
  /// <summary>
  ///   Unique ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorsDefinition.UniqueId))]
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
  [OpenXmlProperty(nameof(DXDD.ColorsDefinition.MinVersion))]
  public string? MinVersion
  {
    get => GetProperty(ref _MinVersion, GetBackstageObject()?.MinVersion);
    set => SetProperty(ref _MinVersion, value);
  }
  private string? _MinVersion;

  /// <summary>
  /// Color Definition Titles.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorDefinitionTitle))]
  public ColorDefinitionTitles? ColorDefinitionTitles
  {
    get => GetElement<ColorDefinitionTitles, DXDD.ColorDefinitionTitle>(ref _ColorDefinitionTitles, GetBackstageObject());
    set => SetProperty(ref _ColorDefinitionTitles, value);
  }
  private ColorDefinitionTitles? _ColorDefinitionTitles;

  /// <summary>
  /// Color Transform Descriptions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorTransformDescription))]
  public ColorTransformDescriptions? ColorTransformDescriptions
  {
    get => GetElement<ColorTransformDescriptions, DXDD.ColorTransformDescription>(ref _ColorTransformDescriptions, GetBackstageObject());
    set => SetProperty(ref _ColorTransformDescriptions, value);
  }
  private ColorTransformDescriptions? _ColorTransformDescriptions;

  /// <summary>
  /// Color Transform Categories.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorTransformCategories))]
  public ColorTransformCategories? ColorTransformCategories
  {
    get => GetElement<ColorTransformCategories, DXDD.ColorTransformCategories>(ref _ColorTransformCategories, GetBackstageObject());
    set => SetProperty(ref _ColorTransformCategories, value);
  }
  private ColorTransformCategories? _ColorTransformCategories;

  /// <summary>
  /// Color Transform GroupStyle Labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorTransformStyleLabel))]
  public ColorTransformStyleLabels? ColorTransformStyleLabels
  {
    get => GetElement<ColorTransformStyleLabels, DXDD.ColorTransformStyleLabel>(ref _ColorTransformStyleLabels, GetBackstageObject());
    set => SetProperty(ref _ColorTransformStyleLabels, value);
  }
  private ColorTransformStyleLabels? _ColorTransformStyleLabels;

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
