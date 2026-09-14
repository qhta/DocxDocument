namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Down Bars.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DownBars))]
[DataContract]
[XmlRoot("DownBars", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(UpDownBars))]
public partial class DownBars: ModelElement<DXDC.DownBars>
{
  /// <summary>
  /// Chart shape properties for the down bars.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DownBars.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;
}
