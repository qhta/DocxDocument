namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the UpDownBarType Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.UpDownBarType))]
[DataContract]
[XmlRoot("UpDownBarType", Namespace = "DocumentModel.Drawings.Charts")]
public partial class UpDownBarType: ModelElement<DXDC.UpDownBarType>
{
  /// <summary>
  ///   ChartShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.UpDownBarType.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;
}
