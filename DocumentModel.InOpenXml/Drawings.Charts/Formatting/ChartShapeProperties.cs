namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the visual and shape properties for a chart element.
///   This class allows configuration of fill, outline, effects, geometry, and 3D settings to control the appearance of chart components such as data points, labels, or the chart area.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.CustomGeometry</description></item>
/// <item><description>DocumentModel.Drawings.EffectDag</description></item>
/// <item><description>DocumentModel.Drawings.EffectList</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.PresetGeometry</description></item>
/// <item><description>DocumentModel.Drawings.Scene3DType</description></item>
/// <item><description>DocumentModel.Drawings.Shape3DType</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// <item><description>DocumentModel.Drawings.Transform2D</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ChartShapeProperties))]
[DataContract]
[XmlRoot("ChartShapeProperties", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaChartSeries))]
[ChildOf(typeof(BandFormat))]
[ChildOf(typeof(BarChartSeries))]
[ChildOf(typeof(BubbleChartSeries))]
[ChildOf(typeof(CategoryAxis))]
[ChildOf(typeof(ChartLinesType))]
[ChildOf(typeof(ChartLinesType<>))]
[ChildOf(typeof(DataLabel))]
[ChildOf(typeof(DataLabels))]
[ChildOf(typeof(DataPoint))]
[ChildOf(typeof(DataTable))]
[ChildOf(typeof(DateAxis))]
[ChildOf(typeof(DisplayUnitsLabel))]
[ChildOf(typeof(DownBars))]
[ChildOf(typeof(DropLines))]
[ChildOf(typeof(ErrorBars))]
[ChildOf(typeof(HighLowLines))]
[ChildOf(typeof(LeaderLines))]
[ChildOf(typeof(Legend))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(MajorGridlines))]
[ChildOf(typeof(Marker))]
[ChildOf(typeof(MinorGridlines))]
[ChildOf(typeof(PieChartSeries))]
[ChildOf(typeof(RadarChartSeries))]
[ChildOf(typeof(ScatterChartSeries))]
[ChildOf(typeof(SeriesAxis))]
[ChildOf(typeof(SeriesLines))]
[ChildOf(typeof(SurfaceChartSeries))]
[ChildOf(typeof(Title))]
[ChildOf(typeof(Trendline))]
[ChildOf(typeof(TrendlineLabel))]
[ChildOf(typeof(UpBars))]
[ChildOf(typeof(UpDownBarType))]
[ChildOf(typeof(ValueAxis))]
public partial class ChartShapeProperties: ModelElement<DXDC.ChartShapeProperties>
{
  /// <summary>
  ///   Black and white rendering mode for the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartShapeProperties.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => GetProperty(ref _BlackWhiteMode, GetBackstageObject()?.BlackWhiteMode);
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   2D transformation settings for positioning, scaling, and rotating the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartShapeProperties.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetProperty(ref _Transform2D, GetBackstageObject()?.Transform2D);
    set => SetProperty(ref _Transform2D, value);
  }
  private Transform2D? _Transform2D;

  /// <summary>
  ///   Custom geometry definition for the chart element's shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomGeometry))]
  public CustomGeometry? CustomGeometry
  {
    get => GetElement(ref _CustomGeometry, GetBackstageObject(), typeof(DXD.CustomGeometry));
    set => SetProperty(ref _CustomGeometry, value);
  }
  private CustomGeometry? _CustomGeometry;

  /// <summary>
  ///   Preset geometry type for the chart element's shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetGeometry))]
  public PresetGeometry? PresetGeometry
  {
    get => GetElement(ref _PresetGeometry, GetBackstageObject(), typeof(DXD.PresetGeometry));
    set => SetProperty(ref _PresetGeometry, value);
  }
  private PresetGeometry? _PresetGeometry;

  /// <summary>
  ///   Fill formatting for the chart element, such as solid, gradient, or pattern fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipFill))]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.GroupFill))]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public Fill? Fill
  {
    get => GetElement(ref _Fill, GetBackstageObject(), 
      typeof(DXD.BlipFill),
      typeof(DXD.GradientFill),
      typeof(DXD.GroupFill),
      typeof(DXD.NoFill),
      typeof(DXD.PatternFill),
      typeof(DXD.SolidFill));
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   Outline or border formatting for the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Outline))]
  public Outline? Outline
  {
    get => GetElement(ref _Outline, GetBackstageObject(), typeof(DXD.Outline));
    set => SetProperty(ref _Outline, value);
  }
  private Outline? _Outline;

  /// <summary>
  ///   List of visual effects applied to the chart element, such as shadows or glows.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement(ref _EffectList, GetBackstageObject(), typeof(DXD.EffectList));
    set => SetProperty(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  ///   Complex effect container for advanced visual effects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement(ref _EffectDag, GetBackstageObject(), typeof(DXD.EffectDag));
    set => SetProperty(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;

  /// <summary>
  ///   3D scene settings for the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => GetElement(ref _Scene3DType, GetBackstageObject(), typeof(DXD.Scene3DType));
    set => SetProperty(ref _Scene3DType, value);
  }
  private Scene3DType? _Scene3DType;

  /// <summary>
  ///   3D shape settings for the chart element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => GetElement(ref _Shape3DType, GetBackstageObject(), typeof(DXD.Shape3DType));
    set => SetProperty(ref _Shape3DType, value);
  }
  private Shape3DType? _Shape3DType;

  /// <summary>
  ///   Collection of extension elements for additional shape customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXD.ExtensionList));
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}

