namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies additional information for a single comment in the current document.
/// This class extends <see cref = "CollectionItem"/> and provides properties for the paragraph identifier of the last paragraph in the comment, the parent comment's last paragraph identifier, and the completion status, enabling advanced tracking and management of comment threads and resolution status.
/// </summary>
[OpenXmlType(typeof(DXO13W.CommentEx))]
[DataContract]
[XmlRoot("CommentEx", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(CommentsEx))]
public partial class CommentEx: ModelElement<DXO13W.CommentEx>
{
  /// <summary>
  /// Paragraph identifier (paraId) of the last paragraph in the associated comment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.CommentEx.ParaId))]
  public HexInt? ParaId
  {
    get => GetProperty<HexInt>(ref _ParaId, GetBackstageObject()?.ParaId);
    set => SetProperty(ref _ParaId, value);
  }
  private HexInt? _ParaId;

  /// <summary>
  /// Paragraph identifier (paraId) of the last paragraph in the parent comment to which the associated comment is a reply.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.CommentEx.ParaIdParent))]
  public HexInt? ParaIdParent
  {
    get => GetProperty<HexInt>(ref _ParaIdParent, GetBackstageObject()?.ParaIdParent);
    set => SetProperty(ref _ParaIdParent, value);
  }
  private HexInt? _ParaIdParent;

  /// <summary>
  /// Indicates whether the associated comment is marked as done (resolved).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.CommentEx.Done))]
  public bool? Done
  {
    get => GetProperty<bool>(ref _Done, GetBackstageObject()?.Done);
    set => SetProperty(ref _Done, value);
  }
  private bool? _Done;
}