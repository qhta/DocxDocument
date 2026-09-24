namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a marker in a chart, typically for line or scatter charts.
///   This class defines the visual appearance, size, and shape properties of the marker.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Marker))]
[DataContract]
[XmlRoot("Marker", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DataPoint))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(PivotFormat))]
[ChildOf(typeof(RadarChartSeries))]
[ChildOf(typeof(ScatterChartSeries))]
public partial class Marker : ModelElement<DXDC.Marker>
{
  /// <summary>
  ///   Symbol style of the marker.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Marker.Symbol))]
  public MarkerStyle? Symbol
  {
    get => GetProperty(ref _Symbol);
    set => SetProperty(ref _Symbol, value);
  }
  private MarkerStyle? _Symbol;

  /// <summary>
  ///   Size of the marker.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Marker.Size))]
  public Byte? Size
  {
    get => GetProperty(ref _Size);
    set => SetProperty(ref _Size, value);
  }
  private Byte? _Size;

  /// <summary>
  ///   Visual and shape properties for the marker.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Marker.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty(ref _ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Collection of extension elements for additional marker customization.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Marker.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
