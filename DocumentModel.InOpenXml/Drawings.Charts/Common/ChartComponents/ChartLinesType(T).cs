namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the ChartLinesType Class.
/// </summary>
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
    get => GetProperty(ref _ChartShapeProperties, GetBackstageElement()?.ChartShapeProperties);
    set => UpdateField(ref _ChartShapeProperties, value);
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