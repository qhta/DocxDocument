namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a mail merge data source reference in a WordprocessingML document, linking to the external data file used for mail merge operations.
/// </summary>
[OpenXmlType(typeof(DXW.SourceReference))]
[DataContract]
[XmlRoot("SourceReference", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DataSourceObject))]
public partial class SourceReference : RelationshipType<DXW.SourceReference>
{
}