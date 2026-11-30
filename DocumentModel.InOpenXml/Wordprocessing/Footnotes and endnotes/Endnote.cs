namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the content of a single endnote within a WordprocessingML document.
/// Each endnote is represented by a single endnote element, which can contain any block-level content, enabling advanced referencing, formatting, and management of endnotes throughout the document.
/// </summary>
[DataContract]
[XmlRoot("Endnote", Namespace = "DocumentModel.Wordprocessing")]
public partial class Endnote : FootnoteEndnoteType
{
}