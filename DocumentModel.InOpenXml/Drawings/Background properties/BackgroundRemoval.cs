namespace DocumentModel.Drawings;

/// <summary>
/// Represents background removal properties, including marquee boundaries and collections of foreground and background marks for image processing.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BackgroundMark</description></item>
/// <item><description>DocumentModel.Drawings.ForegroundMark</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10D.BackgroundRemoval))]
[DataContract]
[XmlRoot("BackgroundRemoval", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class BackgroundRemoval: ModelElement<DXO10D.BackgroundRemoval>
{
  /// <summary>
  /// Gets or sets the top boundary of the marquee used for background removal.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BackgroundRemoval.MarqueeTop))]
  public Int32? MarqueeTop
  {
    get => GetProperty<int>(ref _MarqueeTop, GetBackstageObject()?.MarqueeTop);
    set => SetProperty(ref _MarqueeTop, value);
  }
  private Int32? _MarqueeTop;

  /// <summary>
  /// Gets or sets the bottom boundary of the marquee used for background removal.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BackgroundRemoval.MarqueeBottom))]
  public Int32? MarqueeBottom
  {
    get => GetProperty<int>(ref _MarqueeBottom, GetBackstageObject()?.MarqueeBottom);
    set => SetProperty(ref _MarqueeBottom, value);
  }
  private Int32? _MarqueeBottom;

  /// <summary>
  /// Gets or sets the left boundary of the marquee used for background removal.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BackgroundRemoval.MarqueeLeft))]
  public Int32? MarqueeLeft
  {
    get => GetProperty<int>(ref _MarqueeLeft, GetBackstageObject()?.MarqueeLeft);
    set => SetProperty(ref _MarqueeLeft, value);
  }
  private Int32? _MarqueeLeft;

  /// <summary>
  /// Gets or sets the right boundary of the marquee used for background removal.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BackgroundRemoval.MarqueeRight))]
  public Int32? MarqueeRight
  {
    get => GetProperty<int>(ref _MarqueeRight, GetBackstageObject()?.MarqueeRight);
    set => SetProperty(ref _MarqueeRight, value);
  }
  private Int32? _MarqueeRight;

  /// <summary>
  /// Gets or sets the collection of foreground marks, which indicate areas to retain during background removal.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXO10D.ForegroundMark))]
  public ForegroundMarks? ForegroundMarks
  {
    get => _ForegroundMarks;
    set => SetProperty(ref _ForegroundMarks, value);
  }
  private ForegroundMarks? _ForegroundMarks;

  /// <summary>
  /// Gets or sets the collection of background marks, which indicate areas to remove during background removal.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXO10D.BackgroundMark))]
  public BackgroundMarks? BackgroundMarks
  {
    get => _BackgroundMarks;
    set => SetProperty(ref _BackgroundMarks, value);
  }
  private BackgroundMarks? _BackgroundMarks;
}
