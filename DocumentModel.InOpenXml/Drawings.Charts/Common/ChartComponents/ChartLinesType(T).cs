namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the ChartLinesType Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ChartLinesType))]
public partial class ChartLinesType<T> : ModelElement<T> where T : DXDC.ChartLinesType
{
  /// <summary>
  ///   Chart shape properties of the chart lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartLinesType.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;
}

/// <summary>
///  Concrete implementation of ChartLinesType for the DXDC.ChartLinesType.
/// </summary>
[OpenXmlType(typeof(DXDC.ChartLinesType))]
[DataContract]
[XmlRoot("ChartLinesType", Namespace = "DocumentModel.Drawings.Charts")]
public class ChartLinesType : ModelElement<DXDC.ChartLinesType>
{
}
