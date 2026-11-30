namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of person elements in a WordprocessingML document.
/// This class provides access to and management of <see cref = "Person"/> objects, enabling advanced organization and tracking of user metadata for collaborative editing and revision history.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Person</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13W.People))]
[DataContract]
[XmlRoot("People", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class People : ModelElementCollection<Person, DXO13W.People, DXB.Person>
{
}
