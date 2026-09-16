namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a doughnut chart, including color variation, series, labels, first slice angle, hole size, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PieChartSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DoughnutChart))]
[DataContract]
[XmlRoot("DoughnutChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class DoughnutChart : ModelElement<DXDC.DoughnutChart>
{
 /// <summary>
 ///   Indicates whether colors should vary between chart series.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXDC.DoughnutChart.VaryColors))]
 public bool? VaryColors
 {
   get => GetProperty(ref _VaryColors, GetBackstageObject()?.VaryColors);
   set => SetProperty(ref _VaryColors, value);
 }
 private bool? _VaryColors;

 /// <summary>
 ///   Series displayed in the doughnut chart.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.PieChartSeries))]
 public PieChartSeriesList? PieChartSeries
 {
   get => GetElement(ref _PieChartSeries, GetBackstageObject(), typeof(DXDC.PieChartSeries));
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
   get => GetElement(ref _DataLabels, GetBackstageObject(), typeof(DXDC.DataLabels));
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
   get => GetElement(ref _FirstSliceAngle, GetBackstageObject(), typeof(DXDC.FirstSliceAngle));
   set => SetProperty(ref _FirstSliceAngle, value);
 }
 private UInt16? _FirstSliceAngle;

 /// <summary>
 ///   Size of the hole in the center of the doughnut chart.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.HoleSize))]
 public Byte? HoleSize
 {
   get => GetElement(ref _HoleSize, GetBackstageObject(), typeof(DXDC.HoleSize));
   set => SetProperty(ref _HoleSize, value);
 }
 private Byte? _HoleSize;

 /// <summary>
 ///   Extension list for additional chart properties.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
 public IExtensionList? ExtensionList
 {
   get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXDC.ExtensionList));
   set => SetProperty(ref _ExtensionList, value);
 }
 private IExtensionList? _ExtensionList;
}

