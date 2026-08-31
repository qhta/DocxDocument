namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a single comment annotation stored in the Comments part of a WordprocessingML document.
/// This class extends <see cref = "CollectionItem"/> and <see cref = "ElementCollection{CommentContent}"/>, providing properties for unique identification, author attribution, initials, creation/modification date, paragraph identifier, and durable identifier. Enables advanced tracking, management, and collaborative review of comments, supporting rich text, threaded discussions, and persistent references across document versions and platforms.
/// </summary>
[OpenXmlType(typeof(DXW.Comment))]
[DataContract]
[XmlRoot("Comment", Namespace = "DocumentModel.Wordprocessing")]
public partial class Comment: ModelElement<DXW.Comment>
{
  /// <summary>
  /// Unique identifier for this comment annotation, used to link comment range markers, associate replies, and reference comments in revision tracking.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Comment.Id))]
  public string? Id
  {
    get => _Id ??= (string?)GetProperty<string?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  /// Name of the author who created this comment, displayed in the comment balloon and review pane for attribution.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Comment.Author))]
  public string? Author
  {
    get => _Author ??= (string?)GetProperty<string?>(GetBackstageElement()?.Author);
    set => UpdateField(ref _Author, value, nameof(Author));
  }

  private string? _Author;

  /// <summary>
  /// Initials of the comment author, providing a compact representation for display in user Interop and comment blocks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Comment.Initials))]
  public string? Initials
  {
    get => _Initials ??= (string?)GetProperty<string?>(GetBackstageElement()?.Initials);
    set => UpdateField(ref _Initials, value, nameof(Initials));
  }

  private string? _Initials;

  /// <summary>
  /// Date and time when this comment was created or last modified, providing temporal context for document review activities.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Comment.Date))]
  public DateTime? Date
  {
    get => _Date ??= (DateTime?)GetProperty<DateTime?>(GetBackstageElement()?.Date);
    set => UpdateField(ref _Date, value, nameof(Date));
  }

  private DateTime? _Date;

  /// <summary>
  /// Hexadecimal identifier of the first paragraph in the comment content, used for tracking paragraph-level changes and synchronization.
  /// </summary>
  public HexInt? ParaId { get => _ParaId; set => UpdateField(ref _ParaId, value, nameof(ParaId)); }

  private HexInt? _ParaId;

  /// <summary>
  /// Durable identifier that persists across document versions and platforms, supporting consistent comment tracking and synchronization.
  /// </summary>
  public HexInt? DurableId { get => _DurableId; set => UpdateField(ref _DurableId, value, nameof(DurableId)); }

  private HexInt? _DurableId;
}