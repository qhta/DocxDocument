namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents entry insertion behaviors for document parts in a WordprocessingML document.
/// This class provides a property for specifying the behavior type, enabling advanced control over how document parts are inserted and managed within the document.
/// </summary>
[OpenXmlType(typeof(DXW.Behaviors))]
[DataContract]
[XmlRoot("Behaviors", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocPartProperties))]
public partial class Behaviors : ValueCollection<DocPartBehavior, DXW.Behaviors, DXW.Behavior>
{
}