namespace DocumentModel.Drawings;

/// <summary>
///   Represents an extension for an Office style sheet in DrawingML, providing additional theme or formatting information for document themes.
///   Enables advanced customization and extensibility of theme definitions, including theme family metadata and URI association.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.ThemeFamily</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.OfficeStyleSheetExtension))]
[DataContract]
[XmlRoot("OfficeStyleSheetExtension", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(OfficeStyleSheetExtensionList))]
public partial class OfficeStyleSheetExtension: ModelElement<DXD.OfficeStyleSheetExtension>, IExtension
{
  /// <summary>
  ///   Theme family information associated with the extension, describing the family or category of the theme for compatibility and grouping.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13T.ThemeFamily))]
  public ThemeFamily? ThemeFamily
  {
    get => GetElement<ThemeFamily?, DXO13T.ThemeFamily>(ref _ThemeFamily, GetBackstageObject());
    set => SetProperty(ref _ThemeFamily, value);
  }
  private ThemeFamily? _ThemeFamily;

  /// <summary>
  ///   Additional URI string for the extension, used for custom or application-specific extension identification.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OfficeStyleSheetExtension.Uri))]
  public UriString? Uri
  {
    get => GetProperty<UriString>(ref _Uri, GetBackstageObject()?.Uri);
    set => SetProperty(ref _Uri, value);
  }
  private UriString? _Uri;
}
