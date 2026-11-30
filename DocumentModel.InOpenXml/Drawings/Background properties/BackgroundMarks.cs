namespace DocumentModel.Drawings;
/// <summary>
/// Represents a collection of background marks, which indicate areas to remove during background removal processing.
/// </summary>
[OpenXmlElementCollection(typeof(DXO10D.BackgroundMark))]
[DataContract]
[XmlRoot("BackgroundMarks", Namespace = "DocumentModel.Drawings")]
public partial class BackgroundMarks : ElementCollection<BackgroundMark>
{
}