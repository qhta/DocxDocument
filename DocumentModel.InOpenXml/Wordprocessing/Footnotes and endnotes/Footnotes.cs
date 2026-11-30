namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the collection of footnote elements in a WordprocessingML document.
/// This class provides access to and management of <see cref = "Footnote"/> objects, enabling advanced organization, referencing, and formatting of footnotes throughout the document.
/// </summary>
[OpenXmlType(typeof(DXW.Footnotes))]
[DataContract]
[XmlRoot("Footnotes", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class Footnotes : ElementCollection<Footnote> //, DXW.Footnotes, DXW.Footnote>
{
}