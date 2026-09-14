namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the X values for a chart series, including multi-level string references, number references, literals, and string references.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.MultiLevelStringReference</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberLiteral</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberReference</description></item>
/// <item><description>DocumentModel.Drawings.Charts.StringLiteral</description></item>
/// <item><description>DocumentModel.Drawings.Charts.StringReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.XValues))]
[DataContract]
[XmlRoot("XValues", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(BubbleChartSeries))]
[ChildOf(typeof(ScatterChartSeries))]
public partial class XValues: ModelElement<DXDC.XValues>
{
  /// <summary>
  ///   Multi-level string reference for X values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.XValues.MultiLevelStringReference))]
  public MultiLevelStringReference? MultiLevelStringReference
  {
    get => GetProperty<MultiLevelStringReference>(ref _MultiLevelStringReference, GetBackstageObject()?.MultiLevelStringReference);
    set => SetProperty(ref _MultiLevelStringReference, value);
  }
  private MultiLevelStringReference? _MultiLevelStringReference;

  /// <summary>
  ///   Reference to the numeric values used for X values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.XValues.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetProperty<NumberReference>(ref _NumberReference, GetBackstageObject()?.NumberReference);
    set => SetProperty(ref _NumberReference, value);
  }
  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values for X values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.XValues.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetProperty<NumberLiteral>(ref _NumberLiteral, GetBackstageObject()?.NumberLiteral);
    set => SetProperty(ref _NumberLiteral, value);
  }
  private NumberLiteral? _NumberLiteral;

  /// <summary>
  ///   Reference to the string values used for X values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.XValues.StringReference))]
  public StringReference? StringReference
  {
    get => GetProperty<StringReference>(ref _StringReference, GetBackstageObject()?.StringReference);
    set => SetProperty(ref _StringReference, value);
  }
  private StringReference? _StringReference;

  /// <summary>
  ///   Literal string values for X values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.XValues.StringLiteral))]
  public StringLiteral? StringLiteral
  {
    get => GetProperty<StringLiteral>(ref _StringLiteral, GetBackstageObject()?.StringLiteral);
    set => SetProperty(ref _StringLiteral, value);
  }
  private StringLiteral? _StringLiteral;
}
