namespace DocumentModel;

/// <summary>
///   Defines the ClassificationLabel Class.
/// </summary>
[OpenXmlType(typeof(DXO21MLMD.ClassificationLabel))]
[DataContract]
[XmlRoot("ClassificationLabel", Namespace = "DocumentModel")]
public partial class ClassificationLabel: ModelElement<DXO21MLMD.ClassificationLabel>
{
  /// <summary>
  ///   id
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Id))]
  public string? Id
  {
    get => _Id ??= (string?)GetProperty<string?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  ///   enabled
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Enabled))]
  public bool? Enabled
  {
    get => _Enabled ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value, nameof(Enabled));
  }

  private bool? _Enabled;

  /// <summary>
  ///   setDate
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.SetDate))]
  public string? SetDate
  {
    get => _SetDate ??= (string?)GetProperty<string?>(GetBackstageElement()?.SetDate);
    set => UpdateField(ref _SetDate, value, nameof(SetDate));
  }

  private string? _SetDate;

  /// <summary>
  ///   method
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Method))]
  public string? Method
  {
    get => _Method ??= (string?)GetProperty<string?>(GetBackstageElement()?.Method);
    set => UpdateField(ref _Method, value, nameof(Method));
  }

  private string? _Method;

  /// <summary>
  ///   name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Name))]
  public string? Name
  {
    get => _Name ??= (string?)GetProperty<string?>(GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  ///   siteId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.SiteId))]
  public string? SiteId
  {
    get => _SiteId ??= (string?)GetProperty<string?>(GetBackstageElement()?.SiteId);
    set => UpdateField(ref _SiteId, value, nameof(SiteId));
  }

  private string? _SiteId;

  /// <summary>
  ///   actionId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.ActionId))]
  public string? ActionId
  {
    get => _ActionId ??= (string?)GetProperty<string?>(GetBackstageElement()?.ActionId);
    set => UpdateField(ref _ActionId, value, nameof(ActionId));
  }

  private string? _ActionId;

  /// <summary>
  ///   contentBits
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.ContentBits))]
  public UInt32? ContentBits
  {
    get => _ContentBits ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.ContentBits);
    set => UpdateField(ref _ContentBits, value, nameof(ContentBits));
  }

  private UInt32? _ContentBits;

  /// <summary>
  ///   removed
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Removed))]
  public bool? Removed
  {
    get => _Removed ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Removed);
    set => UpdateField(ref _Removed, value, nameof(Removed));
  }

  private bool? _Removed;
}