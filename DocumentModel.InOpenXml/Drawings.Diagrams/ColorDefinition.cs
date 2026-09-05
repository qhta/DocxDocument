namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Color Transform Definitions.
/// </summary>
[OpenXmlType(typeof(DXDD.ColorsDefinition))]
[DataContract]
[XmlRoot("ColorDefinition", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ColorDefinition: ModelElement<DXDD.ColorsDefinition>
{
  /// <summary>
  ///   Unique ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorsDefinition.UniqueId))]
  public string? UniqueId
  {
    get => _UniqueId ??= GetStringProperty(GetBackstageElement()?.UniqueId);
    set => UpdateStringField(ref _UniqueId, value, nameof(UniqueId));
  }

  private string? _UniqueId;

  /// <summary>
  ///   Minimum Version
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorsDefinition.MinVersion))]
  public string? MinVersion
  {
    get => _MinVersion ??= GetStringProperty(GetBackstageElement()?.MinVersion);
    set => UpdateStringField(ref _MinVersion, value, nameof(MinVersion));
  }

  private string? _MinVersion;

  /// <summary>
  /// Color Definition Titles.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorDefinitionTitle))]
  public ColorDefinitionTitles? ColorDefinitionTitles
  {
    get => GetElement<ColorDefinitionTitles, DXDD.ColorDefinitionTitle>(ref _ColorDefinitionTitles, GetBackstageElement());
    set => UpdateField(ref _ColorDefinitionTitles, value, nameof(ColorDefinitionTitles));
  }

  private ColorDefinitionTitles? _ColorDefinitionTitles;

  /// <summary>
  /// Color Transform Descriptions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorTransformDescription))]
  public ColorTransformDescriptions? ColorTransformDescriptions
  {
    get => GetElement<ColorTransformDescriptions, DXDD.ColorTransformDescription>(ref _ColorTransformDescriptions, GetBackstageElement());
    set => UpdateField(ref _ColorTransformDescriptions, value, nameof(ColorTransformDescriptions));
  }

  private ColorTransformDescriptions? _ColorTransformDescriptions;

  /// <summary>
  /// Color Transform Categories.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorTransformCategories))]
  public ColorTransformCategories? ColorTransformCategories
  {
    get => GetElement<ColorTransformCategories, DXDD.ColorTransformCategories>(ref _ColorTransformCategories, GetBackstageElement());
    set => UpdateField(ref _ColorTransformCategories, value, nameof(ColorTransformCategories));
  }

  private ColorTransformCategories? _ColorTransformCategories;

  /// <summary>
  /// Color Transform GroupStyle Labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ColorTransformStyleLabel))]
  public ColorTransformStyleLabels? ColorTransformStyleLabels
  {
    get => GetElement<ColorTransformStyleLabels, DXDD.ColorTransformStyleLabel>(ref _ColorTransformStyleLabels, GetBackstageElement());
    set => UpdateField(ref _ColorTransformStyleLabels, value, nameof(ColorTransformStyleLabels));
  }

  private ColorTransformStyleLabels? _ColorTransformStyleLabels;

  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}