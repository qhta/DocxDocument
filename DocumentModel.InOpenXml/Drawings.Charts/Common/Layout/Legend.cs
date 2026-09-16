namespace DocumentModel.Drawings.Charts;

/// <summary>
/// Describes legend data and formatting for a chart, including position, entries, layout, overlay, shape formatting, text formatting, and extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Layout</description></item>
/// <item><description>DocumentModel.Drawings.Charts.LegendEntry</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Legend))]
[DataContract]
[XmlRoot("Legend", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Chart))]
public partial class Legend: ModelElement<DXDC.Legend> //: ExtendableElement
{
  /// <summary>
  /// Specifies the position of the legend within the chart area.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Legend.LegendPosition))]
  public LegendPosition? LegendPosition
  {
    get => GetProperty(ref _LegendPosition, GetBackstageObject()?.LegendPosition);
    set => SetProperty(ref _LegendPosition, value);
  }
  private LegendPosition? _LegendPosition;

  /// <summary>
  /// Collection of legend entries representing individual series or data points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LegendEntry))]
  public LegendEntries? LegendEntries
  {
    get => GetElement(ref _LegendEntries, GetBackstageObject(), typeof(DXDC.LegendEntry));
    set => SetProperty(ref _LegendEntries, value);
  }
  private LegendEntries? _LegendEntries;

  /// <summary>
  /// Layout information for the legend, such as size and alignment.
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
  /// Indicates whether the legend overlays the chart area.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Overlay))]
  public bool? Overlay
  {
    get => GetElement(ref _Overlay, GetBackstageObject(), typeof(DXDC.Overlay));
    set => SetProperty(ref _Overlay, value);
  }
  private bool? _Overlay;

  /// <summary>
  /// Shape formatting and visual properties for the legend background and border.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetElement(ref _ChartShapeProperties, GetBackstageObject(), typeof(DXDC.ChartShapeProperties));
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  /// Text formatting and properties for legend labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetElement(ref _TextProperties, GetBackstageObject(), typeof(DXDC.TextProperties));
    set => SetProperty(ref _TextProperties, value);
  }
  private TextProperties? _TextProperties;
}

