namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Major Gridlines.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.MajorGridlines))]
[DataContract]
[XmlRoot("MajorGridlines", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(CategoryAxis))]
[ChildOf(typeof(DateAxis))]
[ChildOf(typeof(SeriesAxis))]
[ChildOf(typeof(ValueAxis))]
public partial class MajorGridlines: ModelElement<DXDC.MajorGridlines>
{
  /// <summary>
  /// ChartShapeProperties of the major gridlines.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetElement<ChartShapeProperties, DXDC.ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject());
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;
}
