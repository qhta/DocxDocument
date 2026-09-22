namespace DocumentModel.Wordprocessing;
/// <summary>
/// Base interface for ParagraphMarkRunProperties classes, containing properties specific to paragraph mark runs
/// that are not applied to <see cref = "ExtBaseRunProperties"/>.
/// Provides support for revision tracking, conflict handling, and Office Math indication on paragraph marks.
/// </summary>
public abstract partial class BaseParagraphMarkRunProperties<T> : ExtBaseRunProperties<T> where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  /// Indicates that the paragraph has been inserted, with revision tracking information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Inserted))]
  public Inserted? Inserted
  {
    get => GetProperty(ref _Inserted);
    set => SetProperty(ref _Inserted, value);
  }
  private Inserted? _Inserted;

  /// <summary>
  /// Indicates that the paragraph has been deleted, with revision tracking information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Deleted))]
  public Deleted? Deleted
  {
    get => GetProperty(ref _Deleted);
    set => SetProperty(ref _Deleted, value);
  }
  private Deleted? _Deleted;

  /// <summary>
  /// Indicates that the paragraph is the source of a move operation, with revision tracking information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MoveFrom))]
  public MoveFrom? MoveFrom
  {
    get => GetProperty(ref _MoveFrom);
    set => SetProperty(ref _MoveFrom, value);
  }
  private MoveFrom? _MoveFrom;

  /// <summary>
  /// Indicates that the paragraph is the destination of a move operation, with revision tracking information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MoveTo))]
  public MoveTo? MoveTo
  {
    get => GetProperty(ref _MoveTo);
    set => SetProperty(ref _MoveTo, value);
  }
  private MoveTo? _MoveTo;

  /// <summary>
  /// Indicates that the paragraph has been inserted in conflict with edits made by other users.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ConflictInsertion))]
  public ConflictInsertion? ConflictInsertion
  {
    get => GetProperty(ref _ConflictInsertion);
    set => SetProperty(ref _ConflictInsertion, value);
  }
  private ConflictInsertion? _ConflictInsertion;

  /// <summary>
  /// Indicates that the paragraph has been deleted in conflict with edits made by other users.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ConflictDeletion))]
  public ConflictDeletion? ConflictDeletion
  {
    get => GetProperty(ref _ConflictDeletion);
    set => SetProperty(ref _ConflictDeletion, value);
  }
  private ConflictDeletion? _ConflictDeletion;

  /// <summary>
  /// Indicates that this run contains WordprocessingML to be handled as Office Open XML Math, allowing equations on empty paragraphs and marking the paragraph as part of an Office Math equation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.OfficeMath))]

  public bool? IsMath
  {
    get => GetProperty(ref _IsMath);
    set => SetProperty(ref _IsMath, value);
  }
  private bool? _IsMath;
}