using DocumentModel.Drawings.Office;

namespace DocumentModel.Drawings;
/// <summary>
/// Defines a collection of non-visual drawing properties extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.NonVisualDrawingPropertiesExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.NonVisualDrawingPropertiesExtensionList))]
[DataContract]
[XmlRoot("NonVisualDrawingPropertiesExtensionList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualDrawingProperties))]
[ChildOf(typeof(DMD.ChartDrawings.NonVisualDrawingProperties))]
[ChildOf(typeof(DMD.Diagrams.NonVisualDrawingProperties))]
[ChildOf(typeof(NonVisualDrawingProperties))]
[ChildOf(typeof(DMDO.NonVisualDrawingProperties))]
[ChildOf(typeof(DMD.Pictures.NonVisualDrawingProperties))]
[ChildOf(typeof(DMWD.DocProperties))]
[ChildOf(typeof(DMWD.NonVisualDrawingProperties))]
public partial class NonVisualDrawingPropertiesExtensionList : ModelElementCollection<NonVisualDrawingPropertiesExtension, DXD.NonVisualDrawingPropertiesExtensionList, DXD.NonVisualDrawingPropertiesExtension>
{
  /// <summary>
  ///   Compatibility extension for handling legacy or platform-specific features.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.CompatExtension))]
  public CompatExtension? CompatExtension
  {
    get => GetProperty(ref _CompatExtension);
    set => SetProperty(ref _CompatExtension, value);
  }
  private CompatExtension? _CompatExtension;

  /// <summary>
  ///   Background properties for the drawing element.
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
  ///   Unique creation identifier for the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16D.CreationId))]
  public CreationId? CreationId
  {
    get => GetProperty(ref _CreationId);
    set => SetProperty(ref _CreationId, value);
  }
  private CreationId? _CreationId;

  /// <summary>
  ///   Reference to a predecessor drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16D.PredecessorDrawingElementReference))]
  public PredecessorDrawingElementReference? PredecessorDrawingElementReference
  {
    get => GetProperty(ref _PredecessorDrawingElementReference);
    set => SetProperty(ref _PredecessorDrawingElementReference, value);
  }
  private PredecessorDrawingElementReference? _PredecessorDrawingElementReference;

  /// <summary>
  ///   Indicates whether the element is decorative.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO19D.Decorative))]
  public bool? Decorative
  {
    get => GetProperty(ref _Decorative);
    set => SetProperty(ref _Decorative, value);
  }
  private bool? _Decorative;

  /// <summary>
  ///   Classification outcome for accessibility or categorization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DDC.ClassificationOutcome))]
  public ClassificationOutcome? ClassificationOutcome
  {
    get => GetProperty(ref _ClassificationOutcome);
    set => SetProperty(ref _ClassificationOutcome, value);
  }
  private ClassificationOutcome? _ClassificationOutcome;

  /// <summary>
  ///   Script link associated with the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXODY21SL.ScriptLink))]
  public ScriptLink? ScriptLink
  {
    get => GetProperty(ref _ScriptLink);
    set => SetProperty(ref _ScriptLink, value);
  }
  private ScriptLink? _ScriptLink;

  /// <summary>
  /// Uri string associated with the extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingPropertiesExtension.Uri))]
  public string? Uri
  {
    get => GetProperty(ref _Uri);
    set => SetProperty(ref _Uri, value);
  }
  private string? _Uri;
}
