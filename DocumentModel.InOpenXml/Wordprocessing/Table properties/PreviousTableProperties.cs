namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies a previous set of table properties, the modifications to which are attributed to a revision by a particular author at a particular time.
/// This class contains the table property settings that were previously in place before a specific set of revisions by one author. These properties affect the appearance of all rows and cells within the parent table, but can be overridden by individual table-level exception, row, and cell level properties as defined by each property.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableBorders</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableLayout</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableLook</description></item>
/// <item><description>DocumentModel.Wordprocessing.TablePositionProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.PreviousTableProperties))]
[DataContract]
[XmlRoot("PreviousTableProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(TablePropertiesChange))]
public partial class PreviousTableProperties : ExtBaseTableProperties<DXW.PreviousTableProperties>
{
}
