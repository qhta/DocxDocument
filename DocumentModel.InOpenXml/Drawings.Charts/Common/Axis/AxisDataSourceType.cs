namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the data source for an axis in a chart.
///   This class allows specifying different types of data sources, such as references or literals for numbers and strings, to define the values displayed along a chart axis.
/// </summary>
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
    get => GetElement<MultiLevelStringReference, DXDC.MultiLevelStringReference>(ref _MultiLevelStringReference, GetBackstageElement());
    set => UpdateField(ref _MultiLevelStringReference, value, nameof(MultiLevelStringReference));
  }

  private MultiLevelStringReference? _MultiLevelStringReference;

  /// <summary>
  ///   Reference to a numeric data source, typically pointing to a cell range containing numeric values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetElement<NumberReference, DXDC.NumberReference>(ref _NumberReference, GetBackstageElement());
    set => UpdateField(ref _NumberReference, value, nameof(NumberReference));
  }

  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values provided directly for the axis data source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetElement<NumberLiteral, DXDC.NumberLiteral>(ref _NumberLiteral, GetBackstageElement());
    set => UpdateField(ref _NumberLiteral, value, nameof(NumberLiteral));
  }

  private NumberLiteral? _NumberLiteral;

  /// <summary>
  ///   Reference to a string data source, typically pointing to a cell range containing text values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringReference))]
  public StringReference? StringReference
  {
    get => GetElement<StringReference, DXDC.StringReference>(ref _StringReference, GetBackstageElement());
    set => UpdateField(ref _StringReference, value, nameof(StringReference));
  }

  private StringReference? _StringReference;

  /// <summary>
  ///   Literal string values provided directly for the axis data source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringLiteral))]
  public StringLiteral? StringLiteral
  {
    get => GetElement<StringLiteral, DXDC.StringLiteral>(ref _StringLiteral, GetBackstageElement());
    set => UpdateField(ref _StringLiteral, value, nameof(StringLiteral));
  }

  private StringLiteral? _StringLiteral;
}