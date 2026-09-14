namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the PageMargins Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.PageMargins))]
[DataContract]
[XmlRoot("PageMargins", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(PrintSettings))]
public partial class PageMargins: ModelElement<DXO16DCD.PageMargins>
{
  /// <summary>
  /// Specifies the l.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.L))]
  public Double? L
  {
    get => GetProperty<Double>(ref _L, GetBackstageObject()?.L);
    set => SetProperty(ref _L, value);
  }
  private Double? _L;

  /// <summary>
  /// Specifies the r.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.R))]
  public Double? R
  {
    get => GetProperty<Double>(ref _R, GetBackstageObject()?.R);
    set => SetProperty(ref _R, value);
  }
  private Double? _R;

  /// <summary>
  /// Specifies the t.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.T))]
  public Double? T
  {
    get => GetProperty<Double>(ref _T, GetBackstageObject()?.T);
    set => SetProperty(ref _T, value);
  }
  private Double? _T;

  /// <summary>
  /// Specifies the b.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.B))]
  public Double? B
  {
    get => GetProperty<Double>(ref _B, GetBackstageObject()?.B);
    set => SetProperty(ref _B, value);
  }
  private Double? _B;

  /// <summary>
  /// Specifies the header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.Header))]
  public Double? Header
  {
    get => GetProperty<Double>(ref _Header, GetBackstageObject()?.Header);
    set => SetProperty(ref _Header, value);
  }
  private Double? _Header;

  /// <summary>
  /// Specifies the footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.Footer))]
  public Double? Footer
  {
    get => GetProperty<Double>(ref _Footer, GetBackstageObject()?.Footer);
    set => SetProperty(ref _Footer, value);
  }
  private Double? _Footer;
}