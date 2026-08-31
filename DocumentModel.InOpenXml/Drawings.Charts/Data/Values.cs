namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the values for a chart series.
///   This class defines the data source for the values, which can be either a reference to a range or a set of literal values.
/// </summary>
[OpenXmlType(typeof(DXDC.Values))]
[DataContract]
[XmlRoot("Values", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Values: ModelElement<DXDC.Values>
{
  /// <summary>
  ///   Reference to a numeric data source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Values.NumberReference))]
  public NumberReference? NumberReference
  {
    get => _NumberReference ??= (NumberReference?)GetProperty<NumberReference?>(GetBackstageElement()?.NumberReference);
    set => UpdateField(ref _NumberReference, value, nameof(NumberReference));
  }

  private NumberReference? _NumberReference;

  /// <summary>
  ///   Literal numeric values provided directly.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Values.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => _NumberLiteral ??= (NumberLiteral?)GetProperty<NumberLiteral?>(GetBackstageElement()?.NumberLiteral);
    set => UpdateField(ref _NumberLiteral, value, nameof(NumberLiteral));
  }

  private NumberLiteral? _NumberLiteral;
}