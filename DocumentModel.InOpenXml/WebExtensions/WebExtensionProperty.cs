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
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Specifies the property value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionProperty.Value))]
  public string? Value
  {
    get => GetStringProperty(ref _Value, GetBackstageElement()?.Value);
    set => UpdateStringField(ref _Value, value);
  }
  private string? _Value;
}