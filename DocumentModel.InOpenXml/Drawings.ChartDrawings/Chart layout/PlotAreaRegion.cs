namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the PlotAreaRegion Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.PlotSurface</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.Series</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.PlotAreaRegion))]
[DataContract]
[XmlRoot("PlotAreaRegion", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(PlotArea))]
public partial class PlotAreaRegion: ModelElement<DXO16DCD.PlotAreaRegion>
{
  /// <summary>
  /// Specifies the plot surface.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PlotAreaRegion.PlotSurface))]
  public PlotSurface? PlotSurface
  {
    get => GetProperty<PlotSurface>(ref _PlotSurface, GetBackstageObject()?.PlotSurface);
    set => SetProperty(ref _PlotSurface, value);
  }
  private PlotSurface? _PlotSurface;

  /// <summary>
  /// Specifies the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Series))]
  public Series? Series
  {
    get => GetElement<Series?, DXO16DCD.Series>(ref _Series, GetBackstageObject());
    set => SetProperty(ref _Series, value);
  }
  private Series? _Series;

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
