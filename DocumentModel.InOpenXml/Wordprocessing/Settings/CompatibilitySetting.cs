namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a compatibility setting for a Wordprocessing document.
/// This class provides properties for the setting name, UriString, and value, enabling advanced configuration and management of compatibility options for document processing and rendering.
/// </summary>
[OpenXmlType(typeof(DXW.CompatibilitySetting))]
[DataContract]
[XmlRoot("CompatibilitySetting", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(CompatibilitySettings))]
public partial class CompatibilitySetting: ModelElement<DXW.CompatibilitySetting>
{
  /// <summary>
  /// Name of the compatibility setting, specifying the type of compatibility option.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.CompatibilitySetting.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// UriString associated with the compatibility setting, identifying the namespace or context for the setting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.CompatibilitySetting.Uri))]
  public string? UriString
  {
    get => GetProperty(ref _UriString, GetBackstageObject()?.Uri);
    set => SetProperty(ref _UriString, value);
  }
  private string? _UriString;

  /// <summary>
  /// Value of the compatibility setting, specifying the configuration or option value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.CompatibilitySetting.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}