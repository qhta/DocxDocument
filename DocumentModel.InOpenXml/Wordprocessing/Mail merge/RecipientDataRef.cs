namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a mail merge recipient data reference in a WordprocessingML document, linking to the external data file that contains recipient information for mail merge operations.
/// </summary>
[OpenXmlType(typeof(DXW.RecipientDataReference))]
[DataContract]
[XmlRoot("RecipientDataRef", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DataSourceObject))]
public partial class RecipientDataRef : RelationshipType<DXW.RecipientDataReference>
{
}