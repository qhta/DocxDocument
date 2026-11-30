namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents the multi-level numbering type for lists in a WordprocessingML document, defining how list levels are structured and formatted.
/// </summary>
[OpenXmlType(typeof(DXW.MultiLevelType))]
[DataContract]
[XmlRoot("MultiLevelType", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(AbstractNumbering))]
public partial class MultiLevelType : ModelElement<DXW.MultiLevelType>
{
}