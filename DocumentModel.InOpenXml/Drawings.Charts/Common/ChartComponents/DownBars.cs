namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Down Bars.
/// </summary>
[OpenXmlType(typeof(DXDC.DownBars))]
[DataContract]
[XmlRoot("DownBars", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DownBars: ModelElement<DXDC.DownBars>
{
  /// <summary>
  /// Chart shape properties for the down bars.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DownBars.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => _ChartShapeProperties ??= (ChartShapeProperties?)GetProperty<ChartShapeProperties?>(GetBackstageElement()?.ChartShapeProperties);
    set => UpdateField(ref _ChartShapeProperties, value, nameof(ChartShapeProperties));
  }

  private ChartShapeProperties? _ChartShapeProperties;
}