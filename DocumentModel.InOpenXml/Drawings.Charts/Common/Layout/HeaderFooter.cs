namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Header and Footer.
/// </summary>
[OpenXmlType(typeof(DXDC.HeaderFooter))]
[DataContract]
[XmlRoot("HeaderFooter", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PrintSettings))]
public partial class HeaderFooter: ModelElement<DXDC.HeaderFooter>
{
  /// <summary>
  ///   Align With Margins
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.AlignWithMargins))]
  public bool? AlignWithMargins
  {
    get => GetProperty<bool>(ref _AlignWithMargins, GetBackstageObject()?.AlignWithMargins);
    set => SetProperty(ref _AlignWithMargins, value);
  }
  private bool? _AlignWithMargins;

  /// <summary>
  ///   Different Odd Even
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.DifferentOddEven))]
  public bool? DifferentOddEven
  {
    get => GetProperty<bool>(ref _DifferentOddEven, GetBackstageObject()?.DifferentOddEven);
    set => SetProperty(ref _DifferentOddEven, value);
  }
  private bool? _DifferentOddEven;

  /// <summary>
  ///   Different First
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.DifferentFirst))]
  public bool? DifferentFirst
  {
    get => GetProperty<bool>(ref _DifferentFirst, GetBackstageObject()?.DifferentFirst);
    set => SetProperty(ref _DifferentFirst, value);
  }
  private bool? _DifferentFirst;

  /// <summary>
  ///   Odd Header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.OddHeader))]
  public string? OddHeader
  {
    get => GetProperty(ref _OddHeader, GetBackstageObject()?.OddHeader);
    set => SetProperty(ref _OddHeader, value);
  }
  private string? _OddHeader;

  /// <summary>
  ///   Odd Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.OddFooter))]
  public string? OddFooter
  {
    get => GetProperty(ref _OddFooter, GetBackstageObject()?.OddFooter);
    set => SetProperty(ref _OddFooter, value);
  }
  private string? _OddFooter;

  /// <summary>
  ///   Even Header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.EvenHeader))]
  public string? EvenHeader
  {
    get => GetProperty(ref _EvenHeader, GetBackstageObject()?.EvenHeader);
    set => SetProperty(ref _EvenHeader, value);
  }
  private string? _EvenHeader;

  /// <summary>
  ///   Even Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.EvenFooter))]
  public string? EvenFooter
  {
    get => GetProperty(ref _EvenFooter, GetBackstageObject()?.EvenFooter);
    set => SetProperty(ref _EvenFooter, value);
  }
  private string? _EvenFooter;

  /// <summary>
  ///   First Header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.FirstHeader))]
  public string? FirstHeader
  {
    get => GetProperty(ref _FirstHeader, GetBackstageObject()?.FirstHeader);
    set => SetProperty(ref _FirstHeader, value);
  }
  private string? _FirstHeader;

  /// <summary>
  ///   First Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.FirstFooter))]
  public string? FirstFooter
  {
    get => GetProperty(ref _FirstFooter, GetBackstageObject()?.FirstFooter);
    set => SetProperty(ref _FirstFooter, value);
  }
  private string? _FirstFooter;
}