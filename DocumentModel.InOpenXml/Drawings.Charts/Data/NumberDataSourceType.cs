namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the data source for numeric values in a chart.
///   This class allows specifying either a reference to an external data source or literal values provided directly.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberLiteral</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.NumberDataSourceType))]
[DataContract]
[XmlRoot("NumberDataSourceType", Namespace = "DocumentModel.Drawings.Charts")]
public partial class NumberDataSourceType: ModelElement<DXDC.NumberDataSourceType>
{
  /// <summary>
  ///   Reference to a numeric data source, typically used for formula-based values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberDataSourceType.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetProperty<NumberReference>(ref _NumberReference, GetBackstageObject()?.NumberReference);
    set => SetProperty(ref _NumberReference, value);
  }
  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values provided directly for the data source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberDataSourceType.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetProperty<NumberLiteral>(ref _NumberLiteral, GetBackstageObject()?.NumberLiteral);
    set => SetProperty(ref _NumberLiteral, value);
  }
  private NumberLiteral? _NumberLiteral;
}
