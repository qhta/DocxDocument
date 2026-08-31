namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a proofing error anchor in a WordprocessingML document.
/// This class extends <see cref = "ICommonContent"/> and provides a property for the proofing error type, enabling advanced tracking and management of spelling, grammar, or other proofing errors within the document content.
/// </summary>
[OpenXmlType(typeof(DXW.ProofError))]
[DataContract]
[XmlRoot("ProofError", Namespace = "DocumentModel.Wordprocessing")]
public partial class ProofError: ModelElement<DXW.ProofError>
{
  /// <summary>
  /// Proofing error anchor type, specifying the kind of proofing error (e.g., spelling, grammar).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ProofError.Type))]
  public ProofingError? Type
  {
    get => _Type ??= (ProofingError?)GetProperty<ProofingError?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private ProofingError? _Type;
}