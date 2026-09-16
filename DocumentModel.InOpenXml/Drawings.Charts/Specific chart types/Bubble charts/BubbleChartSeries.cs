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
    get => GetProperty(ref _Index, GetBackstageObject()?.Index);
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
    get => GetProperty(ref _Order, GetBackstageObject()?.Order);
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
    get => GetProperty(ref _SeriesText, GetBackstageObject()?.SeriesText);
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
    get => GetProperty(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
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
    get => GetProperty(ref _PictureOptions, GetBackstageObject()?.PictureOptions);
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
    get => GetProperty(ref _InvertIfNegative, GetBackstageObject()?.InvertIfNegative);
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
    get => GetElement(ref _DataPoints, GetBackstageObject(), typeof(DXDC.DataPoint));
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
    get => GetElement(ref _DataLabels, GetBackstageObject(), typeof(DXDC.DataLabels));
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
    get => GetElement(ref _Trendline, GetBackstageObject(), typeof(DXDC.Trendline));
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
    get => GetElement(ref _ErrorBars, GetBackstageObject(), typeof(DXDC.ErrorBars));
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
    get => GetElement(ref _XValues, GetBackstageObject(), typeof(DXDC.XValues));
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
    get => GetElement(ref _YValues, GetBackstageObject(), typeof(DXDC.YValues));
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
    get => GetElement(ref _BubbleSize, GetBackstageObject(), typeof(DXDC.BubbleSize));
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
    get => GetElement(ref _Bubble3D, GetBackstageObject(), typeof(DXDC.Bubble3D));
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
    get => GetElement(ref _BubbleSerExtensionList, GetBackstageObject(), typeof(DXDC.BubbleSerExtensionList));
    set => SetProperty(ref _BubbleSerExtensionList, value);
  }
  private BubbleSerExtensionList? _BubbleSerExtensionList;
}

