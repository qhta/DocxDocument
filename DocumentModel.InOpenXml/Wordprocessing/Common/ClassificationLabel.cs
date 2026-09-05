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
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   enabled
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Enabled))]
  public bool? Enabled
  {
    get => GetValueProperty<bool>(ref _Enabled, GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value);
  }

  private bool? _Enabled;

  /// <summary>
  ///   setDate
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.SetDate))]
  public string? SetDate
  {
    get => GetStringProperty(ref _SetDate, GetBackstageElement()?.SetDate);
    set => UpdateStringField(ref _SetDate, value);
  }

  private string? _SetDate;

  /// <summary>
  ///   method
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Method))]
  public string? Method
  {
    get => GetStringProperty(ref _Method, GetBackstageElement()?.Method);
    set => UpdateStringField(ref _Method, value);
  }

  private string? _Method;

  /// <summary>
  ///   name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Name))]
  public string? Name
  {
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }

  private string? _Name;

  /// <summary>
  ///   siteId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.SiteId))]
  public string? SiteId
  {
    get => GetStringProperty(ref _SiteId, GetBackstageElement()?.SiteId);
    set => UpdateStringField(ref _SiteId, value);
  }

  private string? _SiteId;

  /// <summary>
  ///   actionId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.ActionId))]
  public string? ActionId
  {
    get => GetStringProperty(ref _ActionId, GetBackstageElement()?.ActionId);
    set => UpdateStringField(ref _ActionId, value);
  }

  private string? _ActionId;

  /// <summary>
  ///   contentBits
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.ContentBits))]
  public UInt32? ContentBits
  {
    get => GetValueProperty<uint>(ref _ContentBits, GetBackstageElement()?.ContentBits);
    set => UpdateField(ref _ContentBits, value);
  }

  private UInt32? _ContentBits;

  /// <summary>
  ///   removed
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Removed))]
  public bool? Removed
  {
    get => GetValueProperty<bool>(ref _Removed, GetBackstageElement()?.Removed);
    set => UpdateField(ref _Removed, value);
  }

  private bool? _Removed;
}