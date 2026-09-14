namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a series in an area chart, including values, formatting, and data point configuration.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CategoryAxisData</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataPoint</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ErrorBars</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PictureOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SeriesText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Trendline</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Values</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.AreaChartSeries))]
[DataContract]
[XmlRoot("AreaChartSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Area3DChart))]
[ChildOf(typeof(AreaChart))]
public partial class AreaChartSeries: ModelElement<DXDC.AreaChartSeries>
{
  /// <summary>
  ///   Index of the series within the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.AreaChartSeries.Index))]
  public uint? Index
  {
    get => GetProperty<uint>(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private uint? _Index;

  /// <summary>
  ///   Order of the series in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.AreaChartSeries.Order))]
  public uint? Order
  {
    get => GetProperty<uint>(ref _Order, GetBackstageObject()?.Order);
    set => SetProperty(ref _Order, value);
  }
  private uint? _Order;

  /// <summary>
  ///   Series text or name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.AreaChartSeries.SeriesText))]
  public SeriesText? SeriesText
  {
    get => GetProperty<SeriesText>(ref _SeriesText, GetBackstageObject()?.SeriesText);
    set => SetProperty(ref _SeriesText, value);
  }
  private SeriesText? _SeriesText;

  /// <summary>
  ///   Data points for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataPoint))]
  public Collection<DataPoint>? DataPoints
  {
    get => GetElement<Collection<DataPoint>?, DXDC.DataPoint>(ref _DataPoints, GetBackstageObject());
    set => SetProperty(ref _DataPoints, value);
  }
  private Collection<DataPoint>? _DataPoints;

  /// <summary>
  ///   Data labels for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataLabels))]
  public DataLabels? DataLabels
  {
    get => GetElement<DataLabels, DXDC.DataLabels>(ref _DataLabels, GetBackstageObject());
    set => SetProperty(ref _DataLabels, value);
  }
  private DataLabels? _DataLabels;

  /// <summary>
  ///   Chart shape properties for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties, DXDC.ChartShapeProperties>(ref _ShapeProperties, GetBackstageObject());
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Extension list for additional series properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AreaSerExtensionList))]
  public AreaSerExtensionList? AreaSerExtensionList
  {
    get => GetElement<AreaSerExtensionList, DXDC.AreaSerExtensionList>(ref _AreaSerExtensionList, GetBackstageObject());
    set => SetProperty(ref _AreaSerExtensionList, value);
  }
  private AreaSerExtensionList? _AreaSerExtensionList;
}
