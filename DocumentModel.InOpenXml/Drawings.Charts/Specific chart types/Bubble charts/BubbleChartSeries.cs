namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the BubbleChartSeries Class.
/// </summary>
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
    get => _Index ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value, nameof(Index));
  }

  private UInt32? _Index;

  /// <summary>
  ///   Order.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.Order))]
  public UInt32? Order
  {
    get => _Order ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Order);
    set => UpdateField(ref _Order, value, nameof(Order));
  }

  private UInt32? _Order;

  /// <summary>
  ///   Series Text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.SeriesText))]
  public SeriesText? SeriesText
  {
    get => _SeriesText ??= (SeriesText?)GetProperty<SeriesText?>(GetBackstageElement()?.SeriesText);
    set => UpdateField(ref _SeriesText, value, nameof(SeriesText));
  }

  private SeriesText? _SeriesText;

  /// <summary>
  ///   ChartShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => _ChartShapeProperties ??= (ChartShapeProperties?)GetProperty<ChartShapeProperties?>(GetBackstageElement()?.ChartShapeProperties);
    set => UpdateField(ref _ChartShapeProperties, value, nameof(ChartShapeProperties));
  }

  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   PictureOptions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => _PictureOptions ??= (PictureOptions?)GetProperty<PictureOptions?>(GetBackstageElement()?.PictureOptions);
    set => UpdateField(ref _PictureOptions, value, nameof(PictureOptions));
  }

  private PictureOptions? _PictureOptions;

  /// <summary>
  ///   InvertIfNegative.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleChartSeries.InvertIfNegative))]
  public bool? InvertIfNegative
  {
    get => _InvertIfNegative ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.InvertIfNegative);
    set => UpdateField(ref _InvertIfNegative, value, nameof(InvertIfNegative));
  }

  private bool? _InvertIfNegative;

  /// <summary>
  /// DataPoints.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataPoint))]
  public DataPoints? DataPoints
  {
    get => _DataPoints ??= GetElement<DataPoints, DXDC.DataPoint>(GetBackstageElement());
    set => UpdateField(ref _DataPoints, value, nameof(DataPoints));
  }

  private DataPoints? _DataPoints;

  /// <summary>
  /// DataLabels.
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
  /// Trendline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Trendline))]
  public Trendline? Trendline
  {
    get => _Trendline ??= GetElement<Trendline, DXDC.Trendline>(GetBackstageElement());
    set => UpdateField(ref _Trendline, value, nameof(Trendline));
  }

  private Trendline? _Trendline;

  /// <summary>
  /// ErrorBars.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorBars))]
  public ErrorBars? ErrorBars
  {
    get => _ErrorBars ??= GetElement<ErrorBars, DXDC.ErrorBars>(GetBackstageElement());
    set => UpdateField(ref _ErrorBars, value, nameof(ErrorBars));
  }

  private ErrorBars? _ErrorBars;

  /// <summary>
  /// XValues.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.XValues))]
  public XValues? XValues
  {
    get => _XValues ??= GetElement<XValues, DXDC.XValues>(GetBackstageElement());
    set => UpdateField(ref _XValues, value, nameof(XValues));
  }

  private XValues? _XValues;

  /// <summary>
  /// YValues.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.YValues))]
  public YValues? YValues
  {
    get => _YValues ??= GetElement<YValues, DXDC.YValues>(GetBackstageElement());
    set => UpdateField(ref _YValues, value, nameof(YValues));
  }

  private YValues? _YValues;

  /// <summary>
  /// BubbleSize.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BubbleSize))]
  public BubbleSize? BubbleSize
  {
    get => _BubbleSize ??= GetElement<BubbleSize, DXDC.BubbleSize>(GetBackstageElement());
    set => UpdateField(ref _BubbleSize, value, nameof(BubbleSize));
  }

  private BubbleSize? _BubbleSize;

  /// <summary>
  /// Bubble3D.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Bubble3D))]
  public bool? Bubble3D
  {
    get => _Bubble3D ??= GetElement<bool, DXDC.Bubble3D>(GetBackstageElement());
    set => UpdateField(ref _Bubble3D, value, nameof(Bubble3D));
  }

  private bool? _Bubble3D;

  /// <summary>
  /// Bubble Series Extension List.
  /// </summary> 
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BubbleSerExtensionList))]
  public BubbleSerExtensionList? BubbleSerExtensionList
  {
    get => _BubbleSerExtensionList ??=
      GetElement<BubbleSerExtensionList, DXDC.BubbleSerExtensionList>(GetBackstageElement());
    set => UpdateField(ref _BubbleSerExtensionList, value, nameof(BubbleSerExtensionList));
  }

  private BubbleSerExtensionList? _BubbleSerExtensionList;
}