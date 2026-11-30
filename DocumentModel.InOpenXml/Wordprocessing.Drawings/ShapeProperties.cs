using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the set of visual properties for a shape in a Wordprocessing document.
/// This class provides configuration for geometry, fill, outline, effects, 3D settings, and other visual aspects of a shape.
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXO10WDS.ShapeProperties))]
[XmlRoot("ShapeProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class ShapeProperties: DocumentModel.Drawings.ShapeProperties<DXO10WDS.ShapeProperties>
{
  /// <summary>
  /// Extension list for additional shape properties. This property allows for the inclusion of custom or extended attributes that are not part of the standard shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapePropertiesExtensionList))]
  public ShapePropertiesExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ShapePropertiesExtensionList? _ExtensionList;
}