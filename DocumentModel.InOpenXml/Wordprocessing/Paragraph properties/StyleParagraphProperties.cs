namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the set of paragraph properties that are applied to a paragraph through a style definition in a WordprocessingML document.
/// This class extends <see cref = "ParagraphProperties"/> and is used to specify formatting, layout, and other paragraph-level settings that are inherited from styles, enabling consistent and reusable paragraph formatting across the document.
/// </summary>
[DataContract]
[XmlRoot("StyleParagraphProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class StyleParagraphProperties : ParagraphProperties
{
}