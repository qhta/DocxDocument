namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
///   Defines the SolidColorFillProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RgbColorHex</description></item>
/// <item><description>DocumentModel.Wordprocessing.SchemeColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.SolidColorFillProperties))]
[DataContract]
[XmlRoot("SolidColorFillProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(FillTextEffect))]
public partial class SolidColorFillProperties : ModelElement<DXO10W.SolidColorFillProperties>
{
  /// <summary>
  ///   RgbColorModelHex.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.RgbColorModelHex))]
  public RgbColorHex? RgbColor
  {
    get => GetElement(ref _RgbColor, GetBackstageObject(), typeof(DXD.RgbColorModelHex));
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
    get => GetElement(ref _SchemeColor, GetBackstageObject(), typeof(DXD.SchemeColor));
    set => SetProperty(ref _SchemeColor, value);
  }
  private SchemeColor? _SchemeColor;
}
