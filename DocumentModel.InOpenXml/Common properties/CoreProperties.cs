namespace DocumentModel;
#pragma warning disable OOXML0001
/// <summary>
///   Collection of core properties, which represents document properties defined in Dublin Core standard
/// and Open Packaging Conventions
/// </summary>
[OpenXmlType(typeof(DXPP.IPackageProperties))]
[DataContract]
[XmlRoot("CoreProperties", Namespace = "DocumentModel")]
public partial class CoreProperties : BaseBuiltInProperties
{
  private DXPP.IPackageProperties? _PackageProperties;

  /// <summary>
  /// Default constructor.
  /// </summary>
  public CoreProperties() : base(KnownProperties)
  {
  }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name = "document">Wordprocessing document model</param>
  public CoreProperties(Wordprocessing.Document document) : this()
  {
    SetParent(document);
    if (document.WordprocessingDocument != null)
      AttachAndLoad(document.WordprocessingDocument);
  }

  /// <summary>
  /// Retrieves the Open XML element that represents the updatable package properties for the current instance.
  /// </summary>
  /// <returns>An object representing the updatable Open XML package properties, or <see langword="null"/> if no properties are
  /// available.</returns>
  public override object? GetBackstageObject([CallerMemberName] string context = "")  
  {
    if (WordprocessingDocument != null)
      return WordprocessingDocument.GetPackageProperties();
    return null;
  }

  /// <summary>
  ///   Assigns the wrapped OpenXml element instance.
  /// </summary>
  /// <param name = "element">The OpenXml element to assign.</param>
  /// <param name="context">The context for the operation.</param>
  public new void SetBackstageObject(object? element,[CallerMemberName] string context = "")
  {
    if (element == null)
      _PackageProperties = null;
    else if (element is DXPP.IPackageProperties packageProperties)
      _PackageProperties = packageProperties;
    else
      throw new ArgumentException($"Expected an element of type {typeof(DXPP.IPackageProperties).FullName}, but received {element.GetType().FullName}.");
  }

  /// <summary>
  /// Attach this instance to the specified wordprocessingDocument.
  /// Data is loaded from the wordprocessingDocument's CoreProperties part.
  /// </summary>
  /// <param name = "wordprocessingDocument">Document to attach to.</param>
  public sealed override void AttachAndLoad(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    var packageProperties = wordprocessingDocument.GetCoreProperties(true);
    if (packageProperties != null)
    {
      SetBackstageObject(packageProperties, "AttachAndLoad");
      LoadBackstageData("AttachAndLoad");
    }
  }

