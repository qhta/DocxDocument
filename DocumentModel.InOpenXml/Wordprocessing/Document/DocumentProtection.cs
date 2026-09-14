namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents document editing restrictions and protection settings in a WordprocessingML document.
/// This class provides properties for editing restrictions, formatting limitations, enforcement, cryptographic settings, password protection, and hashing details, enabling advanced security and access control for document editing and formatting.
/// </summary>
[OpenXmlType(typeof(DXW.DocumentProtection))]
[DataContract]
[XmlRoot("DocumentProtection", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
public partial class DocumentProtection: ModelElement<DXW.DocumentProtection>
{
  /// <summary>
  /// Document editing restrictions, specifying the allowed editing mode (e.g., read-only, tracked changes, comments).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.Edit))]
  public DocumentProtectionType? Edit
  {
    get => GetProperty<DocumentProtectionType>(ref _Edit, GetBackstageObject()?.Edit);
    set => SetProperty(ref _Edit, value);
  }
  private DocumentProtectionType? _Edit;

  /// <summary>
  /// Indicates whether only formatting with unlocked styles is allowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.Formatting))]
  public bool? Formatting
  {
    get => GetProperty<bool>(ref _Formatting, GetBackstageObject()?.Formatting);
    set => SetProperty(ref _Formatting, value);
  }
  private bool? _Formatting;

  /// <summary>
  /// Indicates whether document protection settings are enforced.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.Enforcement))]
  public bool? Enforcement
  {
    get => GetProperty<bool>(ref _Enforcement, GetBackstageObject()?.Enforcement);
    set => SetProperty(ref _Enforcement, value);
  }
  private bool? _Enforcement;

  /// <summary>
  /// Cryptographic provider type used for document protection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.CryptographicProviderType))]
  [Obsolete]
  public CryptProvider? CryptographicProviderType
  {
    get => GetProperty<CryptProvider>(ref _CryptographicProviderType, GetBackstageObject()?.CryptographicProviderType);
    set => SetProperty(ref _CryptographicProviderType, value);
  }
  private CryptProvider? _CryptographicProviderType;

  /// <summary>
  /// Cryptographic algorithm class used for document protection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.CryptographicAlgorithmClass))]
  [Obsolete]
  public CryptAlgorithmClass? CryptographicAlgorithmClass
  {
    get => GetProperty<CryptAlgorithmClass>(ref _CryptographicAlgorithmClass, GetBackstageObject()?.CryptographicAlgorithmClass);
    set => SetProperty(ref _CryptographicAlgorithmClass, value);
  }
  private CryptAlgorithmClass? _CryptographicAlgorithmClass;

  /// <summary>
  /// Cryptographic algorithm type used for document protection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.CryptographicAlgorithmType))]
  [Obsolete]
  public CryptAlgorithm? CryptographicAlgorithmType
  {
    get => GetProperty<CryptAlgorithm>(ref _CryptographicAlgorithmType, GetBackstageObject()?.CryptographicAlgorithmType);
    set => SetProperty(ref _CryptographicAlgorithmType, value);
  }
  private CryptAlgorithm? _CryptographicAlgorithmType;

  /// <summary>
  /// Cryptographic hashing algorithm identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.CryptographicAlgorithmSid))]
  [Obsolete]
  public Int32? CryptographicAlgorithmSid
  {
    get => GetProperty<int>(ref _CryptographicAlgorithmSid, GetBackstageObject()?.CryptographicAlgorithmSid);
    set => SetProperty(ref _CryptographicAlgorithmSid, value);
  }
  private Int32? _CryptographicAlgorithmSid;

  /// <summary>
  /// Number of iterations to run the hashing algorithm.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.CryptographicSpinCount))]
  [Obsolete]
  public UInt32? CryptographicSpinCount
  {
    get => GetProperty<uint>(ref _CryptographicSpinCount, GetBackstageObject()?.CryptographicSpinCount);
    set => SetProperty(ref _CryptographicSpinCount, value);
  }
  private UInt32? _CryptographicSpinCount;

  /// <summary>
  /// Name of the cryptographic provider used for document protection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.CryptographicProvider))]
  [Obsolete]
  public string? CryptographicProvider
  {
    get => GetProperty(ref _CryptographicProvider, GetBackstageObject()?.CryptographicProvider);
    set => SetProperty(ref _CryptographicProvider, value);
  }
  private string? _CryptographicProvider;

  /// <summary>
  /// Cryptographic algorithm extensibility identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.AlgorithmIdExtensibility))]
  [Obsolete]
  public HexInt? AlgorithmIdExtensibility
  {
    get => GetProperty<HexInt>(ref _AlgorithmIdExtensibility, GetBackstageObject()?.AlgorithmIdExtensibility);
    set => SetProperty(ref _AlgorithmIdExtensibility, value);
  }
  private HexInt? _AlgorithmIdExtensibility;

  /// <summary>
  /// Source of the algorithm extensibility identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.AlgorithmIdExtensibilitySource))]
  [Obsolete]
  public string? AlgorithmIdExtensibilitySource
  {
    get => GetProperty(ref _AlgorithmIdExtensibilitySource, GetBackstageObject()?.AlgorithmIdExtensibilitySource);
    set => SetProperty(ref _AlgorithmIdExtensibilitySource, value);
  }
  private string? _AlgorithmIdExtensibilitySource;

  /// <summary>
  /// Cryptographic provider type extensibility identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.CryptographicProviderTypeExtensibility))]
  [Obsolete]
  public HexInt? CryptographicProviderTypeExtensibility
  {
    get => GetProperty<HexInt>(ref _CryptographicProviderTypeExtensibility, GetBackstageObject()?.CryptographicProviderTypeExtensibility);
    set => SetProperty(ref _CryptographicProviderTypeExtensibility, value);
  }
  private HexInt? _CryptographicProviderTypeExtensibility;

  /// <summary>
  /// Source of the cryptographic provider type extensibility identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.CryptographicProviderTypeExtSource))]
  [Obsolete]
  public string? CryptographicProviderTypeExtSource
  {
    get => GetProperty(ref _CryptographicProviderTypeExtSource, GetBackstageObject()?.CryptographicProviderTypeExtSource);
    set => SetProperty(ref _CryptographicProviderTypeExtSource, value);
  }
  private string? _CryptographicProviderTypeExtSource;

  /// <summary>
  /// Password hash for document protection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.Hash))]
  [Obsolete]
  public Base64Binary? Hash
  {
    get => GetProperty<Base64Binary>(ref _Hash, GetBackstageObject()?.Hash);
    set => SetProperty(ref _Hash, value);
  }
  private Base64Binary? _Hash;

  /// <summary>
  /// Salt value for the password verifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.Salt))]
  [Obsolete]
  public Base64Binary? Salt
  {
    get => GetProperty<Base64Binary>(ref _Salt, GetBackstageObject()?.Salt);
    set => SetProperty(ref _Salt, value);
  }
  private Base64Binary? _Salt;

  /// <summary>
  /// Name of the cryptographic algorithm used for document protection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.AlgorithmName))]
  public string? AlgorithmName
  {
    get => GetProperty(ref _AlgorithmName, GetBackstageObject()?.AlgorithmName);
    set => SetProperty(ref _AlgorithmName, value);
  }
  private string? _AlgorithmName;

  /// <summary>
  /// Hash value for document protection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.HashValue))]
  public Base64Binary? HashValue
  {
    get => GetProperty<Base64Binary>(ref _HashValue, GetBackstageObject()?.HashValue);
    set => SetProperty(ref _HashValue, value);
  }
  private Base64Binary? _HashValue;

  /// <summary>
  /// Salt value for document protection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.SaltValue))]
  public Base64Binary? SaltValue
  {
    get => GetProperty<Base64Binary>(ref _SaltValue, GetBackstageObject()?.SaltValue);
    set => SetProperty(ref _SaltValue, value);
  }
  private Base64Binary? _SaltValue;

  /// <summary>
  /// Number of spin count iterations for hashing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentProtection.SpinCount))]
  public Int32? SpinCount
  {
    get => GetProperty<int>(ref _SpinCount, GetBackstageObject()?.SpinCount);
    set => SetProperty(ref _SpinCount, value);
  }
  private Int32? _SpinCount;
}