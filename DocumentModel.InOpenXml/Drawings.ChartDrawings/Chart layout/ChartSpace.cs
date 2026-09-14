namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the complete chart space container that encapsulates all chart elements and their configurations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.Chart</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ChartData</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ColorMappingType</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.FormatOverrides</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.PrintSettings</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TxPrTextBody</description></item>
/// </list>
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
    get => GetProperty<ChartData>(ref _ChartData, GetBackstageObject()?.ChartData);
    set => SetProperty(ref _ChartData, value);
  }
  private ChartData? _ChartData;

  /// <summary>
  /// Specifies the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.Chart))]
  public Chart? Chart
  {
    get => GetProperty<Chart>(ref _Chart, GetBackstageObject()?.Chart);
    set => SetProperty(ref _Chart, value);
  }
  private Chart? _Chart;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the tx pr text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => GetProperty<TxPrTextBody>(ref _TxPrTextBody, GetBackstageObject()?.TxPrTextBody);
    set => SetProperty(ref _TxPrTextBody, value);
  }
  private TxPrTextBody? _TxPrTextBody;

  /// <summary>
  /// Specifies the color mapping type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.ColorMappingType))]
  public ColorMappingType? ColorMappingType
  {
    get => GetProperty<ColorMappingType>(ref _ColorMappingType, GetBackstageObject()?.ColorMappingType);
    set => SetProperty(ref _ColorMappingType, value);
  }
  private ColorMappingType? _ColorMappingType;

  /// <summary>
  /// Specifies the format overrides.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.FormatOverrides))]
  public FormatOverrides? FormatOverrides
  {
    get => GetProperty<FormatOverrides>(ref _FormatOverrides, GetBackstageObject()?.FormatOverrides);
    set => SetProperty(ref _FormatOverrides, value);
  }
  private FormatOverrides? _FormatOverrides;

  /// <summary>
  /// Specifies the print settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.PrintSettings))]
  public PrintSettings? PrintSettings
  {
    get => GetProperty<PrintSettings>(ref _PrintSettings, GetBackstageObject()?.PrintSettings);
    set => SetProperty(ref _PrintSettings, value);
  }
  private PrintSettings? _PrintSettings;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartSpace.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
