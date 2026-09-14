namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a pie chart, including color variation, series, labels, first slice angle, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PieChartSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.PieChart))]
[DataContract]
[XmlRoot("PieChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class PieChart: ModelElement<DXDC.PieChart>, AbstractChart
{
  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PieChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty<bool>(ref _VaryColors, GetBackstageObject()?.VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the pie chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PieChartSeries))]
  public PieChartSeriesList? PieChartSeries
  {
    get => GetElement<PieChartSeriesList, DXDC.PieChartSeries>(ref _PieChartSeries, GetBackstageObject());
    set => SetProperty(ref _PieChartSeries, value);
  }
  private PieChartSeriesList? _PieChartSeries;

  /// <summary>
  ///   Data labels configuration for the chart.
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
  ///   Angle of the first slice in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.FirstSliceAngle))]
  public UInt16? FirstSliceAngle
  {
    get => GetElement<UInt16?, DXDC.FirstSliceAngle>(ref _FirstSliceAngle, GetBackstageObject());
    set => SetProperty(ref _FirstSliceAngle, value);
  }
  private UInt16? _FirstSliceAngle;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PieChartExtensionList))]
  public PieChartExtensionList? PieChartExtensionList
  {
    get => GetElement<PieChartExtensionList, DXDC.PieChartExtensionList>(ref _PieChartExtensionList, GetBackstageObject());
    set => SetProperty(ref _PieChartExtensionList, value);
  }
  private PieChartExtensionList? _PieChartExtensionList;
}
