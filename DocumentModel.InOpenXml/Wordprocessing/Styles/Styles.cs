namespace DocumentModel.Wordprocessing;
#pragma warning disable CS8601 // Possible null reference assignment.

/// <summary>
/// Represents the collection of styles in a Wordprocessing document.
/// This class provides access to document default paragraph and run properties, latent style information, and defined styles, enabling advanced style management and formatting for document content.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DocDefaults</description></item>
/// <item><description>DocumentModel.Wordprocessing.LatentStyles</description></item>
/// <item><description>DocumentModel.Wordprocessing.Style</description></item>
/// <item><description>DocumentModel.Wordprocessing.StyleDefinitions</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Styles))]
[DataContract]
[XmlRoot("Styles", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
public sealed partial class Styles : ModelElement<DXW.Styles>
{
  /// <summary>
  /// Default constructor.
  /// </summary>
  public Styles()
  {
  }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name = "document">The document to attach to.</param>
  public Styles(Document document) : base(document)
  {
    if (document.WordprocessingDocument != null)
      AttachAndLoad(document.WordprocessingDocument);
  }

  /// <summary>
  /// Attach this instance to the specified wordprocessingDocument. Data is loaded from the wordprocessingDocument's FontTable.
  /// </summary>
  /// <param name = "wordprocessingDocument">Document to attach to.</param>
  public override void AttachAndLoad(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    base.AttachAndLoad(wordprocessingDocument);
    var styles = wordprocessingDocument.GetStyles();
    SetBackstageObject(styles, "AttachAndLoad");
    LoadBackstageData("AttachAndLoad");
  }

  /// <summary>
  /// Attach this instance to the specified document. Data is stored to the document's FontTable.
  /// </summary>
  /// <param name = "wordprocessingDocument">Document to attach to.</param>
  public override void AttachAndUpdate(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    base.AttachAndUpdate(wordprocessingDocument);
    var styles = wordprocessingDocument.GetStyles();
    SetBackstageObject(styles, "AttachAndUpdate");
    UpdateBackstageObject("AttachAndUpdate");
  }

  /// <summary>
  /// Document default paragraph and run properties, specifying default formatting for paragraphs and text runs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Styles.DocDefaults))]
  public DocDefaults DocDefaults
  {
    get
    {
      if (_DocDefaults == null)
        _DocDefaults = new DocDefaults(this);
      return _DocDefaults;
    }

    set => SetProperty(ref _DocDefaults, value);
  }
  private DocDefaults? _DocDefaults;

  /// <summary>
  /// Latent style information, providing metadata and settings for latent styles in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Styles.LatentStyles))]
  public LatentStyles LatentStyles
  {
    get => _LatentStyles ??= new LatentStyles(this, GetBackstageObject(true)?.LatentStyles);
    set => LatentStyles.CopyFrom(value);
  }
  private LatentStyles? _LatentStyles;

  /// <summary>
  /// Collection of defined styles in the document, including paragraph, character, table, and numbering styles.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXW.Style))]
  public StyleDefinitions StyleDefinitions
  {
    get => _StyleDefinitions ??= new StyleDefinitions(this, GetBackstageObject(true));
    set => StyleDefinitions.CopyFrom(value);
  }
  private StyleDefinitions? _StyleDefinitions;
}
