namespace DocumentModel.Vml;

/// <summary>
///   Digital Signature Distance.
/// </summary>
[OpenXmlType(typeof(DXVO.SignatureLine))]
[DataContract]
[XmlRoot("SignatureLine", Namespace = "DocumentModel.Vml")]
public partial class SignatureLine: ModelElement<DXVO.SignatureLine>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Signature Distance Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.IsSignatureLine))]
  public bool? IsSignatureLine
  {
    get => GetProperty<bool>(ref _IsSignatureLine, GetBackstageElement()?.IsSignatureLine);
    set => SetProperty(ref _IsSignatureLine, value);
  }
  private bool? _IsSignatureLine;

  /// <summary>
  ///   Unique ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Signature Provider ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.ProviderId))]
  public string? ProviderId
  {
    get => GetProperty(ref _ProviderId, GetBackstageElement()?.ProviderId);
    set => SetProperty(ref _ProviderId, value);
  }
  private string? _ProviderId;

  /// <summary>
  ///   Use Signing Instructions Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.SigningInstructionsSet))]
  public bool? SigningInstructionsSet
  {
    get => GetProperty<bool>(ref _SigningInstructionsSet, GetBackstageElement()?.SigningInstructionsSet);
    set => SetProperty(ref _SigningInstructionsSet, value);
  }
  private bool? _SigningInstructionsSet;

  /// <summary>
  ///   User-specified Comments Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.AllowComments))]
  public bool? AllowComments
  {
    get => GetProperty<bool>(ref _AllowComments, GetBackstageElement()?.AllowComments);
    set => SetProperty(ref _AllowComments, value);
  }
  private bool? _AllowComments;

  /// <summary>
  ///   Show Signed Date Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.ShowSignDate))]
  public bool? ShowSignDate
  {
    get => GetProperty<bool>(ref _ShowSignDate, GetBackstageElement()?.ShowSignDate);
    set => SetProperty(ref _ShowSignDate, value);
  }
  private bool? _ShowSignDate;

  /// <summary>
  ///   Suggested Signer Distance 1
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.SuggestedSigner))]
  public string? SuggestedSigner
  {
    get => GetProperty(ref _SuggestedSigner, GetBackstageElement()?.SuggestedSigner);
    set => SetProperty(ref _SuggestedSigner, value);
  }
  private string? _SuggestedSigner;

  /// <summary>
  ///   Suggested Signer Distance 2
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.SuggestedSigner2))]
  public string? SuggestedSigner2
  {
    get => GetProperty(ref _SuggestedSigner2, GetBackstageElement()?.SuggestedSigner2);
    set => SetProperty(ref _SuggestedSigner2, value);
  }
  private string? _SuggestedSigner2;

  /// <summary>
  ///   Suggested Signer E-mail Address
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.SuggestedSignerEmail))]
  public string? SuggestedSignerEmail
  {
    get => GetProperty(ref _SuggestedSignerEmail, GetBackstageElement()?.SuggestedSignerEmail);
    set => SetProperty(ref _SuggestedSignerEmail, value);
  }
  private string? _SuggestedSignerEmail;

  /// <summary>
  ///   Instructions for Signing
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.SigningInstructions))]
  public string? SigningInstructions
  {
    get => GetProperty(ref _SigningInstructions, GetBackstageElement()?.SigningInstructions);
    set => SetProperty(ref _SigningInstructions, value);
  }
  private string? _SigningInstructions;

  /// <summary>
  ///   Additional Signature Information
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.AdditionalXml))]
  public string? AdditionalXml
  {
    get => GetProperty(ref _AdditionalXml, GetBackstageElement()?.AdditionalXml);
    set => SetProperty(ref _AdditionalXml, value);
  }
  private string? _AdditionalXml;

  /// <summary>
  ///   Signature Provider Download URL
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.SignatureLine.SignatureProviderUrl))]
  public string? SignatureProviderUrl
  {
    get => GetProperty(ref _SignatureProviderUrl, GetBackstageElement()?.SignatureProviderUrl);
    set => SetProperty(ref _SignatureProviderUrl, value);
  }
  private string? _SignatureProviderUrl;
}