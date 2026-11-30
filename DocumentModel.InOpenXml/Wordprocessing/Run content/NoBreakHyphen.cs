namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a hyphen character in a text run in WordprocessingML documents.
/// This class provides two complementary ways to specify the hyphen: by an enum-typed value or by a visual text string, enabling advanced control over hyphenation and character encoding in document content.
/// </summary>
[OpenXmlType(typeof(DXW.NoBreakHyphen))]
[DataContract]
[XmlRoot("NoBreakHyphen", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public partial class NoBreakHyphen : ModelElement<DXW.NoBreakHyphen>, IChildItem<Run>
{
}