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
  public RgbColorHex? RgbColor
  {
    get => GetElement<RgbColorHex?, DXD.RgbColorModelHex>(ref _RgbColor, GetBackstageElement());
    set => SetProperty(ref _RgbColor, value);
  }
  private RgbColorHex? _RgbColor;

  /// <summary>
  ///   SchemeColor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.SchemeColor))]
  public SchemeColor? SchemeColor
  {
    get => GetElement<SchemeColor?, DXD.SchemeColor>(ref _SchemeColor, GetBackstageElement());
    set => SetProperty(ref _SchemeColor, value);
  }
  private SchemeColor? _SchemeColor;
}