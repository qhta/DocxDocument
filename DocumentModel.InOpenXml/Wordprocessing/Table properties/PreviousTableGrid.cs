namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the previous table grid configuration for a table in a Wordprocessing document.
/// This class is used to store grid definitions that were in place before a specific set of revisions, enabling tracking and management of historical table layouts.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.GridColumn</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.PreviousTableGrid))]
[DataContract]
[XmlRoot("PreviousTableGrid", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(TableGridChange))]
public partial class PreviousTableGrid : BaseTableGrid<DXW.PreviousTableGrid>
{
}
