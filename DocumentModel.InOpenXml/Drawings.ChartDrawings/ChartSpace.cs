namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the complete chart space container that encapsulates all chart elements and their configurations.
/// </summary>
/// <remarks>
///   This class defines the root container for a chart drawing
///   that encompasses the entire chart structure including data sources, visual representation, styling, and
///   output settings. The chart space serves as the top-level wrapper that combines the chart data configuration,
///   the chart visualization itself, global styling properties, text formatting, color mappings, format overrides,
///   print settings, and extensibility support. This provides a complete and self-contained chart package that
///   can be embedded in Office documents, presentations, and spreadsheets. The chart space coordinates all aspects
///   of chart creation, rendering, and output, ensuring consistent behavior across different contexts and output
///   formats. It represents the entire chart object as stored in Office documents, maintaining all information
///   needed to render, edit, and reproduce the chart accurately.
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.ChartSpace))]
[DataContract]
[XmlRoot("ChartSpace", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class ChartSpace: ModelElement<DXO16DCD.ChartSpace>
{
  /// <summary>
  /// Specifies the chart data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.ChartData))]
  public ChartData? ChartData
  {
    get => _ChartData ??= (ChartData?)GetProperty<ChartData?>(GetBackstageElement()?.ChartData);
    set => UpdateField(ref _ChartData, value, nameof(ChartData));
  }

  private ChartData? _ChartData;

  /// <summary>
  /// Specifies the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.Chart))]
  public Chart? Chart
  {
    get => _Chart ??= (Chart?)GetProperty<Chart?>(GetBackstageElement()?.Chart);
    set => UpdateField(ref _Chart, value, nameof(Chart));
  }

  private Chart? _Chart;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => _ShapeProperties ??= (ShapeProperties?)GetProperty<ShapeProperties?>(GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the tx pr text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => _TxPrTextBody ??= (TxPrTextBody?)GetProperty<TxPrTextBody?>(GetBackstageElement()?.TxPrTextBody);
    set => UpdateField(ref _TxPrTextBody, value, nameof(TxPrTextBody));
  }

  private TxPrTextBody? _TxPrTextBody;

  /// <summary>
  /// Specifies the color mapping type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.ColorMappingType))]
  public ColorMappingType? ColorMappingType
  {
    get => _ColorMappingType ??= (ColorMappingType?)GetProperty<ColorMappingType?>(GetBackstageElement()?.ColorMappingType);
    set => UpdateField(ref _ColorMappingType, value, nameof(ColorMappingType));
  }

  private ColorMappingType? _ColorMappingType;

  /// <summary>
  /// Specifies the format overrides.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.FormatOverrides))]
  public FormatOverrides? FormatOverrides
  {
    get => _FormatOverrides ??= (FormatOverrides?)GetProperty<FormatOverrides?>(GetBackstageElement()?.FormatOverrides);
    set => UpdateField(ref _FormatOverrides, value, nameof(FormatOverrides));
  }

  private FormatOverrides? _FormatOverrides;

  /// <summary>
  /// Specifies the print settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.PrintSettings))]
  public PrintSettings? PrintSettings
  {
    get => _PrintSettings ??= (PrintSettings?)GetProperty<PrintSettings?>(GetBackstageElement()?.PrintSettings);
    set => UpdateField(ref _PrintSettings, value, nameof(PrintSettings));
  }

  private PrintSettings? _PrintSettings;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}