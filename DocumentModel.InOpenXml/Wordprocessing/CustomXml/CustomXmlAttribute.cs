namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a custom XML attribute in a WordprocessingML document.
/// This class extends <see cref = "CollectionItem"/> and provides properties for the attribute UriString, name, and value, enabling advanced storage and management of custom metadata or schema-specific attributes within custom XML parts.
/// </summary>
[OpenXmlType(typeof(DXW.CustomXmlAttribute))]
[DataContract]
[XmlRoot("CustomXmlAttribute", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(CustomXmlProperties))]
public partial class CustomXmlAttribute: ModelElement<DXW.CustomXmlAttribute>
{
  /// <summary>
  /// UriString of the custom XML attribute, specifying the namespace or schema context.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.CustomXmlAttribute.Uri))]
  public string? UriString
  {
    get => GetProperty(ref _UriString, GetBackstageObject()?.Uri);
    set => SetProperty(ref _UriString, value);
  }
  private string? _UriString;

  /// <summary>
  /// Name of the custom XML attribute.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.CustomXmlAttribute.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Value of the custom XML attribute.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.CustomXmlAttribute.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}