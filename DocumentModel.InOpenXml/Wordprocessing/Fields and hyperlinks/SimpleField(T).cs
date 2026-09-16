namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the presence of a simple field at the current location in a WordprocessingML document.
/// The semantics of this field are defined via its field codes. Simple fields provide a way to insert dynamic content, such as references, calculations, or dates, using a single field code instruction.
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
[OpenXmlType(typeof(DXW.SimpleField))]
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
public abstract partial class SimpleField<T> : ModelElementWithItems<T>,
  IChildItem<Paragraph>, ISdtRunContent, IBidirectionalContent, DMM.IMathArgumentContent where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  /// Field codes for the simple field, as defined in the WordprocessingML schema (Ă‚Â§17.16.5).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SimpleField.Instruction))]
  public string? Instruction
  {
    get => GetProperty(ref _Instruction,GetBackstageObject(), "Instruction");
    set => SetProperty(ref _Instruction, value);
  }
  private string? _Instruction;

  /// <summary>
  /// Indicates that the parent field should not have its result recalculated, even if a recalculation is requested.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SimpleField.FieldLock))]
  public bool? FieldLock
  {
    get => GetProperty<bool>(ref _FieldLock, GetBackstageObject(), "FieldLock");
    set => SetProperty(ref _FieldLock, value);
  }
  private bool? _FieldLock;

  /// <summary>
  /// Indicates that the field result is invalidated (dirty) and should be updated before display if supported by the application.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SimpleField.Dirty))]
  public bool? Dirty
  {
    get => GetProperty<bool>(ref _Dirty, GetBackstageObject(), "Dirty");
    set => SetProperty(ref _Dirty, value);
  }
  private bool? _Dirty;

  /// <summary>
  /// Custom field data associated with the parent field, used to store additional application-defined data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SimpleField.FieldData))]
  public string? FieldData
  {
    get => GetProperty(ref _FieldData,GetBackstageObject(), "FieldData");
    set => SetProperty(ref _FieldData, value);
  }
  private string? _FieldData;
}
