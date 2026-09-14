namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the BubbleChartSeries Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.BubbleSize</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataPoint</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ErrorBars</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PictureOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SeriesText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Trendline</description></item>
/// <item><description>DocumentModel.Drawings.Charts.XValues</description></item>
/// <item><description>DocumentModel.Drawings.Charts.YValues</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.BubbleChartSeries))]
[DataContract]
[XmlRoot("BubbleChartSeries", Namespace = "DocumentModel.Drawings.Charts")]
public partial class BubbleChartSeries: ModelElement<DXDC.BubbleChartSeries>
{
  /// <summary>
  ///   Index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.Index))]
  public UInt32? Index
  {
    get => GetProperty<uint>(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Order.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.Order))]
  public UInt32? Order
  {
    get => GetProperty<uint>(ref _Order, GetBackstageObject()?.Order);
    set => SetProperty(ref _Order, value);
  }
  private UInt32? _Order;

  /// <summary>
  ///   Series Text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.SeriesText))]
  public SeriesText? SeriesText
  {
    get => GetProperty<SeriesText>(ref _SeriesText, GetBackstageObject()?.SeriesText);
    set => SetProperty(ref _SeriesText, value);
  }
  private SeriesText? _SeriesText;

  /// <summary>
  ///   ChartShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   PictureOptions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => GetProperty<PictureOptions>(ref _PictureOptions, GetBackstageObject()?.PictureOptions);
    set => SetProperty(ref _PictureOptions, value);
  }
  private PictureOptions? _PictureOptions;

  /// <summary>
  ///   InvertIfNegative.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.InvertIfNegative))]
  public bool? InvertIfNegative
  {
    get => GetProperty<bool>(ref _InvertIfNegative, GetBackstageObject()?.InvertIfNegative);
    set => SetProperty(ref _InvertIfNegative, value);
  }
  private bool? _InvertIfNegative;

  /// <summary>
  /// DataPoints.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataPoint))]
  public DataPoints? DataPoints
  {
    get => GetElement<DataPoints, DXDC.DataPoint>(ref _DataPoints, GetBackstageObject());
    set => SetProperty(ref _DataPoints, value);
  }
  private DataPoints? _DataPoints;

  /// <summary>
  /// DataLabels.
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
  /// Trendline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Trendline))]
  public Trendline? Trendline
  {
    get => GetElement<Trendline, DXDC.Trendline>(ref _Trendline, GetBackstageObject());
    set => SetProperty(ref _Trendline, value);
  }
  private Trendline? _Trendline;

  /// <summary>
  /// ErrorBars.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorBars))]
  public ErrorBars? ErrorBars
  {
    get => GetElement<ErrorBars, DXDC.ErrorBars>(ref _ErrorBars, GetBackstageObject());
    set => SetProperty(ref _ErrorBars, value);
  }
  private ErrorBars? _ErrorBars;

  /// <summary>
  /// XValues.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.XValues))]
  public XValues? XValues
  {
    get => GetElement<XValues, DXDC.XValues>(ref _XValues, GetBackstageObject());
    set => SetProperty(ref _XValues, value);
  }
  private XValues? _XValues;

  /// <summary>
  /// YValues.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.YValues))]
  public YValues? YValues
  {
    get => GetElement<YValues, DXDC.YValues>(ref _YValues, GetBackstageObject());
    set => SetProperty(ref _YValues, value);
  }
  private YValues? _YValues;

  /// <summary>
  /// BubbleSize.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BubbleSize))]
  public BubbleSize? BubbleSize
  {
    get => GetElement<BubbleSize, DXDC.BubbleSize>(ref _BubbleSize, GetBackstageObject());
    set => SetProperty(ref _BubbleSize, value);
  }
  private BubbleSize? _BubbleSize;

  /// <summary>
  /// Bubble3D.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Bubble3D))]
  public bool? Bubble3D
  {
    get => GetElement<bool?, DXDC.Bubble3D>(ref _Bubble3D, GetBackstageObject());
    set => SetProperty(ref _Bubble3D, value);
  }
  private bool? _Bubble3D;

  /// <summary>
  /// Bubble Series Extension List.
  /// </summary> 
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BubbleSerExtensionList))]
  public BubbleSerExtensionList? BubbleSerExtensionList
  {
    get => GetElement<BubbleSerExtensionList, DXDC.BubbleSerExtensionList>(ref _BubbleSerExtensionList, GetBackstageObject());
    set => SetProperty(ref _BubbleSerExtensionList, value);
  }
  private BubbleSerExtensionList? _BubbleSerExtensionList;
}
