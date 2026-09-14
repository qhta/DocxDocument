namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the values for a chart series.
///   This class defines the data source for the values, which can be either a reference to a range or a set of literal values.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberLiteral</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Values))]
[DataContract]
[XmlRoot("Values", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaChartSeries))]
[ChildOf(typeof(BarChartSeries))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(PieChartSeries))]
[ChildOf(typeof(RadarChartSeries))]
[ChildOf(typeof(SurfaceChartSeries))]
public partial class Values: ModelElement<DXDC.Values>
{
  /// <summary>
  ///   Reference to a numeric data source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Values.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetProperty<NumberReference>(ref _NumberReference, GetBackstageObject()?.NumberReference);
    set => SetProperty(ref _NumberReference, value);
  }
  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values provided directly.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Values.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetProperty<NumberLiteral>(ref _NumberLiteral, GetBackstageObject()?.NumberLiteral);
    set => SetProperty(ref _NumberLiteral, value);
  }
  private NumberLiteral? _NumberLiteral;
}
