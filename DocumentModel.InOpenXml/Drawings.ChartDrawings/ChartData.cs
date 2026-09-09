namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the data source configuration for a chart, specifying whether data is external or embedded.
/// </summary>
/// <remarks>
///   This class defines the data source structure for a chart,
///   which can either reference external data sources or contain embedded data directly within the chart definition.
///   The chart data configuration determines where the chart retrieves its values, categories, and series information.
///   External data typically links to spreadsheet ranges, database connections, or other data sources outside the
///   chart definition, enabling dynamic updates when the source data changes. Embedded data stores the actual data
///   values within the chart structure itself, making the chart self-contained but static. The class also supports
///   custom extensions for additional data source types or configurations. Only one data source type (external or
///   embedded) should typically be specified for a given chart, though the structure allows for flexibility in
///   data source management and future extensibility.
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.ChartData))]
[DataContract]
[XmlRoot("ChartData", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class ChartData: ModelElement<DXO16DCD.ChartData>
{
  /// <summary>
  /// Specifies the external data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartData.ExternalData))]
  public ExternalData? ExternalData
  {
    get => GetProperty<ExternalData>(ref _ExternalData, GetBackstageElement()?.ExternalData);
    set => SetProperty(ref _ExternalData, value);
  }
  private ExternalData? _ExternalData;

  /// <summary>
  /// Specifies the data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Data))]
  public Data? Data
  {
    get => GetElement<Data?, DXO16DCD.Data>(ref _Data, GetBackstageElement());
    set => SetProperty(ref _Data, value);
  }
  private Data? _Data;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}