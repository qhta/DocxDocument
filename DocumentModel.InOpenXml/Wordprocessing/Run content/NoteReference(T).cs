namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a footnote, endnote, or annotation reference in a text run in WordprocessingML documents.
/// A note reference is a run of automatically numbered text referencing a specific footnote, endnote, or annotation within the parent document, inheriting the reference mark numbering. Note references within a footnote or endnote are non-conformant.
/// </summary>
public abstract partial class NoteReference<T> : ModelElement<T>, IChildItem<Run> where T : DX.OpenXmlElement
{
  /// <summary>
  /// Specifies which interface (footnote, endnote, or annotation) is the target of this reference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Type")]
  public ReferenceType? Type
  {
    get => GetProperty(ref _type, GetBackstageObject(), "Type");
    set => SetProperty(ref _type, value);
  }
  private ReferenceType? _type;

  /// <summary>
  /// Indicates whether the footnote or endnote reference mark is suppressed, allowing for custom marks to follow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("CustomMarkFollows")]
  public bool? CustomMarkFollows
  {
    get => GetProperty(ref _CustomMarkFollows, GetBackstageObject(), "CustomMarkFollows");
    set => SetProperty(ref _CustomMarkFollows, value);
  }
  private bool? _CustomMarkFollows;

  /// <summary>
  /// Identifier of the referenced footnote, endnote, or annotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Id")]
  public long? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject(), "Id");
    set => SetProperty(ref _Id, value);
  }
  private long? _Id;
}