  /// <summary>
  /// Override of TryUpdateModelProperty that updates the attached OpenXmlElement with current data. 
  /// </summary>
  public override bool UpdateBackstageObject(object? context)
  {
    var backstageObject = GetBackstageObject();
    if (backstageObject != null)
    {
      UpdateData(backstageObject, context);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Loads data from the attached OpenXmlElement into the current instance.
  /// </summary>
  /// <param name="context">An optional context object for the load operation.</param>
  /// <returns>A boolean indicating whether the data was successfully loaded.</returns>
  public override bool LoadBackstageData(object? context) => LoadData(GetBackstageObject()!, context);

  /// <summary>
  /// Populates the properties of the current instance with values from the specified Open XML element.
  /// </summary>
  /// <remarks>This method matches properties by name between the Open XML element and the current instance.
  /// Only writable properties are set. Type conversion is performed if the property types do not match
  /// exactly.</remarks>
  /// <param name = "openXmlObject">The Open XML element containing property values to load. Must be an instance of the expected Open XML type.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  public override bool LoadData(object openXmlObject, object? context)
  {
    SetIsLoading(true);
    var currentType = GetType();
    var openXmlType = typeof(DXPP.IPackageProperties);
    foreach (var openXmlProperty in openXmlType.GetOpenXmlProperties())
    {
      var modelProperty = currentType.GetProperty(openXmlProperty.Name);
      if (modelProperty != null && modelProperty.CanWrite)
      {
        var openXmlValue = openXmlProperty.GetValue(openXmlObject);
        if (!modelProperty.PropertyType.IsInstanceOfType(openXmlValue))
          openXmlValue = OpenXmlModelConverter.ConvertTo(openXmlValue, modelProperty.PropertyType.GetNotNullableType());
        modelProperty.SetValue(this, openXmlValue);
      }
    }
    SetIsLoading(false);
    return true;
  }

  /// <summary>
  /// Updates the specified Open XML element with the current property values of this instance.
  /// </summary>
  /// <remarks>This method maps the public instance properties of the current object to properties of the Open
  /// XML element with matching names. Only properties that exist and are writable on the Open XML element are updated.
  /// Property values are converted to the appropriate Open XML types as needed.</remarks>
  /// <param name = "openXmlObject">The Open XML element to update. Must be an instance of the expected Open XML type that supports writable
  ///   properties corresponding to this model.</param>
  /// <param name="context">An optional context object for the update operation.</param>
  public override bool UpdateData(object openXmlObject, object? context)
  {
    var modelType = GetType();
    var openXmlType = typeof(DXPP.IPackageProperties);
    foreach (var modelProperty in modelType.GetModelProperties())
    {
      var openXmlProperty = openXmlType.GetProperty(modelProperty.Name);
      if (openXmlProperty != null && openXmlProperty.CanWrite)
      {
        var modelValue = modelProperty.GetValue(this);
        if (!openXmlProperty.PropertyType.IsInstanceOfType(modelValue))
          modelValue = OpenXmlModelConverter.ConvertTo(modelValue, openXmlProperty.PropertyType);
        openXmlProperty.SetValue(openXmlObject, modelValue);
      }
    }
    return true; 
  }

  /// <summary>
  /// Updates the corresponding Open XML property with the current value of the specified model property.
  /// </summary>
  /// <remarks>If the property value is not directly compatible with the Open XML property type, it will be
  /// converted before assignment. No action is taken if the specified property does not exist or cannot be
  /// updated.</remarks>
  /// <param name = "propertyName">The name of the model property whose value will be synchronized to the Open XML property. Must correspond to a
  /// property defined on this instance.</param>
  /// <param name="context">An optional context object that can be used to pass additional information for the update operation.</param>
  public override void UpdatePropertyData(string propertyName, object? context)
  {
    var openXmlElement = GetBackstageObject();
    if (openXmlElement == null)
      return;
    var modelProperty = this.GetType().GetProperty(propertyName);
    if (modelProperty == null)
      return;
    var openXmlType = typeof(DXPP.IPackageProperties);
    var openXmlProperty = openXmlType.GetProperty(modelProperty.Name);
    if (openXmlProperty == null)
      return;
    var modelValue = modelProperty.GetValue(this);
    if (!openXmlProperty.PropertyType.IsInstanceOfType(modelValue))
      modelValue = OpenXmlModelConverter.ConvertTo(modelValue, openXmlProperty.PropertyType);
    openXmlProperty.SetValue(openXmlElement, modelValue);
    if (WordprocessingDocument != null)
    {
      var coreProperties = WordprocessingDocument.GetCoreProperties(true);
    }
  }

  /// <summary>
  /// Copies data from the specified CoreProperties instance to this instance.
  /// </summary>
  /// <param name = "properties">CoreProperties instance containing the model property value.</param>
  public void CopyFrom(CoreProperties properties)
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
  ///   Provides a registry of known core property definitions for this type.
  /// </summary>
  public static KnownProperties KnownProperties => _KnownProperties ??= new KnownProperties(typeof(CoreProperties));

  private static KnownProperties? _KnownProperties;

  /// <summary>
  ///   The main title of the document, typically displayed in the title bar or metadata.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Title")]
  [DataMember]
  [OpenXmlProperty(nameof(CoreProperties.Title))]
  public string? Title 
  { 
    get => GetStringProperty(ref _Title, nameof(Title));
    set => UpdateStringField(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   The subject or topic of the document's content.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Subject")]
  [DataMember]
  [OpenXmlProperty(nameof(CoreProperties.Subject))]
  public string? Subject
  {
    get => GetStringProperty(ref _Subject, nameof(Subject));
    set => UpdateStringField(ref _Subject, value);
  }
  private string? _Subject;

  /// <summary>
  ///   The person or entity primarily responsible for creating the document content.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Author")]
  [DataMember]
  [OpenXmlProperty(nameof(CoreProperties.Creator))]
  public string? Creator
  {
    get => GetStringProperty(ref _Creator, nameof(Creator));
    set => UpdateStringField(ref _Creator, value);
  }
  private string? _Creator;

  /// <summary>
  ///   A delimited set of keywords to support searching and indexing. Typically a list of terms not available elsewhere in the properties. May use xml:lang for language identification and allow mixed content.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Keywords")]
  [DataMember]
  [OpenXmlProperty(nameof(CoreProperties.Keywords))]
  public string? Keywords
  {
    get => GetStringProperty(ref _Keywords, nameof(Keywords));
    set => UpdateStringField(ref _Keywords, value);
  }
  private string? _Keywords;

  /// <summary>
  ///   An explanation or abstract of the document content. May include a summary, table of contents, or free-text account of the content.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Comments")]
  [DataMember]
  [OpenXmlProperty(nameof(CoreProperties.Description))]
  public string? Description
  {
    get => GetStringProperty(ref _Description, nameof(Description));
    set => UpdateStringField(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  ///   The user who last modified the document. Identification is environment-specific (e.g., name, email, or employee ID).
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Last author")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.LastModifiedBy))]
  public string? LastModifiedBy
  {
    get => GetStringProperty(ref _LastModifiedBy, nameof(LastModifiedBy));
    set => UpdateStringField(ref _LastModifiedBy, value);
  }
  private string? _LastModifiedBy;

  /// <summary>
  ///   The revision number, typically incremented after each save or revision.
  /// </summary>
  [MultiCategory("Versioning")]
  [BuiltInProperty("Revision number")]
  public int? Revision
  {
    get => GetValueProperty<int>(ref _Revision, nameof(Revision));
    set => UpdateField(ref _Revision, value);
  }
  private int? _Revision;

  /// <summary>
  ///   The date and time when the document was last printed.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Last print date")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.LastPrinted))]
  public DateTime? LastPrinted
  {
    get => GetValueProperty<DateTime>(ref _LastPrinted, nameof(LastPrinted));
    set => UpdateField(ref _LastPrinted, value);
  }
  private DateTime? _LastPrinted;

  /// <summary>
  ///   The date and time when the document was created.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Creation date")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.Created))]
  public DateTime? Created
  {
    get => GetValueProperty<DateTime>(ref _Created, nameof(Created));
    set => UpdateField(ref _Created, value);
  }
  private DateTime? _Created;

  /// <summary>
  ///   The date and time when the document was last modified.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Last save time")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.Modified))]
  public DateTime? Modified
  {
    get => GetValueProperty<DateTime>(ref _Modified, nameof(Modified));
    set => UpdateField(ref _Modified, value);
  }
  private DateTime? _Modified;

  /// <summary>
  ///   A categorization of the document content, such as Resume, Letter, Proposal, or Technical Presentation. May be used for navigation or filtering.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Category")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.Category))]
  public string? Category
  {
    get => GetStringProperty(ref _Category, nameof(Category));
    set => UpdateStringField(ref _Category, value);
  }
  private string? _Category;

  /// <summary>
  ///   An unambiguous reference to the document within a given context.
  /// </summary>
  [MultiCategory("Identification")]
  [BuiltInProperty("Identifier")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.Identifier))]
  public string? Identifier
  {
    get => GetStringProperty(ref _Identifier, nameof(Identifier));
    set => UpdateStringField(ref _Identifier, value);
  }
  private string? _Identifier;

  /// <summary>
  ///   The type of content represented, as defined by a specific application.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Content type")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.ContentType))]
  public string? ContentType
  {
    get => GetStringProperty(ref _ContentType, nameof(ContentType));
    set => UpdateStringField(ref _ContentType, value);
  }
  private string? _ContentType;

  /// <summary>
  ///   The language of the document content, typically encoded per IETF RFC 3066.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Languages")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.Language))]
  public string? Language
  {
    get => GetStringProperty(ref _Language, nameof(Language));
    set => UpdateStringField(ref _Language, value);
  }
  private string? _Language;

  /// <summary>
  ///   The version number of the document, set by the user or application.
  /// </summary>
  [MultiCategory("Versioning")]
  [BuiltInProperty("Document version")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.Version))]
  public string? Version
  {
    get => GetStringProperty(ref _Version, nameof(Version));
    set => UpdateStringField(ref _Version, value);
  }
  private string? _Version;

  /// <summary>
  ///   The status of the document content, such as Draft, Reviewed, or Final.
  /// </summary>
  [MultiCategory("Base")]
  [BuiltInProperty("Content status")]
  [DataMember]
  [OpenXmlProperty(nameof(PackageProperties.ContentStatus))]
  public string? ContentStatus
  {
    get => GetStringProperty(ref _ContentStatus, nameof(ContentStatus));
    set => UpdateStringField(ref _ContentStatus, value);
  }
  private string? _ContentStatus;
}