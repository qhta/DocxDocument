namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the PageMargins Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.PageMargins))]
[DataContract]
[XmlRoot("PageMargins", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class PageMargins: ModelElement<DXO16DCD.PageMargins>
{
  /// <summary>
  /// Specifies the l.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.L))]
  public Double? L
  {
    get => GetValueProperty<Double>(ref _L, GetBackstageElement()?.L);
    set => UpdateField(ref _L, value);
  }

  private Double? _L;

  /// <summary>
  /// Specifies the r.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.R))]
  public Double? R
  {
    get => GetValueProperty<Double>(ref _R, GetBackstageElement()?.R);
    set => UpdateField(ref _R, value);
  }

  private Double? _R;

  /// <summary>
  /// Specifies the t.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.T))]
  public Double? T
  {
    get => GetValueProperty<Double>(ref _T, GetBackstageElement()?.T);
    set => UpdateField(ref _T, value);
  }

  private Double? _T;

  /// <summary>
  /// Specifies the b.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.B))]
  public Double? B
  {
    get => GetValueProperty<Double>(ref _B, GetBackstageElement()?.B);
    set => UpdateField(ref _B, value);
  }

  private Double? _B;

  /// <summary>
  /// Specifies the header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.Header))]
  public Double? Header
  {
    get => GetValueProperty<Double>(ref _Header, GetBackstageElement()?.Header);
    set => UpdateField(ref _Header, value);
  }

  private Double? _Header;

  /// <summary>
  /// Specifies the footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.PageMargins.Footer))]
  public Double? Footer
  {
    get => GetValueProperty<Double>(ref _Footer, GetBackstageElement()?.Footer);
    set => UpdateField(ref _Footer, value);
  }

  private Double? _Footer;
}