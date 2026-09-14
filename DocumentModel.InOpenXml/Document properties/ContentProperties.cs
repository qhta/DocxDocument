namespace DocumentModel.DocumentProperties;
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
  private DXEP.Properties? OpenXmlProperties => (DXEP.Properties?)base.GetBackstageObject();

  /// <summary>
  /// Retrieves the Open XML element that represents the updatable content properties for the current instance.
  /// </summary>
  /// <returns>An object representing the updatable Open XML content properties, or <see langword="null"/> if no properties are
  /// available.</returns>
  public override object? GetBackstageObject([CallerMemberName] string context = "")
  {
    var backstageObject = base.GetBackstageObject(context);
    if (backstageObject != null)
    {
      if (WordprocessingDocument != null)
      {
        backstageObject = WordprocessingDocument.GetExtendedFileProperties(true);
        SetBackstageObject(backstageObject, context);
      }
    }
    return backstageObject;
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

    var backstageObject = GetBackstageObject();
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
    get => GetProperty(ref _Template, OpenXmlProperties?.Template);
    set => SetProperty(ref _Template, value);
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
    get => GetProperty(ref _Manager, OpenXmlProperties?.Manager);
    set => SetProperty(ref _Manager, value);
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
    get => GetProperty(ref _Company, OpenXmlProperties?.Company);
    set => SetProperty(ref _Company, value);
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
    get => GetProperty(ref _PresentationFormat, OpenXmlProperties?.PresentationFormat);
    set => SetProperty(ref _PresentationFormat, value);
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
    get => GetProperty(ref _ScaleCrop, OpenXmlProperties?.ScaleCrop);
    set => SetProperty(ref _ScaleCrop, value);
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
    get => GetProperty<HeadingPairs>(ref _HeadingPairs, OpenXmlProperties?.HeadingPairs);
    set => SetProperty(ref _HeadingPairs, value);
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
    get => GetProperty<TitlesOfParts>(ref _TitlesOfParts, OpenXmlProperties?.TitlesOfParts);
    set => SetProperty(ref _TitlesOfParts, value);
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
    get => GetProperty<bool>(ref _LinksUpToDate, OpenXmlProperties?.LinksUpToDate);
    set => SetProperty(ref _LinksUpToDate, value);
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
    get => GetProperty<bool>(ref _SharedDocument, OpenXmlProperties?.SharedDocument);
    set => SetProperty(ref _SharedDocument, value);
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
    get => GetProperty(ref _HyperlinkBase, OpenXmlProperties?.HyperlinkBase);
    set => SetProperty(ref _HyperlinkBase, value);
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
    get => GetProperty<HyperlinkList>(ref _HyperlinkList, OpenXmlProperties?.HyperlinkList);
    set => SetProperty(ref _HyperlinkList, value);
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
    get => GetProperty<bool>(ref _HyperlinksChanged, OpenXmlProperties?.HyperlinksChanged);
    set => SetProperty(ref _HyperlinksChanged, value);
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
    get => GetProperty<DocumentSecurity>(ref _DocumentSecurity, OpenXmlProperties?.DocumentSecurity);
    set => SetProperty(ref _DocumentSecurity, value);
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
    get => GetProperty<DigitalSignature>(ref _DigitalSignature, OpenXmlProperties?.DigitalSignature);
    set => SetProperty(ref _DigitalSignature, value);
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
    get => GetProperty(ref _Application, OpenXmlProperties?.Application);
    set => SetProperty(ref _Application, value);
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
    get => GetProperty(ref _ApplicationVersion, OpenXmlProperties?.ApplicationVersion);
    set => SetProperty(ref _ApplicationVersion, value);
  }
  private string? _ApplicationVersion;
}