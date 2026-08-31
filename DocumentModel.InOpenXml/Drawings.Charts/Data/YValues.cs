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
    get => _NumberReference ??= (NumberReference?)GetProperty<NumberReference?>(GetBackstageElement()?.NumberReference);
    set => UpdateField(ref _NumberReference, value, nameof(NumberReference));
  }
  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values for Y values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.YValues.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => _NumberLiteral ??= (NumberLiteral?)GetProperty<NumberLiteral?>(GetBackstageElement()?.NumberLiteral);
    set => UpdateField(ref _NumberLiteral, value, nameof(NumberLiteral));
  }
  private NumberLiteral? _NumberLiteral;
}