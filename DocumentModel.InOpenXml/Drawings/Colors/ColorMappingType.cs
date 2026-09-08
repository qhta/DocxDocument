namespace DocumentModel.Wordprocessing;
/// <summary>
///   Defines the color mapping type for drawing elements in a WordprocessingML or DrawingML document.
///   Provides configuration for mapping theme colors to specific uses in shapes, text, and backgrounds, and supports extensibility for additional color mapping data.
/// </summary>
[OpenXmlType(typeof(DXD.ColorMappingType))]
[DataContract]
[XmlRoot("ColorMappingType", Namespace = "DocumentModel.Wordprocessing")]
public partial class ColorMappingType : DMD.ColorMap<DXD.ColorMappingType>, IExtendableElement
{
  /// <summary>
  ///   The name of the color mapping or font scheme, used to identify the color mapping configuration for drawing elements.
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
  public string? Name
  {
    get => _Name;
    set => UpdateField(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   List of extension elements for the color mapping, allowing for future extensibility and application-specific color mapping data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMappingType.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}