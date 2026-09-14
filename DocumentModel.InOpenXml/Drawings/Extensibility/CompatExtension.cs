namespace DocumentModel.Drawings;

/// <summary>
///   Represents a compatibility extension element in DrawingML, providing additional metadata for shapes to support compatibility scenarios across Office versions or applications.
///   Includes a shape identifier and an associated URI for extension identification.
/// </summary>
[OpenXmlType(typeof(DXO10D.CompatExtension))]
[DataContract]
[XmlRoot("CompatExtension", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(NonVisualDrawingPropertiesExtension))]
[ChildOf(typeof(NonVisualDrawingPropertiesExtension<>))]
public partial class CompatExtension: ModelElement<DXO10D.CompatExtension>, IExtension
{
  /// <summary>
  ///   Identifier for the shape associated with this compatibility extension, used to link the extension to a specific shape in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.CompatExtension.ShapeId))]
  public string? ShapeId
  {
    get => GetProperty(ref _ShapeId, GetBackstageObject()?.ShapeId);
    set => SetProperty(ref _ShapeId, value);
  }
  private string? _ShapeId;

  /// <summary>
  ///   URI string associated with the compatibility extension, identifying the extension type or schema for compatibility purposes.
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
  public UriString? Uri
  {
    get => _Uri;
    set => SetProperty(ref _Uri, value);
  }
  private UriString? _Uri;
}