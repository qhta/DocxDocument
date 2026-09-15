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
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMD.OfficeStyleSheetExtension))]
public partial class ThemeFamily: ModelElement<DXO13T.ThemeFamily>
{
  /// <summary>
  /// Name of the theme family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13T.ThemeFamily.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Unique identifier for the theme family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13T.ThemeFamily.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Version identifier for the theme family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13T.ThemeFamily.Vid))]
  public string? Vid
  {
    get => GetProperty(ref _Vid, GetBackstageObject()?.Vid);
    set => SetProperty(ref _Vid, value);
  }
  private string? _Vid;

  /// <summary>
  /// OfficeArt extension metadata for the theme family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13T.ThemeFamily.OfficeArtExtensionList))]
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<DMD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;
}