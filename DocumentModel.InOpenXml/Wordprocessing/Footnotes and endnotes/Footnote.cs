namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the content of a single footnote within a WordprocessingML document.
/// Each footnote is represented by a single footnote element, which can contain any block-level content, enabling advanced referencing, formatting, and management of footnotes throughout the document.
/// </summary>
[DataContract]
[XmlRoot("Footnote", Namespace = "DocumentModel.Wordprocessing")]
public partial class Footnote : FootnoteEndnoteType
{
}