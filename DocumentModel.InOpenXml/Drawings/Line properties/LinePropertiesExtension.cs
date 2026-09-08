namespace DocumentModel.Drawings;

/// <summary>
///   Represents an extension for line properties, providing additional configuration or metadata.
/// </summary>
[OpenXmlType(typeof(DXD.LinePropertiesExtension))]
[DataContract]
[XmlRoot("LinePropertiesExtension", Namespace = "DocumentModel.Drawings")]
public partial class LinePropertiesExtension: ModelElement<DXD.LinePropertiesExtension>, IExtension
{
  /// <summary>
  ///   Sketch style properties for the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DSS.LineSketchStyleProperties))]
  public LineSketchStyleProperties? LineSketchStyleProperties
  {
    get => _LineSketchStyleProperties;
    set => UpdateField(ref _LineSketchStyleProperties, value);
  }

  private LineSketchStyleProperties? _LineSketchStyleProperties;

  /// <summary>
  ///  URI associated with the line properties extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LinePropertiesExtension.Uri))]
  public UriString? Uri
  {
    get => GetValueProperty<UriString>(ref _Uri, GetBackstageElement()?.Uri);
    set => UpdateField(ref _Uri, value);
  }

  private UriString? _Uri;
}