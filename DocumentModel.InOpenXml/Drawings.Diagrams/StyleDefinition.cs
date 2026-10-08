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
public partial class StyleDefinition : ModelElement<DXDD.StyleDefinition>
{
  /// <summary>
  ///   Unique GroupStyle ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinition.UniqueId))]
  public string? UniqueId { get => GetProperty(ref _UniqueId); set => SetProperty(ref _UniqueId, value); }

  private string? _UniqueId;
  /// <summary>
  ///   Minimum Version
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleDefinition.MinVersion))]
  public string? MinVersion { get => GetProperty(ref _MinVersion); set => SetProperty(ref _MinVersion, value); }

  private string? _MinVersion;
  /// <summary>
  /// GroupStyle Definition Titles.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleDefinitionTitle), Order = 0)]
  public StyleDefinitionTitles? StyleDefinitionTitles { get => GetProperty(ref _StyleDefinitionTitles); set => SetProperty(ref _StyleDefinitionTitles, value); }

  private StyleDefinitionTitles? _StyleDefinitionTitles;
  /// <summary>
  /// GroupStyle Label Descriptions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleLabelDescription), Order = 1)]
  public StyleLabelDescriptions? StyleLabelDescriptions { get => GetProperty(ref _StyleLabelDescriptions); set => SetProperty(ref _StyleLabelDescriptions, value); }

  private StyleLabelDescriptions? _StyleLabelDescriptions;
  /// <summary>
  /// GroupStyle Display Categories.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleDisplayCategories), Order = 2)]
  public StyleDisplayCategories? StyleDisplayCategories { get => GetProperty(ref _StyleDisplayCategories); set => SetProperty(ref _StyleDisplayCategories, value); }

  private StyleDisplayCategories? _StyleDisplayCategories;
  /// <summary>
  /// Scene3 D.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Scene3D), Order = 3)]
  public Scene3D? Scene3D { get => GetProperty(ref _Scene3D); set => SetProperty(ref _Scene3D, value); }

  private Scene3D? _Scene3D;
  /// <summary>
  /// GroupStyle Label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.StyleLabel), Order = 4)]
  public StyleLabel? StyleLabel { get => GetProperty(ref _StyleLabel); set => SetProperty(ref _StyleLabel, value); }

  private StyleLabel? _StyleLabel;
  /// <summary>
  /// Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.ExtensionList), Order = 5)]
  public IExtensionList? ExtensionList { get => GetProperty(ref _ExtensionList); set => SetProperty(ref _ExtensionList, value); }

  private IExtensionList? _ExtensionList;
}