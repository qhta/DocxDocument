namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the HighLowLines Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.HighLowLines))]
[DataContract]
[XmlRoot("HighLowLines", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(LineChart))]
[ChildOf(typeof(StockChart))]
public partial class HighLowLines: ModelElement<DXDC.HighLowLines>
{
  /// <summary>
  /// Chart shape properties for the high low lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HighLowLines.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;
}
