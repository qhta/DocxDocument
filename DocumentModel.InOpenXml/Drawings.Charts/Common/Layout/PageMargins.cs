namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Page Margins.
/// </summary>
[OpenXmlType(typeof(DXDC.PageMargins))]
[DataContract]
[XmlRoot("PageMargins", Namespace = "DocumentModel.Drawings.Charts")]
public partial class PageMargins: ModelElement<DXDC.PageMargins>
{
  /// <summary>
  ///   Left
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Left))]
  public Double? Left
  {
    get => _Left ??= GetValueProperty<Double>(GetBackstageElement()?.Left);
    set => UpdateField(ref _Left, value);
  }

  private Double? _Left;

  /// <summary>
  ///   Right
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Right))]
  public Double? Right
  {
    get => _Right ??= GetValueProperty<Double>(GetBackstageElement()?.Right);
    set => UpdateField(ref _Right, value);
  }

  private Double? _Right;

  /// <summary>
  ///   Top
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Top))]
  public Double? Top
  {
    get => _Top ??= GetValueProperty<Double>(GetBackstageElement()?.Top);
    set => UpdateField(ref _Top, value);
  }

  private Double? _Top;

  /// <summary>
  ///   Bottom
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Bottom))]
  public Double? Bottom
  {
    get => _Bottom ??= GetValueProperty<Double>(GetBackstageElement()?.Bottom);
    set => UpdateField(ref _Bottom, value);
  }

  private Double? _Bottom;

  /// <summary>
  ///   Header
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Header))]
  public Double? Header
  {
    get => _Header ??= GetValueProperty<Double>(GetBackstageElement()?.Header);
    set => UpdateField(ref _Header, value);
  }

  private Double? _Header;

  /// <summary>
  ///   Footer
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Footer))]
  public Double? Footer
  {
    get => _Footer ??= GetValueProperty<Double>(GetBackstageElement()?.Footer);
    set => UpdateField(ref _Footer, value);
  }

  private Double? _Footer;
}