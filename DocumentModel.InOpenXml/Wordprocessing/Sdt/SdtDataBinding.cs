namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the data binding configuration for a structured document tag (SDT) in a Wordprocessing document.
/// This class provides properties for XML namespace prefix mappings, XPath expressions, and custom XML data storage IDs, enabling advanced binding of SDT content to XML data sources.
/// </summary>
[DataContract]
[XmlRoot("SdtDataBinding", Namespace = "DocumentModel.Wordprocessing")]
public partial class SdtDataBinding : ModelElement//<DXO10W.SdtDataBinding>
{
  /// <summary>
  /// XML namespace prefix mappings, specifying the prefixes used in XPath expressions for XML data binding.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("PrefixMappings")]
  public string? PrefixMappings
  {
    get => GetProperty(ref _PrefixMappings, GetBackstageElement(), "PrefixMappings");
    set => UpdateField(ref _PrefixMappings, value);
  }
  private string? _PrefixMappings;

  /// <summary>
  /// XPath expression used to locate the XML element for data binding.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("XPath")]
  public string? XPath
  {
    get => GetProperty(ref _XPath, GetBackstageElement(), "XPath");
    set => UpdateField(ref _XPath, value);
  }
  private string? _XPath;

  /// <summary>
  /// Custom XML data storage ID, identifying the XML data part to which the SDT is bound.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("StoreItemId")]
  public string? StoreItemId
  {
    get => GetProperty(ref _StoreItemId, GetBackstageElement(), "StoreItemId");
    set => UpdateField(ref _StoreItemId, value);
  }
  private string? _StoreItemId;
}