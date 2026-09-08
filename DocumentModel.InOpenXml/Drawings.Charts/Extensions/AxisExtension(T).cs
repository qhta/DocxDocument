namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for an axis, providing additional numbering format options.
/// </summary>
public partial class AxisExtension<T> : Extension<T> where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  ///   Numbering format configuration for the category axis extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberingFormat))]
  public NumberingFormat3? NumberingFormat
  {
    get => GetElement<NumberingFormat3?, DXDC.NumberingFormat>(ref _NumberingFormat, GetBackstageElement());
    set => UpdateField(ref _NumberingFormat, value);
  }
  private NumberingFormat3? _NumberingFormat;
}