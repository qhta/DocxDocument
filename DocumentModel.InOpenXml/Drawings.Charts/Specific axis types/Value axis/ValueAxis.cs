namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a value axis for a chart, including crossing behavior, major and minor units, display units, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DisplayUnits</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MajorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MinorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Scaling</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Title</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ValAxExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ValueAxis))]
[DataContract]
[XmlRoot("ValueAxis", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class ValueAxis : AbstractAxis<DXDC.ValueAxis>
{
  /// <summary>
  ///   Specifies how the axis crosses between categories or data points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.CrossBetween), Order = 16)]
  public CrossBetween? CrossBetween { get => GetProperty(ref _CrossBetween); set => SetProperty(ref _CrossBetween, value); }

  private CrossBetween? _CrossBetween;
  /// <summary>
  ///   Major unit value for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MajorUnit), Order = 17)]
  public Double? MajorUnit { get => GetProperty(ref _MajorUnit); set => SetProperty(ref _MajorUnit, value); }

  private Double? _MajorUnit;
  /// <summary>
  ///   Minor unit value for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MinorUnit), Order = 18)]
  public Double? MinorUnit { get => GetProperty(ref _MinorUnit); set => SetProperty(ref _MinorUnit, value); }

  private Double? _MinorUnit;
  /// <summary>
  ///   Display units configuration for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DisplayUnits), Order = 19)]
  public DisplayUnits? DisplayUnits { get => GetProperty(ref _DisplayUnits); set => SetProperty(ref _DisplayUnits, value); }

  private DisplayUnits? _DisplayUnits;
  /// <summary>
  ///   Extension list for additional value axis properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ValAxExtensionList), Order = 20)]
  public ValAxExtensionList? ValAxExtensionList { get => GetProperty(ref _ValAxExtensionList); set => SetProperty(ref _ValAxExtensionList, value); }

  private ValAxExtensionList? _ValAxExtensionList;
}