namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies additional information about comments in the document.
/// This class provides properties for durable identifiers, UTC date information, intelligent placeholder status, and extension data, enabling advanced tracking, management, and extensibility of comment metadata and behaviors in WordprocessingML documents.
/// </summary>
[OpenXmlType(typeof(DXO21WCE.CommentExtensible))]
[DataContract]
[XmlRoot("CommentExtensible", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(CommentsExtensible))]
public partial class CommentExtensible: ModelElement<DXO21WCE.CommentExtensible>
{
  /// <summary>
  /// Identifier for the associated comment. Values must be greater than 0 and less than 0x7FFFFFFF.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21WCE.CommentExtensible.DurableId))]
  public HexInt? DurableId
  {
    get => GetProperty<HexInt>(ref _DurableId, GetBackstageObject()?.DurableId);
    set => SetProperty(ref _DurableId, value);
  }
  private HexInt? _DurableId;

  /// <summary>
  /// Date information for the comment, defined in the UTC time zone.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21WCE.CommentExtensible.DateUtc))]
  public DateTime? DateUtc
  {
    get => GetProperty<DateTime>(ref _DateUtc, GetBackstageObject()?.DateUtc);
    set => SetProperty(ref _DateUtc, value);
  }
  private DateTime? _DateUtc;

  /// <summary>
  /// Indicates whether the comment is a follow-up (intelligent placeholder). If true, the content of the comment should be ignored. Must not be present on comments that are replies.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21WCE.CommentExtensible.IntelligentPlaceholder))]
  public bool? IntelligentPlaceholder
  {
    get => GetProperty<bool>(ref _IntelligentPlaceholder, GetBackstageObject()?.IntelligentPlaceholder);
    set => SetProperty(ref _IntelligentPlaceholder, value);
  }
  private bool? _IntelligentPlaceholder;

  /// <summary>
  /// Additional information about a single comment, provided as an extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21WCE.CommentExtensible.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}