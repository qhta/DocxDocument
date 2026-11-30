namespace DocumentModel.Drawings;
/// <summary>
/// Represents a collection of foreground marks, which indicate areas to retain during background removal processing.
/// </summary>
[OpenXmlElementCollection(typeof(DXO10D.ForegroundMark))]
[DataContract]
[XmlRoot("ForegroundMarks", Namespace = "DocumentModel.Drawings")]
public partial class ForegroundMarks : ElementCollection<ForegroundMark>
{
}