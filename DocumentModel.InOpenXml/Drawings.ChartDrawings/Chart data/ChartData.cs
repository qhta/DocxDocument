namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the data source configuration for a chart, specifying whether data is external or embedded.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.Data</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ExternalData</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.ChartData))]
[DataContract]
[XmlRoot("ChartData", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ChartSpace))]
public partial class ChartData: ModelElement<DXO16DCD.ChartData>
{
  /// <summary>
  /// Specifies the external data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartData.ExternalData))]
  public ExternalData? ExternalData
  {
    get => GetProperty<ExternalData>(ref _ExternalData, GetBackstageObject()?.ExternalData);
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
    get => GetElement<Data?, DXO16DCD.Data>(ref _Data, GetBackstageObject());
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
    get => GetElement<ExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
