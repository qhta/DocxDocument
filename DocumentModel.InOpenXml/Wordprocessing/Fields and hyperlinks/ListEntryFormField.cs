namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a single entry in a drop-down list form field in a WordprocessingML document.
/// This class extends <see cref = "CollectionItem"/> and is used to define an option that can be selected by the user in interactive forms, enabling advanced configuration and management of drop-down list options within documents.
/// </summary>
[OpenXmlElementCollection(typeof(DXW.ListEntryFormField))]
[DataContract]
[XmlRoot("ListEntryFormField", Namespace = "DocumentModel.Wordprocessing")]
public partial class ListEntryFormField : ElementCollection<ListEntryFormField>
{
}