namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents text content in a chart, supporting references, rich text, and literals.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.RichText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.StringLiteral</description></item>
/// <item><description>DocumentModel.Drawings.Charts.StringReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ChartText))]
[DataContract]
[XmlRoot("ChartText", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DataLabel))]
[ChildOf(typeof(DisplayUnitsLabel))]
[ChildOf(typeof(Title))]
[ChildOf(typeof(TrendlineLabel))]
public partial class ChartText: ModelElement<DXDC.ChartText>
{
  /// <summary>
  ///   Reference to a string data source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartText.StringReference))]
  public StringReference? StringReference
  {
    get => GetProperty<StringReference>(ref _StringReference, GetBackstageObject()?.StringReference);
    set => SetProperty(ref _StringReference, value);
  }
  private StringReference? _StringReference;

  /// <summary>
  ///   Rich text content with formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartText.RichText))]
  public RichText? RichText
  {
    get => GetProperty<RichText>(ref _RichText, GetBackstageObject()?.RichText);
    set => SetProperty(ref _RichText, value);
  }
  private RichText? _RichText;

  /// <summary>
  ///   Literal string value provided directly.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartText.StringLiteral))]
  public StringLiteral? StringLiteral
  {
    get => GetProperty<StringLiteral>(ref _StringLiteral, GetBackstageObject()?.StringLiteral);
    set => SetProperty(ref _StringLiteral, value);
  }
  private StringLiteral? _StringLiteral;
}
