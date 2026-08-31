namespace DocumentModel.WebExtensions;

/// <summary>
///   Defines the WebExtensionProperty Class.
/// </summary>
[OpenXmlType(typeof(DXO13WE.WebExtensionProperty))]
[DataContract]
[XmlRoot("WebExtensionProperty", Namespace = "DocumentModel.WebExtensions")]
public class WebExtensionProperty : ModelElement<DXO13WE.WebExtensionProperty>
{
  /// <summary>
  /// Specifies the property name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionProperty.Name))]
  public string? Name
  {
    get => _Name ??= (string?)GetProperty<string?>(GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value, nameof(Name));
  }
  private string? _Name;

  /// <summary>
  /// Specifies the property value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionProperty.Value))]
  public string? Value
  {
    get => _Value ??= (string?)GetProperty<string?>(GetBackstageElement()?.Value);
    set => UpdateField(ref _Value, value, nameof(Value));
  }
  private string? _Value;
}