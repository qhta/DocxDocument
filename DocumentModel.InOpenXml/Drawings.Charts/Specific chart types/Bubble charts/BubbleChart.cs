namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a bubble chart, including color variation, series, labels, 3D bubbles, scale, negative bubble display, size representation, axis identifiers, and extension list.
/// </summary>
[DataContract]
[XmlRoot("BubbleChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class BubbleChart : ModelElement<DXDC.BubbleChart>
{
  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  public bool? VaryColors
  {
    get => GetProperty(ref _VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;
  /// <summary>
  ///   Series displayed in the bubble chart.
  /// </summary>
  public BubbleChartSeries? BubbleChartSeries
  {
    get => GetProperty(ref _BubbleChartSeries);
    set => SetProperty(ref _BubbleChartSeries, value);
  }
  private BubbleChartSeries? _BubbleChartSeries;
  /// <summary>
  ///   Data labels configuration for the chart.
  /// </summary>
  public DataLabels? DataLabels
  {
    get => GetProperty(ref _DataLabels);
    set => SetProperty(ref _DataLabels, value);
  }
  private DataLabels? _DataLabels;
  /// <summary>
  ///   Indicates whether bubbles are rendered in 3D.
  /// </summary>
  public bool? Bubble3D
  {
    get => GetProperty(ref _Bubble3D);
    set => SetProperty(ref _Bubble3D, value);
  }
  private bool? _Bubble3D;
  /// <summary>
  ///   Scale factor for the size of the bubbles.
  /// </summary>
  public UInt32? BubbleScale
  {
    get => GetProperty(ref _BubbleScale);
    set => SetProperty(ref _BubbleScale, value);
  }
  private UInt32? _BubbleScale;
  /// <summary>
  ///   Indicates whether negative bubbles are shown.
  /// </summary>
  public bool? ShowNegativeBubbles
  {
    get => GetProperty(ref _ShowNegativeBubbles);
    set => SetProperty(ref _ShowNegativeBubbles, value);
  }
  private bool? _ShowNegativeBubbles;
  /// <summary>
  ///   Specifies how bubble size is represented.
  /// </summary>
  public SizeRepresents? SizeRepresents
  {
    get => GetProperty(ref _SizeRepresents);
    set => SetProperty(ref _SizeRepresents, value);
  }
  private SizeRepresents? _SizeRepresents;
  /// <summary>
  ///   Identifiers for the axes used in the chart.
  /// </summary>
  public AxisIds? AxisIds
  {
    get => GetProperty(ref _AxisIds);
    set => SetProperty(ref _AxisIds, value);
  }
  private AxisIds? _AxisIds;
  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  public BubbleChartExtensionList? BubbleChartExtensionList
  {
    get => GetProperty(ref _BubbleChartExtensionList);
    set => SetProperty(ref _BubbleChartExtensionList, value);
  }
  private BubbleChartExtensionList? _BubbleChartExtensionList;
}