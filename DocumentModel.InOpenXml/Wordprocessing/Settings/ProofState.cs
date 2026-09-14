namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the spelling and grammatical checking state for a Wordprocessing document.
/// This class provides properties for tracking the state of spell checking and grammar checking, enabling applications to determine the proofing status of document content.
/// </summary>
[OpenXmlType(typeof(DXW.ProofState))]
[DataContract]
[XmlRoot("ProofState", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
public partial class ProofState: ModelElement<DXW.ProofState>
{
  /// <summary>
  /// Spell checking state, indicating the status of spelling checks in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ProofState.Spelling))]
  public ProofingState? Spelling
  {
    get => GetProperty<ProofingState>(ref _Spelling, GetBackstageObject()?.Spelling);
    set => SetProperty(ref _Spelling, value);
  }
  private ProofingState? _Spelling;

  /// <summary>
  /// Grammatical checking state, indicating the status of grammar checks in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ProofState.Grammar))]
  public ProofingState? Grammar
  {
    get => GetProperty<ProofingState>(ref _Grammar, GetBackstageObject()?.Grammar);
    set => SetProperty(ref _Grammar, value);
  }
  private ProofingState? _Grammar;
}