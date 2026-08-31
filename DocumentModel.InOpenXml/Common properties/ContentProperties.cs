namespace DocumentModel;
/// <summary>
///   Predefined set of metadata properties that are applicable to Office Open XML documents. 
///   These properties extend the set of core properties which are common to all packages.
/// </summary>
[OpenXmlType(typeof(DXEP.Properties))]
[DataContract]
[XmlRoot("ContentProperties", Namespace = "DocumentModel")]
[DirectAccess]
public sealed partial class ContentProperties : BaseBuiltInProperties
{
  /// <summary>
  /// Gets the underlying Document instance associated with this object.
  /// </summary>
  static ContentProperties()
  {
    RegisterOpenXmlConversion();
  }

  /// <summary>
  /// Default constructor.
  /// </summary>
  public ContentProperties(): base(KnownProperties)
  {
  }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name = "document">Wordprocessing document model</param>
  public ContentProperties(Wordprocessing.Document document): this()
  {
    if (document.WordprocessingDocument != null)
      AttachAndLoad(document.WordprocessingDocument);
  }
  /// <summary>
  /// Represents the underlying Open XML element associated with this instance, or null if no element is present.
  /// </summary>
  private DXEP.Properties? OpenXmlProperties => (DXEP.Properties?)base.GetBackstageObject(null);

  /// <summary>
  /// Retrieves the Open XML element that represents the updatable content properties for the current instance.
  /// </summary>
  /// <returns>An object representing the updatable Open XML content properties, or <see langword="null"/> if no properties are
  /// available.</returns>
  public override object? GetBackstageObject(object? context)
  {
    if (WordprocessingDocument != null)
      _BackstageObject = WordprocessingDocument.GetExtendedFileProperties(true);
    return _BackstageObject;
  }

  /// <summary>
  /// Attach this instance to the specified wordprocessingDocument.
  /// Data is loaded from the wordprocessingDocument's ExtendedFileProperties part.
  /// </summary>
  /// <param name = "wordprocessingDocument">Document to attach to.</param>
  public override void AttachAndLoad(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    var properties = wordprocessingDocument.GetExtendedFileProperties(true);
    if (properties != null)
    {
      SetBackstageObject(properties, "AttachAndLoad");
      LoadBackstageData("AttachAndLoad");
    }
  }

  /// <summary>
  /// Copies data from the specified ContentProperties instance to this instance.
  /// </summary>
  /// <param name = "properties">ContentProperties instance containing the model property value.</param>
  public void CopyFrom(ContentProperties properties)
  {
    var modelType = properties.GetType();
    foreach (var modelProperty in modelType.GetModelProperties())
    {
      var value = modelProperty.GetValue(properties);
      modelProperty.SetValue(this, value);
    }

    var backstageObject = GetBackstageObject(null);
    if (backstageObject != null)
      UpdateData(backstageObject, "Copy");
  }

  /// <summary>
  /// Known properties that can be set in this class.
  /// </summary>
  public static KnownProperties KnownProperties => _KnownProperties ??= new KnownProperties(typeof(ContentProperties));
  private static KnownProperties? _KnownProperties;

