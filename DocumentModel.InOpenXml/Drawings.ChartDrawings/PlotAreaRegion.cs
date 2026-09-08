namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the PlotAreaRegion Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.PlotAreaRegion))]
[DataContract]
[XmlRoot("PlotAreaRegion", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class PlotAreaRegion: ModelElement<DXO16DCD.PlotAreaRegion>
{
  /// <summary>
  /// Specifies the plot surface.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PlotAreaRegion.PlotSurface))]
  public PlotSurface? PlotSurface
  {
    get => GetProperty<PlotSurface>(ref _PlotSurface, GetBackstageElement()?.PlotSurface);
    set => UpdateField(ref _PlotSurface, value);
  }
  private PlotSurface? _PlotSurface;

  /// <summary>
  /// Specifies the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Series))]
  public Series? Series
  {
    get => GetElement<Series?, DXO16DCD.Series>(ref _Series, GetBackstageElement());
    set => UpdateField(ref _Series, value);
  }
  private Series? _Series;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}