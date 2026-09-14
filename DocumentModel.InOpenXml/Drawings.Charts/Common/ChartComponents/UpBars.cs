namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Up Bars.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.UpBars))]
[DataContract]
[XmlRoot("UpBars", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(UpDownBars))]
public partial class UpBars: ModelElement<DXDC.UpBars>
{
  /// <summary>
  /// Chart shape properties for the up bars.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpBars.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;
}
