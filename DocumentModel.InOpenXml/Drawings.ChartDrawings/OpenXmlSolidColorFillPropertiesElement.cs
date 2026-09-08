namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the OpenXmlSolidColorFillPropertiesElement Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.OpenXmlSolidColorFillPropertiesElement))]
[DataContract]
[XmlRoot("OpenXmlSolidColorFillPropertiesElement", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class OpenXmlSolidColorFillPropertiesElement : ModelElement<DXO16DCD.OpenXmlSolidColorFillPropertiesElement>
{
  /// <summary>
  /// Color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorType))]
  public ColorType? Color { get => _Color; set => UpdateField(ref _Color, value); }
  private ColorType? _Color;
}