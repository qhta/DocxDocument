namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the border settings for a paragraph in a WordprocessingML document.
/// This class provides properties for configuring borders on all sides of a paragraph, as well as between identical paragraphs and between facing pages, enabling advanced formatting and visual separation of paragraph content.
/// </summary>
[OpenXmlType(typeof(DXW.ParagraphBorders))]
[DataContract]
[XmlRoot("ParagraphBorders", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(ParagraphProperties))]
[ChildOf(typeof(PreviousParagraphProperties))]
public partial class ParagraphBorders: ModelElement<DXW.ParagraphBorders>
{
  /// <summary>
  /// Border above identical paragraphs, specifying the top border of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.TopBorder))]
  public Border<DXW.TopBorder>? TopBorder
  {
    get => GetProperty(ref _TopBorder);
    set => SetProperty(ref _TopBorder, value);
  }

  private Border<DXW.TopBorder>? _TopBorder;

  /// <summary>
  /// Left border of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.LeftBorder))]
  public Border<DXW.LeftBorder>? LeftBorder
  {
    get => GetProperty(ref _LeftBorder);
    set => SetProperty(ref _LeftBorder, value);
  }
  private Border<DXW.LeftBorder>? _LeftBorder;

  /// <summary>
  /// Border between identical paragraphs, specifying the bottom border of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.BottomBorder))]
  public Border<DXW.BottomBorder>? BottomBorder
  {
    get => GetProperty(ref _BottomBorder);
    set => SetProperty(ref _BottomBorder, value);
  }
  private Border<DXW.BottomBorder>? _BottomBorder;

  /// <summary>
  /// Right border of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.RightBorder))]
  public Border<DXW.RightBorder>? RightBorder
  {
    get => GetProperty(ref _RightBorder);
    set => SetProperty(ref _RightBorder, value);
  }
  private Border<DXW.RightBorder>? _RightBorder;

  /// <summary>
  /// Border between identical paragraphs, used to visually separate consecutive paragraphs with the same formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.BetweenBorder))]
  public Border<DXW.BetweenBorder>? BetweenBorder
  {
    get => GetProperty(ref _BetweenBorder);
    set => SetProperty(ref _BetweenBorder, value);
  }
  private Border<DXW.BetweenBorder>? _BetweenBorder;

  /// <summary>
  /// Border between facing pages, specifying a vertical bar border for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.BarBorder))]
  public Border<DXW.BarBorder>? BarBorder
  {
    get => GetProperty(ref _BarBorder);
    set => SetProperty(ref _BarBorder, value);
  }
  private Border<DXW.BarBorder>? _BarBorder;


}
