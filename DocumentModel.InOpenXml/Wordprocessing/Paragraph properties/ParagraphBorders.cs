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
  public Border? TopBorder
  {
    get => GetProperty<Border>(ref _TopBorder, GetBackstageObject(nameof(TopBorder))?.TopBorder);
    set => SetProperty(ref _TopBorder, value);
  }
  private Border? _TopBorder;

  /// <summary>
  /// Left border of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.LeftBorder))]
  public Border? LeftBorder
  {
    get => GetProperty<Border>(ref _LeftBorder, GetBackstageObject(nameof(LeftBorder))?.LeftBorder);
    set => SetProperty(ref _LeftBorder, value);
  }
  private Border? _LeftBorder;

  /// <summary>
  /// Border between identical paragraphs, specifying the bottom border of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.BottomBorder))]
  public Border? BottomBorder
  {
    get => GetProperty<Border>(ref _BottomBorder, GetBackstageObject(nameof(BottomBorder))?.BottomBorder);
    set => SetProperty(ref _BottomBorder, value);
  }
  private Border? _BottomBorder;

  /// <summary>
  /// Right border of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.RightBorder))]
  public Border? RightBorder
  {
    get => GetProperty<Border>(ref _RightBorder, GetBackstageObject(nameof(RightBorder))?.RightBorder);
    set => SetProperty(ref _RightBorder, value);
  }
  private Border? _RightBorder;

  /// <summary>
  /// Border between identical paragraphs, used to visually separate consecutive paragraphs with the same formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.BetweenBorder))]
  public Border? BetweenBorder
  {
    get => GetProperty<Border>(ref _BetweenBorder, GetBackstageObject(nameof(BetweenBorder))?.BetweenBorder);
    set => SetProperty(ref _BetweenBorder, value);
  }
  private Border? _BetweenBorder;

  /// <summary>
  /// Border between facing pages, specifying a vertical bar border for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphBorders.BarBorder))]
  public Border? BarBorder
  {
    get => GetProperty<Border>(ref _BarBorder, GetBackstageObject(nameof(BarBorder))?.BarBorder);
    set => SetProperty(ref _BarBorder, value);
  }
  private Border? _BarBorder;

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override DXW.ParagraphBorders? GetBackstageObject([CallerMemberName] string context = "")
  {
    return base.GetBackstageObject(context) as DXW.ParagraphBorders;
  }
}