namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Header and Footer.
/// </summary>
[OpenXmlType(typeof(DXDC.HeaderFooter))]
[DataContract]
[XmlRoot("HeaderFooter", Namespace = "DocumentModel.Drawings.Charts")]
public partial class HeaderFooter: ModelElement<DXDC.HeaderFooter>
{
  /// <summary>
  ///   Align With Margins
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.AlignWithMargins))]
  public bool? AlignWithMargins
  {
    get => _AlignWithMargins ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AlignWithMargins);
    set => UpdateField(ref _AlignWithMargins, value, nameof(AlignWithMargins));
  }

  private bool? _AlignWithMargins;

  /// <summary>
  ///   Different Odd Even
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.DifferentOddEven))]
  public bool? DifferentOddEven
  {
    get => _DifferentOddEven ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.DifferentOddEven);
    set => UpdateField(ref _DifferentOddEven, value, nameof(DifferentOddEven));
  }

  private bool? _DifferentOddEven;

  /// <summary>
  ///   Different First
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.DifferentFirst))]
  public bool? DifferentFirst
  {
    get => _DifferentFirst ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.DifferentFirst);
    set => UpdateField(ref _DifferentFirst, value, nameof(DifferentFirst));
  }

  private bool? _DifferentFirst;

  /// <summary>
  ///   Odd Header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.OddHeader))]
  public string? OddHeader
  {
    get => _OddHeader ??= (string?)GetProperty<string?>(GetBackstageElement()?.OddHeader);
    set => UpdateField(ref _OddHeader, value, nameof(OddHeader));
  }

  private string? _OddHeader;

  /// <summary>
  ///   Odd Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.OddFooter))]
  public string? OddFooter
  {
    get => _OddFooter ??= (string?)GetProperty<string?>(GetBackstageElement()?.OddFooter);
    set => UpdateField(ref _OddFooter, value, nameof(OddFooter));
  }

  private string? _OddFooter;

  /// <summary>
  ///   Even Header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.EvenHeader))]
  public string? EvenHeader
  {
    get => _EvenHeader ??= (string?)GetProperty<string?>(GetBackstageElement()?.EvenHeader);
    set => UpdateField(ref _EvenHeader, value, nameof(EvenHeader));
  }

  private string? _EvenHeader;

  /// <summary>
  ///   Even Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.EvenFooter))]
  public string? EvenFooter
  {
    get => _EvenFooter ??= (string?)GetProperty<string?>(GetBackstageElement()?.EvenFooter);
    set => UpdateField(ref _EvenFooter, value, nameof(EvenFooter));
  }

  private string? _EvenFooter;

  /// <summary>
  ///   First Header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.FirstHeader))]
  public string? FirstHeader
  {
    get => _FirstHeader ??= (string?)GetProperty<string?>(GetBackstageElement()?.FirstHeader);
    set => UpdateField(ref _FirstHeader, value, nameof(FirstHeader));
  }

  private string? _FirstHeader;

  /// <summary>
  ///   First Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.FirstFooter))]
  public string? FirstFooter
  {
    get => _FirstFooter ??= (string?)GetProperty<string?>(GetBackstageElement()?.FirstFooter);
    set => UpdateField(ref _FirstFooter, value, nameof(FirstFooter));
  }

  private string? _FirstFooter;
}