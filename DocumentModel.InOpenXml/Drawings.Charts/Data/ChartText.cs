namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents text content in a chart, supporting references, rich text, and literals.
/// </summary>
[OpenXmlType(typeof(DXDC.ChartText))]
[DataContract]
[XmlRoot("ChartText", Namespace = "DocumentModel.Drawings.Charts")]
public partial class ChartText: ModelElement<DXDC.ChartText>
{
  /// <summary>
  ///   Reference to a string data source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartText.StringReference))]
  public StringReference? StringReference
  {
    get => GetProperty<StringReference>(ref _StringReference, GetBackstageElement()?.StringReference);
    set => UpdateField(ref _StringReference, value, nameof(StringReference));
  }

  private StringReference? _StringReference;

  /// <summary>
  ///   Rich text content with formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartText.RichText))]
  public RichText? RichText
  {
    get => GetProperty<RichText>(ref _RichText, GetBackstageElement()?.RichText);
    set => UpdateField(ref _RichText, value, nameof(RichText));
  }

  private RichText? _RichText;

  /// <summary>
  ///   Literal string value provided directly.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartText.StringLiteral))]
  public StringLiteral? StringLiteral
  {
    get => GetProperty<StringLiteral>(ref _StringLiteral, GetBackstageElement()?.StringLiteral);
    set => UpdateField(ref _StringLiteral, value, nameof(StringLiteral));
  }

  private StringLiteral? _StringLiteral;
}