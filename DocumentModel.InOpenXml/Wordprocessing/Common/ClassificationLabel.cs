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
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  ///   enabled
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Enabled))]
  public bool? Enabled
  {
    get => _Enabled ??= GetValueProperty<bool>(GetBackstageElement()?.Enabled);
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
    get => _SetDate ??= GetStringProperty(GetBackstageElement()?.SetDate);
    set => UpdateStringField(ref _SetDate, value, nameof(SetDate));
  }

  private string? _SetDate;

  /// <summary>
  ///   method
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Method))]
  public string? Method
  {
    get => _Method ??= GetStringProperty(GetBackstageElement()?.Method);
    set => UpdateStringField(ref _Method, value, nameof(Method));
  }

  private string? _Method;

  /// <summary>
  ///   name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Name))]
  public string? Name
  {
    get => _Name ??= GetStringProperty(GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  ///   siteId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.SiteId))]
  public string? SiteId
  {
    get => _SiteId ??= GetStringProperty(GetBackstageElement()?.SiteId);
    set => UpdateStringField(ref _SiteId, value, nameof(SiteId));
  }

  private string? _SiteId;

  /// <summary>
  ///   actionId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.ActionId))]
  public string? ActionId
  {
    get => _ActionId ??= GetStringProperty(GetBackstageElement()?.ActionId);
    set => UpdateStringField(ref _ActionId, value, nameof(ActionId));
  }

  private string? _ActionId;

  /// <summary>
  ///   contentBits
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.ContentBits))]
  public UInt32? ContentBits
  {
    get => _ContentBits ??= GetValueProperty<uint>(GetBackstageElement()?.ContentBits);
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
    get => _Removed ??= GetValueProperty<bool>(GetBackstageElement()?.Removed);
    set => UpdateField(ref _Removed, value, nameof(Removed));
  }

  private bool? _Removed;
}