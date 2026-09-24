namespace DocumentModel.Wordprocessing;
/// <summary>
/// Common type for footnote and endnote elements in a WordprocessingML document.
/// This class extends <see cref = "IStory"/> and provides properties for the note type and unique identifier, enabling advanced management, referencing, and formatting of footnotes and endnotes throughout the document.
/// </summary>
[DataContract]
[XmlRoot("FootnoteEndnoteType", Namespace = "DocumentModel.Wordprocessing")]
public partial class FootnoteEndnoteType : Story<DXW.FootnoteEndnoteType>
{
  /// <summary>
  /// Type of the note, specifying whether it is a footnote or endnote.
  /// </summary>
  public FootnoteEndnote? Type
  {
    get => GetProperty(ref _Type);
    set => SetProperty(ref _Type, value);
  }
  private FootnoteEndnote? _Type;
  /// <summary>
  /// Unique identifier for the footnote or endnote.
  /// </summary>
  public Int64? Id
  {
    get => GetProperty(ref _Id);
    set => SetProperty(ref _Id, value);
  }
  private Int64? _Id;
}