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
    get => GetValueProperty<bool>(ref _AlignWithMargins, GetBackstageElement()?.AlignWithMargins);
    set => UpdateField(ref _AlignWithMargins, value);
  }

  private bool? _AlignWithMargins;

  /// <summary>
  ///   Different Odd Even
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.DifferentOddEven))]
  public bool? DifferentOddEven
  {
    get => GetValueProperty<bool>(ref _DifferentOddEven, GetBackstageElement()?.DifferentOddEven);
    set => UpdateField(ref _DifferentOddEven, value);
  }

  private bool? _DifferentOddEven;

  /// <summary>
  ///   Different First
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.DifferentFirst))]
  public bool? DifferentFirst
  {
    get => GetValueProperty<bool>(ref _DifferentFirst, GetBackstageElement()?.DifferentFirst);
    set => UpdateField(ref _DifferentFirst, value);
  }

  private bool? _DifferentFirst;

  /// <summary>
  ///   Odd Header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.OddHeader))]
  public string? OddHeader
  {
    get => GetStringProperty(ref _OddHeader, GetBackstageElement()?.OddHeader);
    set => UpdateStringField(ref _OddHeader, value);
  }

  private string? _OddHeader;

  /// <summary>
  ///   Odd Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.OddFooter))]
  public string? OddFooter
  {
    get => GetStringProperty(ref _OddFooter, GetBackstageElement()?.OddFooter);
    set => UpdateStringField(ref _OddFooter, value);
  }

  private string? _OddFooter;

  /// <summary>
  ///   Even Header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.EvenHeader))]
  public string? EvenHeader
  {
    get => GetStringProperty(ref _EvenHeader, GetBackstageElement()?.EvenHeader);
    set => UpdateStringField(ref _EvenHeader, value);
  }

  private string? _EvenHeader;

  /// <summary>
  ///   Even Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.EvenFooter))]
  public string? EvenFooter
  {
    get => GetStringProperty(ref _EvenFooter, GetBackstageElement()?.EvenFooter);
    set => UpdateStringField(ref _EvenFooter, value);
  }

  private string? _EvenFooter;

  /// <summary>
  ///   First Header.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.FirstHeader))]
  public string? FirstHeader
  {
    get => GetStringProperty(ref _FirstHeader, GetBackstageElement()?.FirstHeader);
    set => UpdateStringField(ref _FirstHeader, value);
  }

  private string? _FirstHeader;

  /// <summary>
  ///   First Footer.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.HeaderFooter.FirstFooter))]
  public string? FirstFooter
  {
    get => GetStringProperty(ref _FirstFooter, GetBackstageElement()?.FirstFooter);
    set => UpdateStringField(ref _FirstFooter, value);
  }

  private string? _FirstFooter;
}