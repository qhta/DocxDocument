namespace DocumentModel.Drawings;

/// <summary>
///   Represents an extension for line properties, providing additional configuration or metadata.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.LineSketchStyleProperties</description></item>
/// </list>
/// </remarks>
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
    get => GetElement<LineSketchStyleProperties?, DXO21DSS.LineSketchStyleProperties>(ref _LineSketchStyleProperties, GetBackstageObject());
    set => SetProperty(ref _LineSketchStyleProperties, value);
  }
  private LineSketchStyleProperties? _LineSketchStyleProperties;

  /// <summary>
  ///  URI associated with the line properties extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LinePropertiesExtension.Uri))]
  public UriString? Uri
  {
    get => GetProperty<UriString>(ref _Uri, GetBackstageObject()?.Uri);
    set => SetProperty(ref _Uri, value);
  }
  private UriString? _Uri;
}
