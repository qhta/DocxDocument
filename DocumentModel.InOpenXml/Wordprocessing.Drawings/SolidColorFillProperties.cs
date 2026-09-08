namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
///   Defines the SolidColorFillProperties Class.
/// </summary>
[OpenXmlType(typeof(DXO10W.SolidColorFillProperties))]
[DataContract]
[XmlRoot("SolidColorFillProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class SolidColorFillProperties : ModelElement<DXO10W.SolidColorFillProperties>
{
  /// <summary>
  ///   RgbColorModelHex.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.RgbColorModelHex))]
  public RgbColorHex? RgbColor { get => _RgbColor; set => UpdateField(ref _RgbColor, value); }
  private RgbColorHex? _RgbColor;

  /// <summary>
  ///   SchemeColor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.SchemeColor))]
  public SchemeColor? SchemeColor { get => _SchemeColor; set => UpdateField(ref _SchemeColor, value); }
  private SchemeColor? _SchemeColor;
}