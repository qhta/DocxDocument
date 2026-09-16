namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the data source for an axis in a chart.
///   This class allows specifying different types of data sources, such as references or literals for numbers and strings, to define the values displayed along a chart axis.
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
[OpenXmlType(typeof(DXDC.AxisDataSourceType))]
[DataContract]
[XmlRoot("AxisDataSourceType", Namespace = "DocumentModel.Drawings.Charts")]
public partial class AxisDataSourceType: ModelElement<DXDC.AxisDataSourceType>
{
  /// <summary>
  ///   Reference to a multi-level string data source, used for hierarchical or grouped axis labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MultiLevelStringReference))]
  public MultiLevelStringReference? MultiLevelStringReference
  {
    get => GetElement(ref _MultiLevelStringReference, GetBackstageObject(), typeof(DXDC.MultiLevelStringReference));
    set => SetProperty(ref _MultiLevelStringReference, value);
  }
  private MultiLevelStringReference? _MultiLevelStringReference;

  /// <summary>
  ///   Reference to a numeric data source, typically pointing to a cell range containing numeric values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetElement(ref _NumberReference, GetBackstageObject(), typeof(DXDC.NumberReference));
    set => SetProperty(ref _NumberReference, value);
  }
  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values provided directly for the axis data source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetElement(ref _NumberLiteral, GetBackstageObject(), typeof(DXDC.NumberLiteral));
    set => SetProperty(ref _NumberLiteral, value);
  }
  private NumberLiteral? _NumberLiteral;

  /// <summary>
  ///   Reference to a string data source, typically pointing to a cell range containing text values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringReference))]
  public StringReference? StringReference
  {
    get => GetElement(ref _StringReference, GetBackstageObject(), typeof(DXDC.StringReference));
    set => SetProperty(ref _StringReference, value);
  }
  private StringReference? _StringReference;

  /// <summary>
  ///   Literal string values provided directly for the axis data source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringLiteral))]
  public StringLiteral? StringLiteral
  {
    get => GetElement(ref _StringLiteral, GetBackstageObject(), typeof(DXDC.StringLiteral));
    set => SetProperty(ref _StringLiteral, value);
  }
  private StringLiteral? _StringLiteral;
}
