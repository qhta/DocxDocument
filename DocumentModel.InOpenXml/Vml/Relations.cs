namespace DocumentModel.Vml;
/// <summary>
/// It is a collection of Relation elements.
/// </summary>
[DataContract]
[XmlRoot("Relations", Namespace = "DocumentModel.Vml")]
public partial class Relations : ElementCollection<Relation>
{
}