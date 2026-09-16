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
    get => GetElement(ref _CompatExtension, GetBackstageObject(), typeof(DXO10D.CompatExtension));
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
    get => GetElement(ref _BackgroundProperties, GetBackstageObject(), typeof(DXO13D.BackgroundProperties));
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
    get => GetElement(ref _CreationId, GetBackstageObject(), typeof(DXO16D.CreationId));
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
    get => GetElement(ref _PredecessorDrawingElementReference, GetBackstageObject(), typeof(DXO16D.PredecessorDrawingElementReference));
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
    get => GetElement(ref _Decorative, GetBackstageObject(), typeof(DXO19D.Decorative));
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
    get => GetElement(ref _ClassificationOutcome, GetBackstageObject(), typeof(DXO21DDC.ClassificationOutcome));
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
    get => GetElement(ref _ScriptLink, GetBackstageObject(), typeof(DXODY21SL.ScriptLink));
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
    get => GetProperty(ref _Uri, GetBackstageObject(),"Uri");
    set => SetProperty(ref _Uri, value);
  }
  private string? _Uri;
}
