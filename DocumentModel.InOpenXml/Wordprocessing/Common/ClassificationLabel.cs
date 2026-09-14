namespace DocumentModel;

/// <summary>
///   Defines the ClassificationLabel Class.
/// </summary>
[OpenXmlType(typeof(DXO21MLMD.ClassificationLabel))]
[DataContract]
[XmlRoot("ClassificationLabel", Namespace = "DocumentModel")]
[ChildOf(typeof(ClassificationLabelList))]
public partial class ClassificationLabel: ModelElement<DXO21MLMD.ClassificationLabel>
{
  /// <summary>
  ///   id
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   enabled
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Enabled))]
  public bool? Enabled
  {
    get => GetProperty<bool>(ref _Enabled, GetBackstageObject()?.Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private bool? _Enabled;

  /// <summary>
  ///   setDate
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.SetDate))]
  public string? SetDate
  {
    get => GetProperty(ref _SetDate, GetBackstageObject()?.SetDate);
    set => SetProperty(ref _SetDate, value);
  }
  private string? _SetDate;

  /// <summary>
  ///   method
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Method))]
  public string? Method
  {
    get => GetProperty(ref _Method, GetBackstageObject()?.Method);
    set => SetProperty(ref _Method, value);
  }
  private string? _Method;

  /// <summary>
  ///   name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   siteId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.SiteId))]
  public string? SiteId
  {
    get => GetProperty(ref _SiteId, GetBackstageObject()?.SiteId);
    set => SetProperty(ref _SiteId, value);
  }
  private string? _SiteId;

  /// <summary>
  ///   actionId
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.ActionId))]
  public string? ActionId
  {
    get => GetProperty(ref _ActionId, GetBackstageObject()?.ActionId);
    set => SetProperty(ref _ActionId, value);
  }
  private string? _ActionId;

  /// <summary>
  ///   contentBits
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.ContentBits))]
  public UInt32? ContentBits
  {
    get => GetProperty<uint>(ref _ContentBits, GetBackstageObject()?.ContentBits);
    set => SetProperty(ref _ContentBits, value);
  }
  private UInt32? _ContentBits;

  /// <summary>
  ///   removed
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21MLMD.ClassificationLabel.Removed))]
  public bool? Removed
  {
    get => GetProperty<bool>(ref _Removed, GetBackstageObject()?.Removed);
    set => SetProperty(ref _Removed, value);
  }
  private bool? _Removed;
}