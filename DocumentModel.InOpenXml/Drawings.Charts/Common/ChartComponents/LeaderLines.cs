namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Leader Chars.
/// </summary>
[OpenXmlType(typeof(DXDC.LeaderLines))]
[DataContract]
[XmlRoot("LeaderLines", Namespace = "DocumentModel.Drawings.Charts")]
public partial class LeaderLines: ModelElement<DXDC.LeaderLines>
{
  /// <summary>
  /// Chart shape properties for the leader lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LeaderLines.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => _ChartShapeProperties ??= (ChartShapeProperties?)GetProperty<ChartShapeProperties?>(GetBackstageElement()?.ChartShapeProperties);
    set => UpdateField(ref _ChartShapeProperties, value, nameof(ChartShapeProperties));
  }

  private ChartShapeProperties? _ChartShapeProperties;
}