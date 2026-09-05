namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a custom XML attribute in a WordprocessingML document.
/// This class extends <see cref = "CollectionItem"/> and provides properties for the attribute UriString, name, and value, enabling advanced storage and management of custom metadata or schema-specific attributes within custom XML parts.
/// </summary>
[OpenXmlType(typeof(DXW.CustomXmlAttribute))]
[DataContract]
[XmlRoot("CustomXmlAttribute", Namespace = "DocumentModel.Wordprocessing")]
public partial class CustomXmlAttribute: ModelElement<DXW.CustomXmlAttribute>
{
  /// <summary>
  /// UriString of the custom XML attribute, specifying the namespace or schema context.
  /// </summary>
  public string? UriString { get => _UriString; set => UpdateStringField(ref _UriString, value, nameof(UriString)); }

  private string? _UriString;

  /// <summary>
  /// Name of the custom XML attribute.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.CustomXmlAttribute.Name))]
  public string? Name
  {
    get => _Name ??= GetStringProperty(GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  /// Value of the custom XML attribute.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.CustomXmlAttribute.Val))]
  public string? Val
  {
    get => _Val ??= GetStringProperty(GetBackstageElement()?.Val);
    set => UpdateStringField(ref _Val, value, nameof(Val));
  }

  private string? _Val;
}