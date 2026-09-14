namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the data for a category axis, including multi-level string references, number references, literals, and string references.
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
[OpenXmlType(typeof(DXDC.CategoryAxisData))]
[DataContract]
[XmlRoot("CategoryAxisData", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaChartSeries))]
[ChildOf(typeof(BarChartSeries))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(PieChartSeries))]
[ChildOf(typeof(RadarChartSeries))]
[ChildOf(typeof(SurfaceChartSeries))]
public partial class CategoryAxisData: ModelElement<DXDC.CategoryAxisData>
{
  /// <summary>
  ///   Multi-level string reference for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MultiLevelStringReference))]
  public MultiLevelStringReference? MultiLevelStringReference
  {
    get => GetElement<MultiLevelStringReference, DXDC.MultiLevelStringReference>(ref _MultiLevelStringReference, GetBackstageObject());
    set => SetProperty(ref _MultiLevelStringReference, value);
  }
  private MultiLevelStringReference? _MultiLevelStringReference;

  /// <summary>
  ///   Reference to the numeric values used for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetElement<NumberReference, DXDC.NumberReference>(ref _NumberReference, GetBackstageObject());
    set => SetProperty(ref _NumberReference, value);
  }
  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetElement<NumberLiteral, DXDC.NumberLiteral>(ref _NumberLiteral, GetBackstageObject());
    set => SetProperty(ref _NumberLiteral, value);
  }
  private NumberLiteral? _NumberLiteral;

  /// <summary>
  ///   Reference to the string values used for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringReference))]
  public StringReference? StringReference
  {
    get => GetElement<StringReference, DXDC.StringReference>(ref _StringReference, GetBackstageObject());
    set => SetProperty(ref _StringReference, value);
  }
  private StringReference? _StringReference;

  /// <summary>
  ///   Literal string values for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringLiteral))]
  public StringLiteral? StringLiteral
  {
    get => GetElement<StringLiteral, DXDC.StringLiteral>(ref _StringLiteral, GetBackstageObject());
    set => SetProperty(ref _StringLiteral, value);
  }
  private StringLiteral? _StringLiteral;
}
