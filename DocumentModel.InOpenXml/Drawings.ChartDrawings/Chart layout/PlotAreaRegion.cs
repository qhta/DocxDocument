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
    get => GetProperty(ref _PlotSurface);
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
    get => GetProperty(ref _Series);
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
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}

