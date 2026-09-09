namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the Y values for a chart series, including references and literals.
/// </summary>
[OpenXmlType(typeof(DXDC.YValues))]
[DataContract]
[XmlRoot("YValues", Namespace = "DocumentModel.Drawings.Charts")]
public partial class YValues : ModelElement<DXDC.YValues>
{
  /// <summary>
  ///   Reference to the numeric values used for Y values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.YValues.NumberReference))]
  public NumberReference? NumberReference
  {
    get => GetProperty<NumberReference>(ref _NumberReference, GetBackstageElement()?.NumberReference);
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
    get => GetProperty<NumberLiteral>(ref _NumberLiteral, GetBackstageElement()?.NumberLiteral);
    set => SetProperty(ref _NumberLiteral, value);
  }
  private NumberLiteral? _NumberLiteral;
}