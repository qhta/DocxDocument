namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a 3D pie chart, including color variation, series, labels, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PieChartSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Pie3DChart))]
[DataContract]
[XmlRoot("Pie3DChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class Pie3DChart: ModelElement<DXDC.Pie3DChart>, AbstractChart
{
  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Pie3DChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty<bool>(ref _VaryColors, GetBackstageObject()?.VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the 3D pie chart.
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
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Pie3DChartExtensionList))]
  public Pie3DChartExtensionList? Pie3DChartExtensionList
  {
    get => GetElement<Pie3DChartExtensionList, DXDC.Pie3DChartExtensionList>(ref _Pie3DChartExtensionList, GetBackstageObject());
    set => SetProperty(ref _Pie3DChartExtensionList, value);
  }
  private Pie3DChartExtensionList? _Pie3DChartExtensionList;
}
