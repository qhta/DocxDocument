namespace DocumentModel;

/// <summary>
/// Represents a theme family definition for Office documents, supporting identification, versioning, and extension metadata for advanced theme management scenarios.
/// </summary>
/// <remarks>
/// This class provides properties for theme family name, unique identifiers, versioning, and OfficeArt extension metadata. It enables flexible theme organization, compatibility management, and extensibility for Office document processing and customization.
/// </remarks>
/// <summary>
/// Represents a theme family definition for Office documents, supporting identification, versioning, and extension metadata for advanced theme management scenarios.
/// </summary>
/// <remarks>
/// This class provides properties for theme family name, unique identifiers, versioning, and OfficeArt extension metadata. It enables flexible theme organization, compatibility management, and extensibility for Office document processing and customization.
/// </remarks>
[OpenXmlType(typeof(DXO13T.ThemeFamily))]
[DataContract]
[XmlRoot("ThemeFamily", Namespace = "DocumentModel")]
public partial class ThemeFamily: ModelElement<DXO13T.ThemeFamily>
{
  /// <summary>
  /// Name of the theme family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13T.ThemeFamily.Name))]
  public string? Name
  {
    get => _Name ??= GetStringProperty(GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  /// Unique identifier for the theme family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13T.ThemeFamily.Id))]
  public string? Id
  {
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  /// Version identifier for the theme family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13T.ThemeFamily.Vid))]
  public string? Vid
  {
    get => _Vid ??= GetStringProperty(GetBackstageElement()?.Vid);
    set => UpdateStringField(ref _Vid, value, nameof(Vid));
  }

  private string? _Vid;

  /// <summary>
  /// OfficeArt extension metadata for the theme family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13T.ThemeFamily.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageElement()?.OfficeArtExtensionList);
    set => UpdateField(ref _OfficeArtExtensionList, value, nameof(OfficeArtExtensionList));
  }

  private OfficeArtExtensionList? _OfficeArtExtensionList;
}