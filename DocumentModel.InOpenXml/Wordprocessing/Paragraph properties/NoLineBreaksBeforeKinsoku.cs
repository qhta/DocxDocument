namespace DocumentModel.Wordprocessing;

/// <summary>
///   Represents a custom set of characters that cannot begin a line in a WordprocessingML document.
///   This class provides properties for specifying the language and the set of restricted characters, enabling advanced control over line breaking and kinsoku shori rules for East Asian and other scripts.
/// </summary>
[OpenXmlType(typeof(DXW.NoLineBreaksBeforeKinsoku))]
[DataContract]
[XmlRoot("NoLineBreaksBeforeKinsoku", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
public partial class NoLineBreaksBeforeKinsoku: ModelElement<DXW.NoLineBreaksBeforeKinsoku>
{
  /// <summary>
  ///   Languages code for which the kinsoku rule applies, specifying the script or locale.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.NoLineBreaksBeforeKinsoku.Language))]
  public string? Language
  {
    get => GetProperty(ref _Language, GetBackstageObject()?.Language);
    set => SetProperty(ref _Language, value);
  }
  private string? _Language;

  /// <summary>
  ///   Set of characters that cannot begin a line, specified as a string of restricted characters.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.NoLineBreaksBeforeKinsoku.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}