namespace DocumentModel.WebExtensions;

/// <summary>
///   Defines the WebExtensionProperty Class.
/// </summary>
[OpenXmlType(typeof(DXO13WE.WebExtensionProperty))]
[DataContract]
[XmlRoot("WebExtensionProperty", Namespace = "DocumentModel.WebExtensions")]
[ChildOf(typeof(WebExtensionPropertyBag))]
public class WebExtensionProperty : ModelElement<DXO13WE.WebExtensionProperty>
{
  /// <summary>
  /// Specifies the property name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionProperty.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Specifies the property value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionProperty.Value))]
  public string? Value
  {
    get => GetProperty(ref _Value, GetBackstageObject()?.Value);
    set => SetProperty(ref _Value, value);
  }
  private string? _Value;
}