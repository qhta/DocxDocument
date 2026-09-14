namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Leader Chars.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.LeaderLines))]
[DataContract]
[XmlRoot("LeaderLines", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DataLabels))]
public partial class LeaderLines: ModelElement<DXDC.LeaderLines>
{
  /// <summary>
  /// Chart shape properties for the leader lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LeaderLines.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;
}
