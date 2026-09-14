namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents a complete chart visualization with its associated components.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ChartTitle</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.Legend</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.PlotArea</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Chart))]
[DataContract]
[XmlRoot("Chart", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ChartSpace))]
public partial class Chart: ModelElement<DXO16DCD.Chart>
{
  /// <summary>
  /// Specifies the chart title.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Chart.ChartTitle))]
  public ChartTitle? ChartTitle
  {
    get => GetProperty<ChartTitle>(ref _ChartTitle, GetBackstageObject()?.ChartTitle);
    set => SetProperty(ref _ChartTitle, value);
  }
  private ChartTitle? _ChartTitle;

  /// <summary>
  /// Specifies the plot area.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Chart.PlotArea))]
  public PlotArea? PlotArea
  {
    get => GetProperty<PlotArea>(ref _PlotArea, GetBackstageObject()?.PlotArea);
    set => SetProperty(ref _PlotArea, value);
  }
  private PlotArea? _PlotArea;

  /// <summary>
  /// Specifies the legend.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Chart.Legend))]
  public Legend? Legend
  {
    get => GetProperty<Legend>(ref _Legend, GetBackstageObject()?.Legend);
    set => SetProperty(ref _Legend, value);
  }
  private Legend? _Legend;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Chart.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
