namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents information about a single HTML div element in a Wordprocessing document.
/// This class provides properties for div identification, blockquote and body flags, margins, borders, and child div elements, enabling advanced configuration and management of HTML div structures within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DivBorders</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Div))]
[DataContract]
[XmlRoot("Div", Namespace = "DocumentModel.Wordprocessing")]
public partial class Div : ModelElementWithItems<DXW.Div>
{
  /// <summary>
  /// Data ID for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.Id))]
  public Int32? Id
  {
    get => GetProperty<int>(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private Int32? _Id;

  /// <summary>
  /// Indicates whether the div represents an HTML blockquote element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.BlockQuote))]
  public bool? IsBlockQuote
  {
    get => GetProperty(ref _IsBlockQuote, GetBackstageObject()?.BlockQuote);
    set => SetProperty(ref _IsBlockQuote, value);
  }
  private bool? _IsBlockQuote;

  /// <summary>
  /// Indicates whether the div represents an HTML body element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.BodyDiv))]
  public bool? IsBody
  {
    get => GetProperty(ref _IsBody, GetBackstageObject()?.BodyDiv);
    set => SetProperty(ref _IsBody, value);
  }
  private bool? _IsBody;

  /// <summary>
  /// Left margin for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.LeftMarginDiv))]
  public Twips? LeftMargin
  {
    get => GetProperty(ref _LeftMargin, GetBackstageObject()?.LeftMarginDiv);
    set => SetProperty(ref _LeftMargin, value);
  }
  private Twips? _LeftMargin;

  /// <summary>
  /// Right margin for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.RightMarginDiv))]
  public Twips? RightMargin
  {
    get => GetProperty(ref _RightMargin, GetBackstageObject()?.RightMarginDiv);
    set => SetProperty(ref _RightMargin, value);
  }
  private Twips? _RightMargin;

  /// <summary>
  /// Top margin for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.TopMarginDiv))]
  public Twips? TopMargin
  {
    get => GetProperty(ref _TopMargin, GetBackstageObject()?.TopMarginDiv);
    set => SetProperty(ref _TopMargin, value);
  }
  private Twips? _TopMargin;

  /// <summary>
  /// Bottom margin for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.BottomMarginDiv))]
  public Twips? BottomMargin
  {
    get => GetProperty(ref _BottomMargin, GetBackstageObject()?.BottomMarginDiv);
    set => SetProperty(ref _BottomMargin, value);
  }
  private Twips? _BottomMargin;

  /// <summary>
  /// Set of borders for the HTML div element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Div.DivBorder))]
  public DivBorders? DivBorder
  {
    get => GetProperty<DivBorders>(ref _DivBorder, GetBackstageObject()?.DivBorder);
    set => SetProperty(ref _DivBorder, value);
  }
  private DivBorders? _DivBorder;

}
