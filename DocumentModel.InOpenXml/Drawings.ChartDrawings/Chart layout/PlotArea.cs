namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the PlotArea Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.Axis</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.PlotAreaRegion</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.PlotArea))]
[DataContract]
[XmlRoot("PlotArea", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Chart))]
public partial class PlotArea: ModelElement<DXO16DCD.PlotArea>
{
  /// <summary>
  /// Specifies the plot area region.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PlotArea.PlotAreaRegion))]
  public PlotAreaRegion? PlotAreaRegion
  {
    get => GetProperty<PlotAreaRegion>(ref _PlotAreaRegion, GetBackstageObject()?.PlotAreaRegion);
    set => SetProperty(ref _PlotAreaRegion, value);
  }
  private PlotAreaRegion? _PlotAreaRegion;

  /// <summary>
  /// Specifies the axes.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXO16DCD.Axis))]
  public AxisList? Axes
  {
    get => _axes;
    set => SetProperty(ref _axes, value);
  }
  private AxisList? _axes;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties?, DXO16DCD.ShapeProperties>(ref _ShapeProperties, GetBackstageObject());
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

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
