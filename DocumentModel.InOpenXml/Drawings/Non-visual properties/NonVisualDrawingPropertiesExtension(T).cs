using DocumentModel.Drawings.Office;

namespace DocumentModel.Drawings;
/// <summary>
///   Represents an extension for non-visual drawing properties, providing additional metadata and configuration options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BackgroundProperties</description></item>
/// <item><description>DocumentModel.Drawings.ClassificationOutcome</description></item>
/// <item><description>DocumentModel.Drawings.CompatExtension</description></item>
/// <item><description>DocumentModel.Drawings.CreationId</description></item>
/// <item><description>DocumentModel.Drawings.Office.ScriptLink</description></item>
/// <item><description>DocumentModel.Drawings.PredecessorDrawingElementReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.NonVisualDrawingPropertiesExtension))]
[ChildOf(typeof(NonVisualDrawingPropertiesExtensionList))]
public partial class NonVisualDrawingPropertiesExtension<T> : ModelElement<T>, IExtension where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  ///   Compatibility extension for handling legacy or platform-specific features.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.CompatExtension))]
  public CompatExtension? CompatExtension
  {
    get => GetElement<CompatExtension?, DXO10D.CompatExtension>(ref _CompatExtension, GetBackstageObject());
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
    get => GetElement<BackgroundProperties?, DXO13D.BackgroundProperties>(ref _BackgroundProperties, GetBackstageObject());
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
    get => GetElement<CreationId?, DXO16D.CreationId>(ref _CreationId, GetBackstageObject());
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
    get => GetElement<PredecessorDrawingElementReference?, DXO16D.PredecessorDrawingElementReference>(ref _PredecessorDrawingElementReference, GetBackstageObject());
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
    get => GetElement<bool?, DXO19D.Decorative>(ref _Decorative, GetBackstageObject());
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
    get => GetElement<ClassificationOutcome?, DXO21DDC.ClassificationOutcome>(ref _ClassificationOutcome, GetBackstageObject());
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
    get => GetElement<ScriptLink?, DXODY21SL.ScriptLink>(ref _ScriptLink, GetBackstageObject());
    set => SetProperty(ref _ScriptLink, value);
  }
  private ScriptLink? _ScriptLink;

  /// <summary>
  /// Uri string associated with the extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingPropertiesExtension.Uri))]
  public UriString? Uri
  {
    get => GetProperty(ref _Uri, GetBackstageObject(),"Uri");
    set => SetProperty(ref _Uri, value);
  }
  private UriString? _Uri;
}
