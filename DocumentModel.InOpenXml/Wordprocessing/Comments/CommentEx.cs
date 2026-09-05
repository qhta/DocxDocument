namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies additional information for a single comment in the current document.
/// This class extends <see cref = "CollectionItem"/> and provides properties for the paragraph identifier of the last paragraph in the comment, the parent comment's last paragraph identifier, and the completion status, enabling advanced tracking and management of comment threads and resolution status.
/// </summary>
[OpenXmlType(typeof(DXO13W.CommentEx))]
[DataContract]
[XmlRoot("CommentEx", Namespace = "DocumentModel.Wordprocessing")]
public partial class CommentEx: ModelElement<DXO13W.CommentEx>
{
  /// <summary>
  /// Paragraph identifier (paraId) of the last paragraph in the associated comment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.CommentEx.ParaId))]
  public HexInt? ParaId
  {
    get => GetValueProperty<HexInt>(ref _ParaId, GetBackstageElement()?.ParaId);
    set => UpdateField(ref _ParaId, value);
  }

  private HexInt? _ParaId;

  /// <summary>
  /// Paragraph identifier (paraId) of the last paragraph in the parent comment to which the associated comment is a reply.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.CommentEx.ParaIdParent))]
  public HexInt? ParaIdParent
  {
    get => GetValueProperty<HexInt>(ref _ParaIdParent, GetBackstageElement()?.ParaIdParent);
    set => UpdateField(ref _ParaIdParent, value);
  }

  private HexInt? _ParaIdParent;

  /// <summary>
  /// Indicates whether the associated comment is marked as done (resolved).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.CommentEx.Done))]
  public bool? Done
  {
    get => GetValueProperty<bool>(ref _Done, GetBackstageElement()?.Done);
    set => UpdateField(ref _Done, value);
  }

  private bool? _Done;
}