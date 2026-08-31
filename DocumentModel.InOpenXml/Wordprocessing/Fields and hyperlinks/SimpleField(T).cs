namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the presence of a simple field at the current location in a WordprocessingML document.
/// The semantics of this field are defined via its field codes. Simple fields provide a way to insert dynamic content, such as references, calculations, or dates, using a single field code instruction.
/// </summary>
public abstract partial class SimpleField<T> : ModelElementWithItems<T>,
  IParagraphContent, ISdtRunContent, IBidirectionalContent, DMM.IMathArgumentContent where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  /// Field codes for the simple field, as defined in the WordprocessingML schema (§17.16.5).
  /// </summary>
  [DataMember]
  public string? Instruction
  {
    get => _Instruction ??= (string?)GetProperty<string?>(GetBackstageElement(), "Instruction");
    set => UpdateField(ref _Instruction, value, nameof(Instruction));
  }
  private string? _Instruction;

  /// <summary>
  /// Indicates that the parent field should not have its result recalculated, even if a recalculation is requested.
  /// </summary>
  [DataMember]
  public bool? FieldLock
  {
    get => _FieldLock ??= (bool?)GetProperty<bool?>(GetBackstageElement(), "FieldLock");
    set => UpdateField(ref _FieldLock, value, nameof(FieldLock));
  }
  private bool? _FieldLock;

  /// <summary>
  /// Indicates that the field result is invalidated (dirty) and should be updated before display if supported by the application.
  /// </summary>
  [DataMember]
  public bool? Dirty
  {
    get => _Dirty ??= (bool?)GetProperty<bool?>(GetBackstageElement(), "Dirty");
    set => UpdateField(ref _Dirty, value, nameof(Dirty));
  }
  private bool? _Dirty;

  /// <summary>
  /// Custom field data associated with the parent field, used to store additional application-defined data.
  /// </summary>
  [DataMember]
  public string? FieldData
  {
    get => _FieldData ??= (string?)GetProperty<string?>(GetBackstageElement(), "FieldData");
    set => UpdateField(ref _FieldData, value, nameof(FieldData));
  }
  private string? _FieldData;
}