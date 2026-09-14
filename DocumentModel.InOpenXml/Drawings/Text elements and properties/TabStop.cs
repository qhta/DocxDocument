namespace DocumentModel.Drawings;

/// <summary>
///   Represents a tab stop in text, including its position and alignment.
/// </summary>
[OpenXmlType(typeof(DXD.TabStop))]
[DataContract]
[XmlRoot("TabStop", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(TabStopList))]
public partial class TabStop: ModelElement<DXD.TabStop>
{
  /// <summary>
  ///   Position of the tab stop.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TabStop.Position))]
  public EMU? Position
  {
    get => GetProperty<EMU>(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private EMU? _Position;

  /// <summary>
  ///   Alignment type for the tab stop.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TabStop.Alignment))]
  public TextTabAlignment? Alignment
  {
    get => GetProperty<TextTabAlignment>(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private TextTabAlignment? _Alignment;
}