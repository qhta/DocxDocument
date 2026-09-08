using DocumentModel.Drawings.Office.ScriptLink;

namespace DocumentModel.Drawings;
/// <summary>
/// Defines a collection of non-visual drawing properties extensions.
/// </summary>
[OpenXmlType(typeof(DXD.NonVisualDrawingPropertiesExtensionList))]
[DataContract]
[XmlRoot("NonVisualDrawingPropertiesExtensionList", Namespace = "DocumentModel.Drawings")]
public partial class NonVisualDrawingPropertiesExtensionList : ModelElementCollection<NonVisualDrawingPropertiesExtension, DXD.NonVisualDrawingPropertiesExtensionList, DXD.NonVisualDrawingPropertiesExtension>
{
  /// <summary>
  ///   Compatibility extension for handling legacy or platform-specific features.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.CompatExtension))]
  public CompatExtension? CompatExtension { get => _CompatExtension; set => UpdateField(ref _CompatExtension, value); }
  private CompatExtension? _CompatExtension;

  /// <summary>
  ///   Background properties for the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13D.BackgroundProperties))]
  public BackgroundProperties? BackgroundProperties { get => _BackgroundProperties; set => UpdateField(ref _BackgroundProperties, value); }
  private BackgroundProperties? _BackgroundProperties;

  /// <summary>
  ///   Unique creation identifier for the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16D.CreationId))]
  public CreationId? CreationId { get => _CreationId; set => UpdateField(ref _CreationId, value); }
  private CreationId? _CreationId;

  /// <summary>
  ///   Reference to a predecessor drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16D.PredecessorDrawingElementReference))]
  public PredecessorDrawingElementReference? PredecessorDrawingElementReference { get => _PredecessorDrawingElementReference; set => UpdateField(ref _PredecessorDrawingElementReference, value); }
  private PredecessorDrawingElementReference? _PredecessorDrawingElementReference;

  /// <summary>
  ///   Indicates whether the element is decorative.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO19D.Decorative))]
  public bool? Decorative { get => _Decorative; set => UpdateField(ref _Decorative, value); }
  private bool? _Decorative;

  /// <summary>
  ///   Classification outcome for accessibility or categorization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DDC.ClassificationOutcome))]
  public ClassificationOutcome? ClassificationOutcome { get => _ClassificationOutcome; set => UpdateField(ref _ClassificationOutcome, value); }
  private ClassificationOutcome? _ClassificationOutcome;

  /// <summary>
  ///   Script link associated with the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXODY21SL.ScriptLink))]
  public ScriptLink? ScriptLink { get => _ScriptLink; set => UpdateField(ref _ScriptLink, value); }
  private ScriptLink? _ScriptLink;

  /// <summary>
  /// Uri string associated with the extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingPropertiesExtension.Uri))]
  public string? Uri { get => _Uri; set => UpdateField(ref _Uri, value); }
  private string? _Uri;
}