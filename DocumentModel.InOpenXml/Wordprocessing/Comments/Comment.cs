namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a single comment annotation stored in the Comments part of a WordprocessingML document.
/// This class extends <see cref = "CollectionItem"/> and <see cref = "ElementCollection{CommentContent}"/>, providing properties for unique identification, author attribution, initials, creation/modification date, paragraph identifier, and durable identifier. Enables advanced tracking, management, and collaborative review of comments, supporting rich text, threaded discussions, and persistent references across document versions and platforms.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.AltChunk</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlBlock</description></item>
/// <item><description>DocumentModel.Wordprocessing.Paragraph</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ProofError</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtBlock</description></item>
/// <item><description>DocumentModel.Wordprocessing.Table</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Comment))]
[DataContract]
[XmlRoot("Comment", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Comments))]
public partial class Comment: ModelElement<DXW.Comment>
{
  /// <summary>
  /// Unique identifier for this comment annotation, used to link comment range markers, associate replies, and reference comments in revision tracking.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Comment.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Name of the author who created this comment, displayed in the comment balloon and review pane for attribution.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Comment.Author))]
  public string? Author
  {
    get => GetProperty(ref _Author, GetBackstageObject()?.Author);
    set => SetProperty(ref _Author, value);
  }
  private string? _Author;

  /// <summary>
  /// Initials of the comment author, providing a compact representation for display in user Interop and comment blocks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Comment.Initials))]
  public string? Initials
  {
    get => GetProperty(ref _Initials, GetBackstageObject()?.Initials);
    set => SetProperty(ref _Initials, value);
  }
  private string? _Initials;

  /// <summary>
  /// Date and time when this comment was created or last modified, providing temporal context for document review activities.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Comment.Date))]
  public DateTime? Date
  {
    get => GetProperty<DateTime>(ref _Date, GetBackstageObject()?.Date);
    set => SetProperty(ref _Date, value);
  }
  private DateTime? _Date;
}
