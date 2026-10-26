namespace DocumentModel.Drawings;

/// <summary>
///   Represents a theme, including its name, identifier, theme elements, object defaults, color schemes, custom colors, and extension lists.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.CustomColorList</description></item>
/// <item><description>DocumentModel.Drawings.ExtraColorSchemeList</description></item>
/// <item><description>DocumentModel.Drawings.ObjectDefaults</description></item>
/// <item><description>DocumentModel.Drawings.OfficeStyleSheetExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.ThemeElements</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Theme))]
[DataContract]
[XmlRoot("Theme", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[DirectAccess(false)]
public sealed partial class Theme : ModelElement<DXD.Theme>, IOfficeStyleSheetExtendableElement
{
  /// <summary>
  /// Default constructor.
  /// </summary>
  public Theme() { }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name = "document">The document to attach to.</param>
  public Theme(DMW.Document document)
  {
    if (document.WordprocessingDocument != null)
      AttachAndLoad(document.WordprocessingDocument);
  }


  /// <summary>
  /// Attach this instance to the specified wordprocessingDocument.
  /// Data is loaded from the wordprocessingDocument's CoreProperties part.
  /// </summary>
  /// <param name = "wordprocessingDocument">Document to attach to.</param>
  public sealed override void Attach(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    WordprocessingDocument = wordprocessingDocument;
    var theme = wordprocessingDocument.GetTheme(true);
    if (theme != null)
      SetBackstageObject(theme);
  }

  /// <summary>
  /// Attach this instance to the specified wordprocessingDocument. Data is loaded from the wordprocessingDocument's FontTable.
  /// </summary>
  /// <param name = "wordprocessingDocument">Document to attach to.</param>
  public override void AttachAndLoad(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    base.AttachAndLoad(wordprocessingDocument);
    var theme = wordprocessingDocument.GetTheme(true)!;
    SetBackstageObject(theme, "AttachAndLoad");
    LoadBackstageData("AttachAndLoad");
  }

  /// <summary>
  /// Attach this instance to the specified document. Data is stored to the document's FontTable.
  /// </summary>
  /// <param name = "wordprocessingDocument">Document to attach to.</param>
  public override void AttachAndUpdate(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    base.AttachAndUpdate(wordprocessingDocument);
    var theme = wordprocessingDocument.GetTheme(true)!;
    SetBackstageObject(theme, "AttachAndUpdate");
    UpdateData(theme, "AttachAndUpdate");
  }

  /// <summary>
  ///   Name of the theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Theme.Name))]
  [XmlAttribute("name")]
  public string? Name
  {
    get => GetProperty(ref _Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   Identifier for the theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Theme.ThemeId))]
  [XmlAttribute("id")]
  public string? ThemeId
  {
    get => GetProperty(ref _ThemeId);
    set => SetProperty(ref _ThemeId, value);
  }
  private string? _ThemeId;

  /// <summary>
  ///   Elements that define the theme's appearance.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Theme.ThemeElements))]
  public ThemeElements? ThemeElements
  {
    get => GetProperty(ref _ThemeElements);
    set => SetProperty(ref _ThemeElements, value);
  }
  private ThemeElements? _ThemeElements;

  /// <summary>
  ///   Default formatting for objects in the theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Theme.ObjectDefaults))]
  public ObjectDefaults? ObjectDefaults
  {
    get => GetProperty(ref _ObjectDefaults);
    set => SetProperty(ref _ObjectDefaults, value);
  }
  private ObjectDefaults? _ObjectDefaults;

  /// <summary>
  ///   List of extra color schemes associated with the theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Theme.ExtraColorSchemeList))]
  public ExtraColorSchemeList? ExtraColorSchemeList
  {
    get => GetProperty(ref _ExtraColorSchemeList);
    set => SetProperty(ref _ExtraColorSchemeList, value);
  }
  private ExtraColorSchemeList? _ExtraColorSchemeList;

  /// <summary>
  ///   List of custom colors defined for the theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Theme.CustomColorList))]
  public CustomColorList? CustomColorList
  {
    get => GetProperty(ref _CustomColorList);
    set => SetProperty(ref _CustomColorList, value);
  }
  private CustomColorList? _CustomColorList;

  /// <summary>
  ///   List of Office style sheet extensions associated with the theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Theme.OfficeStyleSheetExtensionList))]
  public OfficeStyleSheetExtensionList? OfficeStyleSheetExtensionList
  {
    get => GetProperty(ref _OfficeStyleSheetExtensionList);
    set => SetProperty(ref _OfficeStyleSheetExtensionList, value);
  }
  private OfficeStyleSheetExtensionList? _OfficeStyleSheetExtensionList;
}
