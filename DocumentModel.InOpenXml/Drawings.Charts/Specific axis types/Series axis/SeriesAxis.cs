namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a series axis for a chart, including tick label and mark skipping, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MajorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MinorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Scaling</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Title</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.SeriesAxis))]
[DataContract]
[XmlRoot("SeriesAxis", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class SeriesAxis: ModelElement<DXDC.SeriesAxis>
{
  /// <summary>
  ///   Number of tick labels to skip on the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TickLabelSkip))]
  public Int32? TickLabelSkip
  {
    get => GetElement<Int32?, DXDC.TickLabelSkip>(ref _TickLabelSkip, GetBackstageObject());
    set => SetProperty(ref _TickLabelSkip, value);
  }
  private Int32? _TickLabelSkip;

  /// <summary>
  ///   Number of tick marks to skip on the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TickMarkSkip))]
  public Int32? TickMarkSkip
  {
    get => GetElement<Int32?, DXDC.TickMarkSkip>(ref _TickMarkSkip, GetBackstageObject());
    set => SetProperty(ref _TickMarkSkip, value);
  }
  private Int32? _TickMarkSkip;

  /// <summary>
  ///   Extension list for additional series axis properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SerAxExtensionList))]
  public SerAxExtensionList? SerAxExtensionList
  {
    get => GetElement<SerAxExtensionList, DXDC.SerAxExtensionList>(ref _SerAxExtensionList, GetBackstageObject());
    set => SetProperty(ref _SerAxExtensionList, value);
  }
  private SerAxExtensionList? _SerAxExtensionList;
}
