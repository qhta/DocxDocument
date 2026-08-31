namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a custom tab stop in a paragraph for WordprocessingML documents.
/// This class extends <see cref = "CollectionItem"/> and provides properties for tab stop type, leader character, and position, enabling advanced control over tab alignment and formatting within paragraphs.
/// </summary>
[OpenXmlType(typeof(DXW.TabStop))]
[DataContract]
[XmlRoot("TabStop", Namespace = "DocumentModel.Wordprocessing")]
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
    get => _type ??= (TabStopType?)GetProperty<TabStopType?>(GetBackstageElement()?.Val);
    set => UpdateField(ref _type, value, nameof(Type));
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
    get => _Position ??= (Twips?)GetProperty<Twips?>(GetBackstageElement()?.Position);
    set => UpdateField(ref _Position, value, nameof(Position));
  }

  private Twips? _Position;

  /// <summary>
  /// Leader character for the tab stop, specifying the character used to fill the space advanced by the tab (e.g., dots, dashes, underline).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TabStop.Leader))]
  public TabStopLeader? Leader
  {
    get => _Leader ??= (TabStopLeader?)GetProperty<TabStopLeader?>(GetBackstageElement()?.Leader);
    set => UpdateField(ref _Leader, value, nameof(Leader));
  }

  private TabStopLeader? _Leader;
}