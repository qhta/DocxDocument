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
    get => GetElement<Inserted, DXW.Inserted>(ref _Inserted, GetBackstageElement());
    set => UpdateField(ref _Inserted, value, nameof(Inserted));
  }
  private Inserted? _Inserted;

  /// <summary>
  /// Indicates that the paragraph has been deleted, with revision tracking information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Deleted))]
  public Deleted? Deleted
  {
    get => GetElement<Deleted, DXW.Deleted>(ref _Deleted, GetBackstageElement());
    set => UpdateField(ref _Deleted, value, nameof(Deleted));
  }
  private Deleted? _Deleted;

  /// <summary>
  /// Indicates that the paragraph is the source of a move operation, with revision tracking information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MoveFrom))]
  public MoveFrom? MoveFrom
  {
    get => GetElement<MoveFrom, DXW.MoveFrom>(ref _MoveFrom, GetBackstageElement());
    set => UpdateField(ref _MoveFrom, value, nameof(MoveFrom));
  }
  private MoveFrom? _MoveFrom;


  /// <summary>
  /// Indicates that the paragraph is the destination of a move operation, with revision tracking information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MoveTo))]
  public MoveTo? MoveTo
  {
    get => GetElement<MoveTo, DXW.MoveTo>(ref _MoveTo, GetBackstageElement());
    set => UpdateField(ref _MoveTo, value, nameof(MoveTo));
  }
  private MoveTo? _MoveTo;

  /// <summary>
  /// Indicates that the paragraph has been inserted in conflict with edits made by other users.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ConflictInsertion))]
  public ConflictInsertion? ConflictInsertion
  {
    get => GetElement<ConflictInsertion, DXO10W.ConflictInsertion>(ref _ConflictInsertion, GetBackstageElement());
    set => UpdateField(ref _ConflictInsertion, value, nameof(ConflictInsertion));
  }
  private ConflictInsertion? _ConflictInsertion;


  /// <summary>
  /// Indicates that the paragraph has been deleted in conflict with edits made by other users.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ConflictDeletion))]
  public ConflictDeletion? ConflictDeletion
  {
    get => GetElement<ConflictDeletion, DXO10W.ConflictDeletion>(ref _ConflictDeletion, GetBackstageElement());
    set => UpdateField(ref _ConflictDeletion, value, nameof(ConflictDeletion));
  }
  private ConflictDeletion? _ConflictDeletion;


  /// <summary>
  /// Indicates that this run contains WordprocessingML to be handled as Office Open XML Math, allowing equations on empty paragraphs and marking the paragraph as part of an Office Math equation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.OfficeMath))]

  public bool? IsMath
  {
    get => GetElement<bool?, DXW.OfficeMath>(ref _IsMath, GetBackstageElement());
    set => UpdateField(ref _IsMath, value, nameof(IsMath));
  }
  private bool? _IsMath;
}