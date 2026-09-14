namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the Y values for a chart series, including references and literals.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberLiteral</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.YValues))]
[DataContract]
[XmlRoot("YValues", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(BubbleChartSeries))]
[ChildOf(typeof(ScatterChartSeries))]
public partial class YValues : ModelElement<DXDC.YValues>
{
  /// <summary>
  ///   Reference to the numeric values used for Y values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.YValues.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetProperty<NumberReference>(ref _NumberReference, GetBackstageObject()?.NumberReference);
    set => SetProperty(ref _NumberReference, value);
  }
  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values for Y values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.YValues.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetProperty<NumberLiteral>(ref _NumberLiteral, GetBackstageObject()?.NumberLiteral);
    set => SetProperty(ref _NumberLiteral, value);
  }
  private NumberLiteral? _NumberLiteral;
}
