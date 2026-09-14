namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a proofing error anchor in a WordprocessingML document.
/// This class extends <see cref = "ICommonContent"/> and provides a property for the proofing error type, enabling advanced tracking and management of spelling, grammar, or other proofing errors within the document content.
/// </summary>
[OpenXmlType(typeof(DXW.ProofError))]
[DataContract]
[XmlRoot("ProofError", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Base))]
[ChildOf(typeof(DMM.Degree))]
[ChildOf(typeof(DMM.Denominator))]
[ChildOf(typeof(DMM.FunctionName))]
[ChildOf(typeof(DMM.Limit))]
[ChildOf(typeof(DMM.Numerator))]
[ChildOf(typeof(DMM.OfficeMath))]
[ChildOf(typeof(DMM.Paragraph))]
[ChildOf(typeof(DMM.SubArgument))]
[ChildOf(typeof(DMM.SuperArgument))]
[ChildOf(typeof(AbstractBody<>))]
[ChildOf(typeof(BidirectionalEmbedding))]
[ChildOf(typeof(BidirectionalOverride))]
[ChildOf(typeof(Comment))]
[ChildOf(typeof(CustomXmlBlock))]
[ChildOf(typeof(CustomXmlCell))]
[ChildOf(typeof(CustomXmlRow))]
[ChildOf(typeof(Hyperlink))]
[ChildOf(typeof(HyperlinkRuby))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(RubyBase))]
[ChildOf(typeof(RunTrackChangeType))]
[ChildOf(typeof(SimpleField))]
[ChildOf(typeof(SimpleFieldRuby))]
[ChildOf(typeof(Table))]
public partial class ProofError: ModelElement<DXW.ProofError>
{
  /// <summary>
  /// Proofing error anchor type, specifying the kind of proofing error (e.g., spelling, grammar).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ProofError.Type))]
  public ProofingError? Type
  {
    get => GetProperty<ProofingError>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private ProofingError? _Type;
}