namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Drop Chars.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DropLines))]
[DataContract]
[XmlRoot("DropLines", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Area3DChart))]
[ChildOf(typeof(AreaChart))]
[ChildOf(typeof(LineChart))]
[ChildOf(typeof(StockChart))]
public partial class DropLines: ModelElement<DXDC.DropLines>
{
  /// <summary>
  /// Chart shape properties for the drop lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DropLines.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;
}
