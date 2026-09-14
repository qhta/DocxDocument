namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Page Margins.
/// </summary>
[OpenXmlType(typeof(DXDC.PageMargins))]
[DataContract]
[XmlRoot("PageMargins", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PrintSettings))]
public partial class PageMargins: ModelElement<DXDC.PageMargins>
{
  /// <summary>
  ///   Left
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Left))]
  public Double? Left
  {
    get => GetProperty<Double>(ref _Left, GetBackstageObject()?.Left);
    set => SetProperty(ref _Left, value);
  }
  private Double? _Left;

  /// <summary>
  ///   Right
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Right))]
  public Double? Right
  {
    get => GetProperty<Double>(ref _Right, GetBackstageObject()?.Right);
    set => SetProperty(ref _Right, value);
  }
  private Double? _Right;

  /// <summary>
  ///   Top
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Top))]
  public Double? Top
  {
    get => GetProperty<Double>(ref _Top, GetBackstageObject()?.Top);
    set => SetProperty(ref _Top, value);
  }
  private Double? _Top;

  /// <summary>
  ///   Bottom
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Bottom))]
  public Double? Bottom
  {
    get => GetProperty<Double>(ref _Bottom, GetBackstageObject()?.Bottom);
    set => SetProperty(ref _Bottom, value);
  }
  private Double? _Bottom;

  /// <summary>
  ///   Header
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Header))]
  public Double? Header
  {
    get => GetProperty<Double>(ref _Header, GetBackstageObject()?.Header);
    set => SetProperty(ref _Header, value);
  }
  private Double? _Header;

  /// <summary>
  ///   Footer
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PageMargins.Footer))]
  public Double? Footer
  {
    get => GetProperty<Double>(ref _Footer, GetBackstageObject()?.Footer);
    set => SetProperty(ref _Footer, value);
  }
  private Double? _Footer;
}