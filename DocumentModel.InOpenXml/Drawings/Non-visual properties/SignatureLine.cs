namespace DocumentModel.Drawings;

/// <summary>
///   Represents a signature line, including identification, provider, signer information, instructions, and display options.
/// </summary>
[OpenXmlType(typeof(DXO13D.SignatureLine))]
[DataContract]
[XmlRoot("SignatureLine", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(NonVisualPicturePropertiesExtension))]
public partial class SignatureLine: ModelElement<DXO13D.SignatureLine>
{
  /// <summary>
  ///   Indicates whether this element is a signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.IsSignatureLine))]
  public bool? IsSignatureLine
  {
    get => GetProperty<bool>(ref _IsSignatureLine, GetBackstageObject()?.IsSignatureLine);
    set => SetProperty(ref _IsSignatureLine, value);
  }
  private bool? _IsSignatureLine;

  /// <summary>
  ///   Unique identifier for the signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Provider identifier for the signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.ProviderId))]
  public string? ProviderId
  {
    get => GetProperty(ref _ProviderId, GetBackstageObject()?.ProviderId);
    set => SetProperty(ref _ProviderId, value);
  }
  private string? _ProviderId;

  /// <summary>
  ///   Indicates whether signing instructions are set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SigningInstructionsSet))]
  public bool? SigningInstructionsSet
  {
    get => GetProperty<bool>(ref _SigningInstructionsSet, GetBackstageObject()?.SigningInstructionsSet);
    set => SetProperty(ref _SigningInstructionsSet, value);
  }
  private bool? _SigningInstructionsSet;

  /// <summary>
  ///   Indicates whether comments are allowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.AllowComments))]
  public bool? AllowComments
  {
    get => GetProperty<bool>(ref _AllowComments, GetBackstageObject()?.AllowComments);
    set => SetProperty(ref _AllowComments, value);
  }
  private bool? _AllowComments;

  /// <summary>
  ///   Indicates whether to show the signing date.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.ShowSignDate))]
  public bool? ShowSignDate
  {
    get => GetProperty<bool>(ref _ShowSignDate, GetBackstageObject()?.ShowSignDate);
    set => SetProperty(ref _ShowSignDate, value);
  }
  private bool? _ShowSignDate;

  /// <summary>
  ///   Suggested signer name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SuggestedSigner))]
  public string? SuggestedSigner
  {
    get => GetProperty(ref _SuggestedSigner, GetBackstageObject()?.SuggestedSigner);
    set => SetProperty(ref _SuggestedSigner, value);
  }
  private string? _SuggestedSigner;

  /// <summary>
  ///   Additional suggested signer name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SuggestedSigner2))]
  public string? SuggestedSigner2
  {
    get => GetProperty(ref _SuggestedSigner2, GetBackstageObject()?.SuggestedSigner2);
    set => SetProperty(ref _SuggestedSigner2, value);
  }
  private string? _SuggestedSigner2;

  /// <summary>
  ///   Suggested signer email address.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SuggestedSignerEmail))]
  public string? SuggestedSignerEmail
  {
    get => GetProperty(ref _SuggestedSignerEmail, GetBackstageObject()?.SuggestedSignerEmail);
    set => SetProperty(ref _SuggestedSignerEmail, value);
  }
  private string? _SuggestedSignerEmail;

  /// <summary>
  ///   Instructions for signing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SigningInstructions))]
  public string? SigningInstructions
  {
    get => GetProperty(ref _SigningInstructions, GetBackstageObject()?.SigningInstructions);
    set => SetProperty(ref _SigningInstructions, value);
  }
  private string? _SigningInstructions;

  /// <summary>
  ///   Additional XML data for the signature line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.AdditionalXml))]
  public string? AdditionalXml
  {
    get => GetProperty(ref _AdditionalXml, GetBackstageObject()?.AdditionalXml);
    set => SetProperty(ref _AdditionalXml, value);
  }
  private string? _AdditionalXml;

  /// <summary>
  ///   URL for the signature provider.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.SignatureLine.SignatureProviderUrl))]
  public string? SignatureProviderUrl
  {
    get => GetProperty(ref _SignatureProviderUrl, GetBackstageObject()?.SignatureProviderUrl);
    set => SetProperty(ref _SignatureProviderUrl, value);
  }
  private string? _SignatureProviderUrl;
}