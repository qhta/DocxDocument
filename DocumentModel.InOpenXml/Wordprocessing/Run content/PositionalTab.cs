namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents an absolute position tab character in a text run in WordprocessingML documents.
/// An absolute position tab advances the position on the current line of text to a specified alignment and base, regardless of custom tab stops or default tab stop width. If the alignment location cannot be found on the current line, the tab advances to that location on the next available line.
/// </summary>
[OpenXmlType(typeof(DXW.PositionalTab))]
[DataContract]
[XmlRoot("PositionalTab", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public partial class PositionalTab: ModelElement<DXW.PositionalTab>, IChildItem<Run>
{
  /// <summary>
  /// Alignment for the positional tab stop, specifying how the tab aligns relative to the target position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PositionalTab.Alignment))]
  public AbsolutePositionTabAlignment? Alignment
  {
    get => GetProperty<AbsolutePositionTabAlignment>(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private AbsolutePositionTabAlignment? _Alignment;

  /// <summary>
  /// Base for the positional tab stop, specifying the reference point for tab alignment (e.g., margin, indent).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PositionalTab.RelativeTo))]
  public AbsolutePositionTabPositioningBase? RelativeTo
  {
    get => GetProperty<AbsolutePositionTabPositioningBase>(ref _RelativeTo, GetBackstageObject()?.RelativeTo);
    set => SetProperty(ref _RelativeTo, value);
  }
  private AbsolutePositionTabPositioningBase? _RelativeTo;

  /// <summary>
  /// Leader character for the tab, specifying the character used to fill the space advanced by the tab.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PositionalTab.Leader))]
  public AbsolutePositionTabLeaderChar? Leader
  {
    get => GetProperty<AbsolutePositionTabLeaderChar>(ref _Leader, GetBackstageObject()?.Leader);
    set => SetProperty(ref _Leader, value);
  }
  private AbsolutePositionTabLeaderChar? _Leader;
}