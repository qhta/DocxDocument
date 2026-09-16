namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Plus or Minus base class.
/// </summary>
public abstract partial class PlusMinus<T> : ModelElement<T> where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  /// NumberReference to a cell range containing numeric values that define the positive or negative error range for the error bars.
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
  /// Numeric literal values provided directly for the positive or negative error range of the error bars.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberLiteral))]
  public NumberLiteral? NumberLiteral
  {
    get => GetElement(ref _NumberLiteral, GetBackstageObject(), typeof(DXDC.NumberLiteral));
    set => SetProperty(ref _NumberLiteral, value);
  }
  private NumberLiteral? _NumberLiteral;
}