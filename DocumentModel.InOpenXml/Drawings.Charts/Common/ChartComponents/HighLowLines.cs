namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the HighLowLines Class.
/// </summary>
[OpenXmlType(typeof(DXDC.HighLowLines))]
[DataContract]
[XmlRoot("HighLowLines", Namespace = "DocumentModel.Drawings.Charts")]
public partial class HighLowLines: ModelElement<DXDC.HighLowLines>
{
  /// <summary>
  /// Chart shape properties for the high low lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HighLowLines.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => _ChartShapeProperties ??= (ChartShapeProperties?)GetProperty<ChartShapeProperties?>(GetBackstageElement()?.ChartShapeProperties);
    set => UpdateField(ref _ChartShapeProperties, value, nameof(ChartShapeProperties));
  }

  private ChartShapeProperties? _ChartShapeProperties;
}