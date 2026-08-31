namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a 3D pie chart, including color variation, series, labels, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.Pie3DChart))]
[DataContract]
[XmlRoot("Pie3DChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Pie3DChart: ModelElement<DXDC.Pie3DChart>, AbstractChart
{
  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Pie3DChart.VaryColors))]
  public bool? VaryColors
  {
    get => _VaryColors ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.VaryColors);
    set => UpdateField(ref _VaryColors, value, nameof(VaryColors));
  }

  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the 3D pie chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PieChartSeries))]
  public PieChartSeriesList? PieChartSeries
  {
    get => _PieChartSeries ??= GetElement<PieChartSeriesList, DXDC.PieChartSeries>(GetBackstageElement());
    set => UpdateField(ref _PieChartSeries, value, nameof(PieChartSeries));
  }

  private PieChartSeriesList? _PieChartSeries;

  /// <summary>
  ///   Data labels configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataLabels))]
  public DataLabels? DataLabels
  {
    get => _DataLabels ??= GetElement<DataLabels, DXDC.DataLabels>(GetBackstageElement());
    set => UpdateField(ref _DataLabels, value, nameof(DataLabels));
  }

  private DataLabels? _DataLabels;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Pie3DChartExtensionList))]
  public Pie3DChartExtensionList? Pie3DChartExtensionList
  {
    get => _Pie3DChartExtensionList ??=
      GetElement<Pie3DChartExtensionList, DXDC.Pie3DChartExtensionList>(GetBackstageElement());
    set => UpdateField(ref _Pie3DChartExtensionList, value, nameof(Pie3DChartExtensionList));
  }

  private Pie3DChartExtensionList? _Pie3DChartExtensionList;
}