namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a break element placed at the current location in the run content of a WordprocessingML document.
/// A break is a special character used to override normal line breaking, with behavior determined by its type and clear attribute values. This enables advanced control over text flow, line, and page breaks within document content.
/// </summary>
[OpenXmlType(typeof(DXW.Break))]
[DataContract]
[XmlRoot("Break", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public partial class Break: ModelElement<DXW.Break>, IChildItem<Run>
{
  /// <summary>
  /// Type of break to insert, specifying the kind of break (e.g., line, page, column, text wrapping).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Break.Type))]
  public BreakType? Type
  {
    get => GetProperty<BreakType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private BreakType? _Type;

  /// <summary>
  /// Restart location for text wrapping break, specifying where text should resume after the break (e.g., left, right, all).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Break.Clear))]
  public BreakTextRestartLocation? Clear
  {
    get => GetProperty<BreakTextRestartLocation>(ref _Clear, GetBackstageObject()?.Clear);
    set => SetProperty(ref _Clear, value);
  }
  private BreakTextRestartLocation? _Clear;
}