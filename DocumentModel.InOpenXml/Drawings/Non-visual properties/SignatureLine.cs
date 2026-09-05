namespace DocumentModel.Drawings;

/// <summary>
///   Represents a signature line, including identification, provider, signer information, instructions, and display options.
/// </summary>
[OpenXmlType(typeof(DXO13D.SignatureLine))]
[DataContract]
[XmlRoot("SignatureLine", Namespace = "DocumentModel.Drawings")]
public partial class SignatureLine: ModelElement<DXO13D.SignatureLine>
{
  /// <summary>
  ///   Indicates whether this element is a signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.IsSignatureLine))]
  public bool? IsSignatureLine
  {
    get => GetValueProperty<bool>(ref _IsSignatureLine, GetBackstageElement()?.IsSignatureLine);
    set => UpdateField(ref _IsSignatureLine, value);
  }

  private bool? _IsSignatureLine;

  /// <summary>
  ///   Unique identifier for the signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Provider identifier for the signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.ProviderId))]
  public string? ProviderId
  {
    get => GetStringProperty(ref _ProviderId, GetBackstageElement()?.ProviderId);
    set => UpdateStringField(ref _ProviderId, value);
  }

  private string? _ProviderId;

  /// <summary>
  ///   Indicates whether signing instructions are set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SigningInstructionsSet))]
  public bool? SigningInstructionsSet
  {
    get => GetValueProperty<bool>(ref _SigningInstructionsSet, GetBackstageElement()?.SigningInstructionsSet);
    set => UpdateField(ref _SigningInstructionsSet, value);
  }

  private bool? _SigningInstructionsSet;

  /// <summary>
  ///   Indicates whether comments are allowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.AllowComments))]
  public bool? AllowComments
  {
    get => GetValueProperty<bool>(ref _AllowComments, GetBackstageElement()?.AllowComments);
    set => UpdateField(ref _AllowComments, value);
  }

  private bool? _AllowComments;

  /// <summary>
  ///   Indicates whether to show the signing date.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.ShowSignDate))]
  public bool? ShowSignDate
  {
    get => GetValueProperty<bool>(ref _ShowSignDate, GetBackstageElement()?.ShowSignDate);
    set => UpdateField(ref _ShowSignDate, value);
  }

  private bool? _ShowSignDate;

  /// <summary>
  ///   Suggested signer name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SuggestedSigner))]
  public string? SuggestedSigner
  {
    get => GetStringProperty(ref _SuggestedSigner, GetBackstageElement()?.SuggestedSigner);
    set => UpdateStringField(ref _SuggestedSigner, value);
  }

  private string? _SuggestedSigner;

  /// <summary>
  ///   Additional suggested signer name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SuggestedSigner2))]
  public string? SuggestedSigner2
  {
    get => GetStringProperty(ref _SuggestedSigner2, GetBackstageElement()?.SuggestedSigner2);
    set => UpdateStringField(ref _SuggestedSigner2, value);
  }

  private string? _SuggestedSigner2;

  /// <summary>
  ///   Suggested signer email address.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SuggestedSignerEmail))]
  public string? SuggestedSignerEmail
  {
    get => GetStringProperty(ref _SuggestedSignerEmail, GetBackstageElement()?.SuggestedSignerEmail);
    set => UpdateStringField(ref _SuggestedSignerEmail, value);
  }

  private string? _SuggestedSignerEmail;

  /// <summary>
  ///   Instructions for signing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SigningInstructions))]
  public string? SigningInstructions
  {
    get => GetStringProperty(ref _SigningInstructions, GetBackstageElement()?.SigningInstructions);
    set => UpdateStringField(ref _SigningInstructions, value);
  }

  private string? _SigningInstructions;

  /// <summary>
  ///   Additional XML data for the signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.AdditionalXml))]
  public string? AdditionalXml
  {
    get => GetStringProperty(ref _AdditionalXml, GetBackstageElement()?.AdditionalXml);
    set => UpdateStringField(ref _AdditionalXml, value);
  }

  private string? _AdditionalXml;

  /// <summary>
  ///   URL for the signature provider.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SignatureProviderUrl))]
  public string? SignatureProviderUrl
  {
    get => GetStringProperty(ref _SignatureProviderUrl, GetBackstageElement()?.SignatureProviderUrl);
    set => UpdateStringField(ref _SignatureProviderUrl, value);
  }

  private string? _SignatureProviderUrl;
}