namespace DocumentModel.Drawings.Charts;

/// <summary>
/// Describes legend data and formatting for a chart, including position, entries, layout, overlay, shape formatting, text formatting, and extensions.
/// </summary>
[OpenXmlType(typeof(DXDC.Legend))]
[DataContract]
[XmlRoot("Legend", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Legend: ModelElement<DXDC.Legend> //: ExtendableElement
{
  /// <summary>
  /// Specifies the position of the legend within the chart area.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Legend.LegendPosition))]
  public LegendPosition? LegendPosition
  {
    get => _LegendPosition ??= (LegendPosition?)GetProperty<LegendPosition?>(GetBackstageElement()?.LegendPosition);
    set => UpdateField(ref _LegendPosition, value, nameof(LegendPosition));
  }

  private LegendPosition? _LegendPosition;

  /// <summary>
  /// Collection of legend entries representing individual series or data points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LegendEntry))]
  public LegendEntries? LegendEntries
  {
    get => _LegendEntries ??= GetElement<LegendEntries, DXDC.LegendEntry>(GetBackstageElement());
    set => UpdateField(ref _LegendEntries, value, nameof(LegendEntries));
  }

  private LegendEntries? _LegendEntries;

  /// <summary>
  /// Layout information for the legend, such as size and alignment.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Layout))]
  public Layout? Layout
  {
    get => _Layout ??= GetElement<Layout, DXDC.Layout>(GetBackstageElement());
    set => UpdateField(ref _Layout, value, nameof(Layout));
  }

  private Layout? _Layout;

  /// <summary>
  /// Indicates whether the legend overlays the chart area.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Overlay))]
  public bool? Overlay
  {
    get => _Overlay ??= GetElement<bool, DXDC.Overlay>(GetBackstageElement());
    set => UpdateField(ref _Overlay, value, nameof(Overlay));
  }

  private bool? _Overlay;

  /// <summary>
  /// Shape formatting and visual properties for the legend background and border.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => _ChartShapeProperties ??= GetElement<ChartShapeProperties, DXDC.ChartShapeProperties>(GetBackstageElement());
    set => UpdateField(ref _ChartShapeProperties, value, nameof(ChartShapeProperties));
  }

  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  /// Text formatting and properties for legend labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TextProperties))]
  public TextProperties? TextProperties
  {
    get => _TextProperties ??= GetElement<TextProperties, DXDC.TextProperties>(GetBackstageElement());
    set => UpdateField(ref _TextProperties, value, nameof(TextProperties));
  }

  private TextProperties? _TextProperties;
}