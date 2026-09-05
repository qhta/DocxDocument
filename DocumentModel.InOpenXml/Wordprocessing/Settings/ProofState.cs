namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the spelling and grammatical checking state for a Wordprocessing document.
/// This class provides properties for tracking the state of spell checking and grammar checking, enabling applications to determine the proofing status of document content.
/// </summary>
[OpenXmlType(typeof(DXW.ProofState))]
[DataContract]
[XmlRoot("ProofState", Namespace = "DocumentModel.Wordprocessing")]
public partial class ProofState: ModelElement<DXW.ProofState>
{
  /// <summary>
  /// Spell checking state, indicating the status of spelling checks in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ProofState.Spelling))]
  public ProofingState? Spelling
  {
    get => GetValueProperty<ProofingState>(ref _Spelling, GetBackstageElement()?.Spelling);
    set => UpdateField(ref _Spelling, value);
  }

  private ProofingState? _Spelling;

  /// <summary>
  /// Grammatical checking state, indicating the status of grammar checks in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ProofState.Grammar))]
  public ProofingState? Grammar
  {
    get => GetValueProperty<ProofingState>(ref _Grammar, GetBackstageElement()?.Grammar);
    set => UpdateField(ref _Grammar, value);
  }

  private ProofingState? _Grammar;
}