  /// <summary>
  ///   Specifies the name of an external document template containing format 
  ///   and style information used to create the current document.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Template")]
  [DefaultValue("Normal.dotm")]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.Template))]
  public string? Template
  {
    get => _Template ??= (string?)GetProperty<string?>(OpenXmlProperties?.Template);
    set => UpdateField(ref _Template, value, nameof(Template));
  }
  private string? _Template;

  /// <summary>
  ///   The name of a supervisor associated with the document.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Manager")]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.Manager))]
  public string? Manager
  {
    get => _Manager ??= (string?)GetProperty<string?>(OpenXmlProperties?.Manager);
    set => UpdateField(ref _Manager, value, nameof(Manager));
  }
  private string? _Manager;

  /// <summary>
  ///   The name of a company associated with the document.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Company")]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.Company))]
  public string? Company
  {
    get => _Company ??= (string?)GetProperty<string?>(OpenXmlProperties?.Company);
    set => UpdateField(ref _Company, value, nameof(Company));
  }
  private string? _Company;

  /// <summary>
  ///   The intended format for a presentation document. For example, a presentation intended
  ///   to be shown on video has PresentationFormat "Video".
  /// </summary>
  [MultiCategory("Presentation")]
  [BuiltInProperty("Format")]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.PresentationFormat))]
  public string? PresentationFormat
  {
    get => _PresentationFormat ??= (string?)GetProperty<string?>(OpenXmlProperties?.PresentationFormat);
    set => UpdateField(ref _PresentationFormat, value, nameof(PresentationFormat));
  }
  private string? _PresentationFormat;

  /// <summary>
  ///   Indicates the display mode of the document thumbnail. 
  ///   TRUE means scaling of the document thumbnail to the display. 
  ///   FALSE means cropping of the document thumbnail to show only sections that fits the display.
  /// </summary>
  [MultiCategory("Presentation")]
  [BuiltInProperty("Scale crop")]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.ScaleCrop))]
  public bool? ScaleCrop
  {
    get => _ScaleCrop ??= (bool?)GetProperty<bool?>(OpenXmlProperties?.ScaleCrop);
    set => UpdateField(ref _ScaleCrop, value, nameof(ScaleCrop));
  }
  private bool? _ScaleCrop;

  /// <summary>
  ///   Indicates the grouping of document parts and the number of parts in each group.
  ///   These parts are not document parts but conceptual representations of document sections.
  /// </summary>
  [MultiCategory("Structure")]
  [OpenXmlType(typeof(DXEP.HeadingPairs))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.HeadingPairs))]
  public HeadingPairs? HeadingPairs
  {
    get => _HeadingPairs ??= (HeadingPairs?)GetProperty<HeadingPairs?>(OpenXmlProperties?.HeadingPairs);
    set => UpdateField(ref _HeadingPairs, value, nameof(HeadingPairs));
  }
  private HeadingPairs? _HeadingPairs;

  /// <summary>
  ///   The title of each document part. 
  ///   These parts are not document parts but conceptual representations of document sections.
  /// </summary>
  [MultiCategory("Structure")]
  [OpenXmlType(typeof(DXEP.TitlesOfParts))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.TitlesOfParts))]
  public TitlesOfParts? TitlesOfParts
  {
    get => _TitlesOfParts ??= (TitlesOfParts?)GetProperty<TitlesOfParts?>(OpenXmlProperties?.TitlesOfParts);
    set => UpdateField(ref _TitlesOfParts, value, nameof(TitlesOfParts));
  }
  private TitlesOfParts? _TitlesOfParts;

  /// <summary>
  ///   Indicates whether hyperlinks in a document are up-to-date.
  ///   TRUE means that hyperlinks are updated, FALSE means that hyperlinks are outdated.
  /// </summary>
  [MultiCategory("Structure")]
  [OpenXmlType(typeof(DXEP.LinksUpToDate))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.LinksUpToDate))]
  public bool? LinksUpToDate
  {
    get => _LinksUpToDate ??= (bool?)GetProperty<bool?>(OpenXmlProperties?.LinksUpToDate);
    set => UpdateField(ref _LinksUpToDate, value, nameof(LinksUpToDate));
  }
  private bool? _LinksUpToDate;

  /// <summary>
  ///   Indicates if this document is currently shared between multiple producers. 
  ///   If this element is set to TRUE, producers should take care when updating the document.
  /// </summary>
  [MultiCategory("Base")]
  [OpenXmlType(typeof(DXEP.SharedDocument))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.SharedDocument))]
  public bool? SharedDocument
  {
    get => _SharedDocument ??= (bool?)GetProperty<bool?>(OpenXmlProperties?.SharedDocument);
    set => UpdateField(ref _SharedDocument, value, nameof(SharedDocument));
  }
  private bool? _SharedDocument;

  /// <summary>
  ///   The base string used for evaluating relative hyperlinks in this document.
  /// </summary>
  [MultiCategory("Hyperlinks")]
  [BuiltInProperty("Hyperlink base")]
  [OpenXmlType(typeof(DXEP.HyperlinkBase))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.HyperlinkBase))]
  public string? HyperlinkBase
  {
    get => _HyperlinkBase ??= (string?)GetProperty<string?>(OpenXmlProperties?.HyperlinkBase);
    set => UpdateField(ref _HyperlinkBase, value, nameof(HyperlinkBase));
  }
  private string? _HyperlinkBase;

  /// <summary>
  ///   The set of hyperlinks that were in this document when last saved.
  /// </summary>
  [MultiCategory("Hyperlinks")]
  [OpenXmlType(typeof(DXEP.HyperlinkList))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.HyperlinkList))]
  public HyperlinkList? HyperlinkList
  {
    get => _HyperlinkList ??= (HyperlinkList?)GetProperty<HyperlinkList?>(OpenXmlProperties?.HyperlinkList);
    set => UpdateField(ref _HyperlinkList, value, nameof(HyperlinkList));
  }
  private HyperlinkList? _HyperlinkList;

  /// <summary>
  ///   Specifies that one or more hyperlinks in this part were updated exclusively in this part by a producer. 
  ///   The next producer to open this document shall update the hyperlink relationships with the new hyperlinks specified in this part.
  /// </summary>
  [MultiCategory("Hyperlinks")]
  [OpenXmlType(typeof(DXEP.HyperlinksChanged))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.HyperlinksChanged))]
  public bool? HyperlinksChanged
  {
    get => _HyperlinksChanged ??= (bool?)GetProperty<bool?>(OpenXmlProperties?.HyperlinksChanged);
    set => UpdateField(ref _HyperlinksChanged, value, nameof(HyperlinksChanged));
  }
  private bool? _HyperlinksChanged;

  /// <summary>
  ///   Specifies the security level of a document as a numeric value.
  ///   Document security is defined as:
  ///   1 - Document is password protected.
  ///   2 - Document is recommended to be opened as read-only.
  ///   4 - Document is enforced to be opened as read-only.
  ///   8 - Document is locked for annotation
  /// </summary>
  [MultiCategory("Security")]
  [BuiltInProperty("Security")]
  [OpenXmlType(typeof(DXEP.DocumentSecurity))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.DocumentSecurity))]
  public DocumentSecurity? DocumentSecurity
  {
    get => _DocumentSecurity ??= (DocumentSecurity?)GetProperty<DocumentSecurity?>(OpenXmlProperties?.DocumentSecurity);
    set => UpdateField(ref _DocumentSecurity, value, nameof(DocumentSecurity));
  }
  private DocumentSecurity? _DocumentSecurity;

  /// <summary>
  ///   This element contains the signature of a digitally signed document.
  ///   This property is a mechanism used by legacy documents to store the digital signature of its binary
  ///   representation, and should be avoided in favor of the well-defined mechanism defined in Part 2. Any use of this
  ///   property should be for legacy compatibility only, and is application-defined. 
  /// </summary>
  [MultiCategory("Security")]
  [OpenXmlType(typeof(DXEP.DigitalSignature))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.DigitalSignature))]
  public DigitalSignature? DigitalSignature
  {
    get => _DigitalSignature ??= (DigitalSignature?)GetProperty<DigitalSignature?>(OpenXmlProperties?.DigitalSignature);
    set => UpdateField(ref _DigitalSignature, value, nameof(DigitalSignature));
  }
  private DigitalSignature? _DigitalSignature;

  /// <summary>
  ///   Specifies the name of the application that created this document.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Application name")]
  [DefaultValue("Microsoft Office Word")]
  [OpenXmlType(typeof(DXEP.Application))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.Application))]
  public string? Application
  {
    get => _Application ??= (string?)GetProperty<string?>(OpenXmlProperties?.Application);
    set => UpdateField(ref _Application, value, nameof(Application));
  }
  private string? _Application;

  /// <summary>
  ///   Specifies the version of the application which produced this document.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Application version")]
  [DefaultValue("16.0000")]
  [OpenXmlType(typeof(DXEP.ApplicationVersion))]
  [DataMember]
  [OpenXmlProperty(nameof(DXEP.Properties.ApplicationVersion))]
  public string? ApplicationVersion
  {
    get => _ApplicationVersion ??= (string?)GetProperty<string?>(OpenXmlProperties?.ApplicationVersion);
    set => UpdateField(ref _ApplicationVersion, value, nameof(ApplicationVersion));
  }
  private string? _ApplicationVersion;
}