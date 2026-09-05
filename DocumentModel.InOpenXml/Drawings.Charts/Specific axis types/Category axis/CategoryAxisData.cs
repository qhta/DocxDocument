namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the data for a category axis, including multi-level string references, number references, literals, and string references.
/// </summary>
[OpenXmlType(typeof(DXDC.CategoryAxisData))]
[DataContract]
[XmlRoot("CategoryAxisData", Namespace = "DocumentModel.Drawings.Charts")]
public partial class CategoryAxisData: ModelElement<DXDC.CategoryAxisData>
{
  /// <summary>
  ///   Multi-level string reference for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MultiLevelStringReference))]
  public MultiLevelStringReference? MultiLevelStringReference
  {
    get => GetElement<MultiLevelStringReference, DXDC.MultiLevelStringReference>(ref _MultiLevelStringReference, GetBackstageElement());
    set => UpdateField(ref _MultiLevelStringReference, value);
  }

  private MultiLevelStringReference? _MultiLevelStringReference;

  /// <summary>
  ///   Reference to the numeric values used for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetElement<NumberReference, DXDC.NumberReference>(ref _NumberReference, GetBackstageElement());
    set => UpdateField(ref _NumberReference, value);
  }

  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetElement<NumberLiteral, DXDC.NumberLiteral>(ref _NumberLiteral, GetBackstageElement());
    set => UpdateField(ref _NumberLiteral, value);
  }

  private NumberLiteral? _NumberLiteral;

  /// <summary>
  ///   Reference to the string values used for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringReference))]
  public StringReference? StringReference
  {
    get => GetElement<StringReference, DXDC.StringReference>(ref _StringReference, GetBackstageElement());
    set => UpdateField(ref _StringReference, value);
  }

  private StringReference? _StringReference;

  /// <summary>
  ///   Literal string values for category axis data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringLiteral))]
  public StringLiteral? StringLiteral
  {
    get => GetElement<StringLiteral, DXDC.StringLiteral>(ref _StringLiteral, GetBackstageElement());
    set => UpdateField(ref _StringLiteral, value);
  }

  private StringLiteral? _StringLiteral;
}