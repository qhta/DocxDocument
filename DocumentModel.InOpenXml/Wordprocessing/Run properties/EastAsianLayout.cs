namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents East Asian typography layout properties for a text run in WordprocessingML documents.
/// This class provides options for two lines in one, bracket display, vertical text rotation, and compression, enabling advanced formatting for East Asian scripts.
/// </summary>
[OpenXmlType(typeof(DXW.EastAsianLayout))]
[DataContract]
[XmlRoot("EastAsianLayout", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(NumberingSymbolRunProperties))]
[ChildOf(typeof(ParagraphMarkRunProperties))]
[ChildOf(typeof(PreviousParagraphMarkRunProperties))]
[ChildOf(typeof(PreviousRunProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(StyleRunProperties))]
[ChildOf(typeof(TableStyleRunProperties))]
public partial class EastAsianLayout: ModelElement<DXW.EastAsianLayout>
{
  /// <summary>
  /// Identifier for the East Asian typography run, used to distinguish multiple layout effects within the same document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EastAsianLayout.Id))]
  public Int32? Id
  {
    get => GetProperty<int>(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private Int32? _Id;

  /// <summary>
  /// Indicates whether two lines in one layout is applied, displaying text as two sub-lines within a single line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EastAsianLayout.Combine))]
  public bool? Combine
  {
    get => GetProperty<bool>(ref _Combine, GetBackstageObject()?.Combine);
    set => SetProperty(ref _Combine, value);
  }
  private bool? _Combine;

  /// <summary>
  /// Specifies the type of brackets to display around two lines in one layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EastAsianLayout.CombineBrackets))]
  public CombineBracket? CombineBrackets
  {
    get => GetProperty<CombineBracket>(ref _CombineBrackets, GetBackstageObject()?.CombineBrackets);
    set => SetProperty(ref _CombineBrackets, value);
  }
  private CombineBracket? _CombineBrackets;

  /// <summary>
  /// Indicates whether horizontal text is rotated for vertical layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EastAsianLayout.Vertical))]
  public bool? Vertical
  {
    get => GetProperty<bool>(ref _Vertical, GetBackstageObject()?.Vertical);
    set => SetProperty(ref _Vertical, value);
  }
  private bool? _Vertical;

  /// <summary>
  /// Indicates whether rotated text is compressed to fit the line height in vertical layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EastAsianLayout.VerticalCompress))]
  public bool? VerticalCompress
  {
    get => GetProperty<bool>(ref _VerticalCompress, GetBackstageObject()?.VerticalCompress);
    set => SetProperty(ref _VerticalCompress, value);
  }
  private bool? _VerticalCompress;
}