namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the OpenXmlSolidColorFillPropertiesElement Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HslColor</description></item>
/// <item><description>DocumentModel.Drawings.PresetColor</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelHex</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelPercentage</description></item>
/// <item><description>DocumentModel.Drawings.SchemeColor</description></item>
/// <item><description>DocumentModel.Drawings.SystemColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.OpenXmlSolidColorFillPropertiesElement))]
[DataContract]
[XmlRoot("OpenXmlSolidColorFillPropertiesElement", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class OpenXmlSolidColorFillPropertiesElement : ModelElement<DXO16DCD.OpenXmlSolidColorFillPropertiesElement>
{
  /// <summary>
  /// Color.
  /// </summary>
  [DataMember]
  [OpenXmlElements(typeof(DXD.HslColor), typeof(DXD.PresetColor), typeof(DXD.RgbColorModelHex), typeof(DXD.RgbColorModelPercentage), typeof(DXD.SchemeColor), typeof(DXD.SystemColor))]
  public Color? Color
  {
    get => GetProperty(ref _Color);
    set => SetProperty(ref _Color, value);
  }
  private Color? _Color;
}
