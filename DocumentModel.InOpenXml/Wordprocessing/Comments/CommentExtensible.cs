namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies additional information about comments in the document.
/// This class provides properties for durable identifiers, UTC date information, intelligent placeholder status, and extension data, enabling advanced tracking, management, and extensibility of comment metadata and behaviors in WordprocessingML documents.
/// </summary>
[OpenXmlType(typeof(DXO21WCE.CommentExtensible))]
[DataContract]
[XmlRoot("CommentExtensible", Namespace = "DocumentModel.Wordprocessing")]
public partial class CommentExtensible: ModelElement<DXO21WCE.CommentExtensible>
{
  /// <summary>
  /// Identifier for the associated comment. Values must be greater than 0 and less than 0x7FFFFFFF.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21WCE.CommentExtensible.DurableId))]
  public HexInt? DurableId
  {
    get => _DurableId ??= (HexInt?)GetProperty<HexInt?>(GetBackstageElement()?.DurableId);
    set => UpdateField(ref _DurableId, value, nameof(DurableId));
  }

  private HexInt? _DurableId;

  /// <summary>
  /// Date information for the comment, defined in the UTC time zone.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21WCE.CommentExtensible.DateUtc))]
  public DateTime? DateUtc
  {
    get => _DateUtc ??= (DateTime?)GetProperty<DateTime?>(GetBackstageElement()?.DateUtc);
    set => UpdateField(ref _DateUtc, value, nameof(DateUtc));
  }

  private DateTime? _DateUtc;

  /// <summary>
  /// Indicates whether the comment is a follow-up (intelligent placeholder). If true, the content of the comment should be ignored. Must not be present on comments that are replies.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21WCE.CommentExtensible.IntelligentPlaceholder))]
  public bool? IntelligentPlaceholder
  {
    get => _IntelligentPlaceholder ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.IntelligentPlaceholder);
    set => UpdateField(ref _IntelligentPlaceholder, value, nameof(IntelligentPlaceholder));
  }

  private bool? _IntelligentPlaceholder;

  /// <summary>
  /// Additional information about a single comment, provided as an extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21WCE.CommentExtensible.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}