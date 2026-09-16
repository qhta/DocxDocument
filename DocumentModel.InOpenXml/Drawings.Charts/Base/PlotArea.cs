namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the plot area of a chart, including layout, chart collection, axes, data table, shape properties, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.Area3DChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.AreaChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Bar3DChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.BarChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.CategoryAxis</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataTable</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DateAxis</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DoughnutChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Layout</description></item>
/// <item><description>DocumentModel.Drawings.Charts.LineChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.OfPieChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Pie3DChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PieChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.RadarChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ScatterChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SeriesAxis</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.StockChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Surface3DChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SurfaceChart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ValueAxis</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.PlotArea))]
[DataContract]
[XmlRoot("PlotArea", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Chart))]
public partial class PlotArea: ModelElement<DXDC.PlotArea>
{
  /// <summary>
  ///   Layout configuration for the plot area.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Layout))]
  public Layout? Layout
  {
    get => GetElement(ref _Layout, GetBackstageObject(), typeof(DXDC.Layout));
    set => SetProperty(ref _Layout, value);
  }
  private Layout? _Layout;

  /// <summary>
  ///   Collection of charts contained in the plot area.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BarChart))]
  public Charts? Charts
  {
    get => GetElement(ref _Charts, GetBackstageObject(), typeof(DXDC.BarChart));
    set => SetProperty(ref _Charts, value);
  }
  private Charts? _Charts;

  /// <summary>
  ///   List of axes used in the plot area.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DateAxis))]
  public AxisList? Axes
  {
    get => GetElement(ref _Axes, GetBackstageObject(), typeof(DXDC.DateAxis));
    set => SetProperty(ref _Axes, value);
  }
  private AxisList? _Axes;

  /// <summary>
  ///   Data table associated with the plot area.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataTable))]
  public DataTable? DataTable
  {
    get => GetElement(ref _DataTable, GetBackstageObject(), typeof(DXDC.DataTable));
    set => SetProperty(ref _DataTable, value);
  }
  private DataTable? _DataTable;

  /// <summary>
  ///   Shape properties for the plot area.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement(ref _ShapeProperties, GetBackstageObject(), typeof(DXDC.ShapeProperties));
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Extension list for additional plot area properties.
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
