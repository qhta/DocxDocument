namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents the size values for bubbles in a bubble chart, including references and literals.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberLiteral</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.BubbleSize))]
[DataContract]
[XmlRoot("BubbleSize", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(BubbleChartSeries))]
public partial class BubbleSize : ModelElement<DXDC.BubbleSize>
{
  /// <summary>
  ///   Reference to the numeric values used for bubble sizes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleSize.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetProperty(ref _NumberReference, GetBackstageObject()?.NumberReference);
    set => SetProperty(ref _NumberReference, value);
  }
  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values for bubble sizes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BubbleSize.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetProperty(ref _NumberLiteral, GetBackstageObject()?.NumberLiteral);
    set => SetProperty(ref _NumberLiteral, value);
  }
  private NumberLiteral? _NumberLiteral;
}
