namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents information about a single HTML div element in a Wordprocessing document.
/// This class provides properties for div identification, blockquote and body flags, margins, borders, and child div elements, enabling advanced configuration and management of HTML div structures within the document.
/// </summary>
[OpenXmlType(typeof(DXW.Div))]
[DataContract]
[XmlRoot("DivElement", Namespace = "DocumentModel.Wordprocessing")]
public partial class DivElement : ModelElement<DXW.Div>
{
  /// <summary>
  /// Data ID for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.Id))]
  public Int32? Id
  {
    get => GetProperty<int>(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }
  private Int32? _Id;

  /// <summary>
  /// Indicates whether the div represents an HTML blockquote element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.BlockQuote))]
  public bool? IsBlockQuote
  {
    get => GetProperty(ref _IsBlockQuote, GetBackstageElement()?.BlockQuote);
    set => UpdateField(ref _IsBlockQuote, value);
  }
  private bool? _IsBlockQuote;

  /// <summary>
  /// Indicates whether the div represents an HTML body element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.BodyDiv))]
  public bool? IsBody
  {
    get => GetProperty(ref _IsBody, GetBackstageElement()?.BodyDiv);
    set => UpdateField(ref _IsBody, value);
  }
  private bool? _IsBody;

  /// <summary>
  /// Left margin for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.LeftMarginDiv))]
  public Twips? LeftMargin
  {
    get => GetProperty(ref _LeftMargin, GetBackstageElement()?.LeftMarginDiv);
    set => UpdateField(ref _LeftMargin, value);
  }
  private Twips? _LeftMargin;

  /// <summary>
  /// Right margin for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.RightMarginDiv))]
  public Twips? RightMargin
  {
    get => GetProperty(ref _RightMargin, GetBackstageElement()?.RightMarginDiv);
    set => UpdateField(ref _RightMargin, value);
  }
  private Twips? _RightMargin;

  /// <summary>
  /// Top margin for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.TopMarginDiv))]
  public Twips? TopMargin
  {
    get => GetProperty(ref _TopMargin, GetBackstageElement()?.TopMarginDiv);
    set => UpdateField(ref _TopMargin, value);
  }
  private Twips? _TopMargin;

  /// <summary>
  /// Bottom margin for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.BottomMarginDiv))]
  public Twips? BottomMargin
  {
    get => GetProperty(ref _BottomMargin, GetBackstageElement()?.BottomMarginDiv);
    set => UpdateField(ref _BottomMargin, value);
  }
  private Twips? _BottomMargin;

  /// <summary>
  /// Set of borders for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.DivBorder))]
  public DivBorders? DivBorder
  {
    get => GetProperty<DivBorders>(ref _DivBorder, GetBackstageElement()?.DivBorder);
    set => UpdateField(ref _DivBorder, value);
  }
  private DivBorders? _DivBorder;

  /// <summary>
  /// Collection of child div elements nested within this div.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXW.DivsChild))]
  public DivCollection? Children
  {
    get => _Children;
    set => UpdateField(ref _Children, value);
  }
  private DivCollection? _Children;
}