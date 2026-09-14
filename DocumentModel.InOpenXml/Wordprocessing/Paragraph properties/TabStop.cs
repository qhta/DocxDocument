namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a custom tab stop in a paragraph for WordprocessingML documents.
/// This class extends <see cref = "CollectionItem"/> and provides properties for tab stop type, leader character, and position, enabling advanced control over tab alignment and formatting within paragraphs.
/// </summary>
[OpenXmlType(typeof(DXW.TabStop))]
[DataContract]
[XmlRoot("TabStop", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Tabs))]
public partial class TabStop: ModelElement<DXW.TabStop>
{
  /// <summary>
  /// Type of the tab stop, specifying the alignment (e.g., left, center, right, decimal, bar).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TabStop.Val))]
  [Required]
  public TabStopType? Type
  {
    get => GetProperty<TabStopType>(ref _type, GetBackstageObject()?.Val);
    set => SetProperty(ref _type, value);
  }
  private TabStopType? _type;

  /// <summary>
  /// Position of the tab stop, specified in twentieths of a point from the paragraph's left margin.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TabStop.Position))]
  [Required]
  public Twips? Position
  {
    get => GetProperty<Twips>(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private Twips? _Position;

  /// <summary>
  /// Leader character for the tab stop, specifying the character used to fill the space advanced by the tab (e.g., dots, dashes, underline).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TabStop.Leader))]
  public TabStopLeader? Leader
  {
    get => GetProperty<TabStopLeader>(ref _Leader, GetBackstageObject()?.Leader);
    set => SetProperty(ref _Leader, value);
  }
  private TabStopLeader? _Leader;
}