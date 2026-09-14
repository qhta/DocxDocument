using DocumentModel.Math;

namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the presence of a hyperlink at the current location in a WordprocessingML document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Accent</description></item>
/// <item><description>DocumentModel.Math.Bar</description></item>
/// <item><description>DocumentModel.Math.BorderBox</description></item>
/// <item><description>DocumentModel.Math.Box</description></item>
/// <item><description>DocumentModel.Math.Delimiter</description></item>
/// <item><description>DocumentModel.Math.EquationArray</description></item>
/// <item><description>DocumentModel.Math.Fraction</description></item>
/// <item><description>DocumentModel.Math.Function</description></item>
/// <item><description>DocumentModel.Math.GroupChar</description></item>
/// <item><description>DocumentModel.Math.LimitLower</description></item>
/// <item><description>DocumentModel.Math.LimitUpper</description></item>
/// <item><description>DocumentModel.Math.Matrix</description></item>
/// <item><description>DocumentModel.Math.Nary</description></item>
/// <item><description>DocumentModel.Math.OfficeMath</description></item>
/// <item><description>DocumentModel.Math.Paragraph</description></item>
/// <item><description>DocumentModel.Math.Phantom</description></item>
/// <item><description>DocumentModel.Math.PreSubSuper</description></item>
/// <item><description>DocumentModel.Math.Radical</description></item>
/// <item><description>DocumentModel.Math.Run</description></item>
/// <item><description>DocumentModel.Math.Subscript</description></item>
/// <item><description>DocumentModel.Math.SubSuperscript</description></item>
/// <item><description>DocumentModel.Math.Superscript</description></item>
/// <item><description>DocumentModel.Wordprocessing.BidirectionalEmbedding</description></item>
/// <item><description>DocumentModel.Wordprocessing.BidirectionalOverride</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ContentPart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlDelRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlDelRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlInsRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlInsRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.Hyperlink</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ProofError</description></item>
/// <item><description>DocumentModel.Wordprocessing.Run</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtRun</description></item>
/// <item><description>DocumentModel.Wordprocessing.SimpleField</description></item>
/// <item><description>DocumentModel.Wordprocessing.SubDocumentReference</description></item>
/// </list>
/// </remarks>
[ChildOf(typeof(DMM.Base))]
[ChildOf(typeof(DMM.Degree))]
[ChildOf(typeof(DMM.Denominator))]
[ChildOf(typeof(DMM.FunctionName))]
[ChildOf(typeof(DMM.Limit))]
[ChildOf(typeof(DMM.Numerator))]
[ChildOf(typeof(DMM.OfficeMath))]
[ChildOf(typeof(DMM.SubArgument))]
[ChildOf(typeof(DMM.SuperArgument))]
[ChildOf(typeof(BidirectionalEmbedding))]
[ChildOf(typeof(BidirectionalOverride))]
[ChildOf(typeof(Hyperlink))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(SimpleField))]
public abstract partial class Hyperlink<T> : ModelElement<T>, IChildItem<Paragraph>, ISdtRunContent, IBidirectionalContent, DMM.IMathArgumentContent where T : DX.OpenXmlElement
{
  /// <summary>
  /// Target frame for the hyperlink, specifying where the linked content should open.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.TargetFrame))]
  public string? TargetFrame
  {
    get => GetProperty(ref _TargetFrame, GetBackstageObject(),"TargetFrame");
    set => SetProperty(ref _TargetFrame, value);
  }
  private string? _TargetFrame;

  /// <summary>
  /// Tooltip text associated with the hyperlink, providing additional information to users.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.Tooltip))]
  public string? Tooltip
  {
    get => GetProperty(ref _Tooltip, GetBackstageObject(),"Tooltip");
    set => SetProperty(ref _Tooltip, value);
  }
  private string? _Tooltip;

  /// <summary>
  /// Location in the target document to which the hyperlink points.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.DocLocation))]
  public string? DocLocation
  {
    get => GetProperty(ref _DocLocation, GetBackstageObject(),"DocLocation");
    set => SetProperty(ref _DocLocation, value);
  }
  private string? _DocLocation;

  /// <summary>
  /// Indicates whether the hyperlink should be added to the list of viewed hyperlinks (history).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.History))]
  public bool? History
  {
    get => GetProperty(ref _History, GetBackstageObject(),"History");
    set => SetProperty(ref _History, value);
  }
  private bool? _History;

  /// <summary>
  /// Anchor within the target document for the hyperlink.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.Anchor))]
  public string? Anchor
  {
    get => GetProperty(ref _Anchor, GetBackstageObject(),"Anchor");
    set => SetProperty(ref _Anchor, value);
  }
  private string? _Anchor;

  /// <summary>
  /// Target identifier for the hyperlink, referencing the external or internal resource.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Hyperlink.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject(),"Id");
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;
}
