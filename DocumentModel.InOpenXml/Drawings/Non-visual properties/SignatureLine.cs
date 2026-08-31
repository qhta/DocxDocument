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
    get => _IsSignatureLine ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.IsSignatureLine);
    set => UpdateField(ref _IsSignatureLine, value, nameof(IsSignatureLine));
  }

  private bool? _IsSignatureLine;

  /// <summary>
  ///   Unique identifier for the signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.Id))]
  public string? Id
  {
    get => _Id ??= (string?)GetProperty<string?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  ///   Provider identifier for the signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.ProviderId))]
  public string? ProviderId
  {
    get => _ProviderId ??= (string?)GetProperty<string?>(GetBackstageElement()?.ProviderId);
    set => UpdateField(ref _ProviderId, value, nameof(ProviderId));
  }

  private string? _ProviderId;

  /// <summary>
  ///   Indicates whether signing instructions are set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SigningInstructionsSet))]
  public bool? SigningInstructionsSet
  {
    get => _SigningInstructionsSet ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.SigningInstructionsSet);
    set => UpdateField(ref _SigningInstructionsSet, value, nameof(SigningInstructionsSet));
  }

  private bool? _SigningInstructionsSet;

  /// <summary>
  ///   Indicates whether comments are allowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.AllowComments))]
  public bool? AllowComments
  {
    get => _AllowComments ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowComments);
    set => UpdateField(ref _AllowComments, value, nameof(AllowComments));
  }

  private bool? _AllowComments;

  /// <summary>
  ///   Indicates whether to show the signing date.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.ShowSignDate))]
  public bool? ShowSignDate
  {
    get => _ShowSignDate ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ShowSignDate);
    set => UpdateField(ref _ShowSignDate, value, nameof(ShowSignDate));
  }

  private bool? _ShowSignDate;

  /// <summary>
  ///   Suggested signer name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SuggestedSigner))]
  public string? SuggestedSigner
  {
    get => _SuggestedSigner ??= (string?)GetProperty<string?>(GetBackstageElement()?.SuggestedSigner);
    set => UpdateField(ref _SuggestedSigner, value, nameof(SuggestedSigner));
  }

  private string? _SuggestedSigner;

  /// <summary>
  ///   Additional suggested signer name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SuggestedSigner2))]
  public string? SuggestedSigner2
  {
    get => _SuggestedSigner2 ??= (string?)GetProperty<string?>(GetBackstageElement()?.SuggestedSigner2);
    set => UpdateField(ref _SuggestedSigner2, value, nameof(SuggestedSigner2));
  }

  private string? _SuggestedSigner2;

  /// <summary>
  ///   Suggested signer email address.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SuggestedSignerEmail))]
  public string? SuggestedSignerEmail
  {
    get => _SuggestedSignerEmail ??= (string?)GetProperty<string?>(GetBackstageElement()?.SuggestedSignerEmail);
    set => UpdateField(ref _SuggestedSignerEmail, value, nameof(SuggestedSignerEmail));
  }

  private string? _SuggestedSignerEmail;

  /// <summary>
  ///   Instructions for signing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SigningInstructions))]
  public string? SigningInstructions
  {
    get => _SigningInstructions ??= (string?)GetProperty<string?>(GetBackstageElement()?.SigningInstructions);
    set => UpdateField(ref _SigningInstructions, value, nameof(SigningInstructions));
  }

  private string? _SigningInstructions;

  /// <summary>
  ///   Additional XML data for the signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.AdditionalXml))]
  public string? AdditionalXml
  {
    get => _AdditionalXml ??= (string?)GetProperty<string?>(GetBackstageElement()?.AdditionalXml);
    set => UpdateField(ref _AdditionalXml, value, nameof(AdditionalXml));
  }

  private string? _AdditionalXml;

  /// <summary>
  ///   URL for the signature provider.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SignatureProviderUrl))]
  public string? SignatureProviderUrl
  {
    get => _SignatureProviderUrl ??= (string?)GetProperty<string?>(GetBackstageElement()?.SignatureProviderUrl);
    set => UpdateField(ref _SignatureProviderUrl, value, nameof(SignatureProviderUrl));
  }

  private string? _SignatureProviderUrl;
}