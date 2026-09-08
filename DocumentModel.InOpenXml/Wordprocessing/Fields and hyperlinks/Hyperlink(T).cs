using DocumentModel.Math;

namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the presence of a hyperlink at the current location in a WordprocessingML document.
/// This class extends <see cref = "IParagraphContent"/>, <see cref = "ISdtRunContent"/>, <see cref = "IBidirectionalContent"/>, and <see cref = "IMathArgumentContent"/>, enabling advanced linking, navigation, and integration of hyperlinks within paragraphs, structured document tags, bidirectional content, and mathematical arguments.
/// </summary>
public abstract partial class Hyperlink<T> : ModelElement<T>, IParagraphContent, ISdtRunContent, IBidirectionalContent, DMM.IMathArgumentContent where T : DX.OpenXmlElement
{
  /// <summary>
  /// Target frame for the hyperlink, specifying where the linked content should open.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.TargetFrame))]
  public string? TargetFrame
  {
    get => GetProperty(ref _TargetFrame, GetBackstageElement(),"TargetFrame");
    set => UpdateField(ref _TargetFrame, value);
  }
  private string? _TargetFrame;

  /// <summary>
  /// Tooltip text associated with the hyperlink, providing additional information to users.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.Tooltip))]
  public string? Tooltip
  {
    get => GetProperty(ref _Tooltip, GetBackstageElement(),"Tooltip");
    set => UpdateField(ref _Tooltip, value);
  }
  private string? _Tooltip;

  /// <summary>
  /// Location in the target document to which the hyperlink points.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.DocLocation))]
  public string? DocLocation
  {
    get => GetProperty(ref _DocLocation, GetBackstageElement(),"DocLocation");
    set => UpdateField(ref _DocLocation, value);
  }
  private string? _DocLocation;

  /// <summary>
  /// Indicates whether the hyperlink should be added to the list of viewed hyperlinks (history).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.History))]
  public bool? History
  {
    get => GetProperty(ref _History, GetBackstageElement(),"History");
    set => UpdateField(ref _History, value);
  }
  private bool? _History;

  /// <summary>
  /// Anchor within the target document for the hyperlink.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.Anchor))]
  public string? Anchor
  {
    get => GetProperty(ref _Anchor, GetBackstageElement(),"Anchor");
    set => UpdateField(ref _Anchor, value);
  }
  private string? _Anchor;

  /// <summary>
  /// Target identifier for the hyperlink, referencing the external or internal resource.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement(),"Id");
    set => UpdateField(ref _Id, value);
  }
  private string? _Id;
}