namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the MaxColorSolidColorFillProperties Class.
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
[XmlRoot("SolidColorFillProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(DMWD.FillTextEffect))]
public partial class SolidColorFillProperties : ModelElement<DXO10W.SolidColorFillProperties>
{
  /// <summary>
  ///  Color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorType))]
  public ColorType? Color
  {
    get => GetElement(ref _Color, GetBackstageObject(), typeof(DXD.ColorType));
    set => SetProperty(ref _Color, value);
  }
  private ColorType? _Color;
}
