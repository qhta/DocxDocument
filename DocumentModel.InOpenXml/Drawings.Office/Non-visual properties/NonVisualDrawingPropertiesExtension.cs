namespace DocumentModel.Drawings;

/// <summary>
///   Represents an extension element for non-visual drawing properties in DrawingML/Office, providing additional metadata and configuration options for shapes, images, or graphical objects.
///   Enables extensibility for custom or future Office features by associating extra data with non-visual drawing properties.
/// </summary>
[OpenXmlType(typeof(DXD.NonVisualDrawingPropertiesExtension))]
[DataContract]
[XmlRoot("NonVisualDrawingPropertiesExtension", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(NonVisualDrawingPropertiesExtensionList))]
public partial class
  NonVisualDrawingPropertiesExtension : NonVisualDrawingProperties<DXD.NonVisualDrawingPropertiesExtension>, IExtension
{
  /// <summary>
  ///   URI string identifying the extension type or schema for the non-visual drawing properties extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingPropertiesExtension.Uri))]
  public UriString? Uri { get => GetProperty(ref _Uri); set => SetProperty(ref _Uri, value); }

  private UriString? _Uri;


  //   <item><description><see cref="T:DocumentFormat.OpenXml.Office.Drawing.Y2021.ScriptLink.ScriptLink" /> <c>&lt;asl:scriptLink&gt;</c></description></item>

  /// <summary>
  ///   Represents a unique identifier for the creation of the drawing element, used for tracking and referencing purposes in Office documents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16D.CreationId))]
  public string? CreationId
  {
    get => GetProperty(ref _CreationId); 
    set => SetProperty(ref _CreationId, value);
  }

  private string? _CreationId;

  /// <summary>
  ///  Represents background properties for the drawing element, allowing for configuration of background fill, color, and other visual aspects that affect the appearance of the drawing in Office documents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13D.BackgroundProperties))]
  public BackgroundProperties? BackgroundProperties
  {
    get => GetProperty(ref _BackgroundProperties);
    set => SetProperty(ref _BackgroundProperties, value);
  }
  private BackgroundProperties? _BackgroundProperties;

  /// <summary>
  ///  Indicates whether the drawing element is decorative, which can affect accessibility and rendering in Office documents. A value of true suggests that the element is purely decorative and may be ignored by assistive technologies.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO19D.Decorative))]
  public Boolean? Decorative
  { 
    get => GetProperty(ref _Decorative); 
    set => SetProperty(ref _Decorative, value);
  }
  private Boolean? _Decorative;

  /// <summary>
  /// Represents a reference to a predecessor drawing element, allowing for the establishment of relationships or dependencies between drawing elements in Office documents. This can be used for versioning, tracking changes, or maintaining consistency across related elements.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16D.PredecessorDrawingElementReference))]
  public string? PredecessorDrawingElementReference
  {
    get => GetProperty(ref _PredecessorDrawingElementReference);
    set => SetProperty(ref _PredecessorDrawingElementReference, value);
  }
  private string? _PredecessorDrawingElementReference;

  /// <summary>
  /// Represents the classification outcome for the drawing element, indicating the result of any classification or categorization processes applied to the element. This can be used for content management, compliance, or organizational purposes within Office documents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DDC.ClassificationOutcome))]
  public ClassificationOutcomeType? ClassificationOutcome
  {
    get => GetProperty(ref _ClassificationOutcome);
    set => SetProperty(ref _ClassificationOutcome, value);
  }
  private ClassificationOutcomeType? _ClassificationOutcome;

  /// <summary>
  /// Represents a link to a script associated with the drawing element, allowing for the execution of custom scripts or automation tasks in Office documents. This can be used to enhance interactivity, provide dynamic behavior, or implement custom functionality for the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOY21SL.ScriptLink))]
  public ScriptLink? ScriptLink
  {
    get => GetProperty(ref _ScriptLink);
    set => SetProperty(ref _ScriptLink, value);
  }
  private ScriptLink? _ScriptLink;

  /// <summary>
  ///   Compatibility extension for non-visual drawing properties, allowing for backward compatibility and support for legacy features in Office documents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.CompatExtension))]
  public CompatExtension? CompatExtension
  {
    get => GetProperty(ref _CompatExtension);
    set => SetProperty(ref _CompatExtension, value);
  }
  private CompatExtension? _CompatExtension;
}