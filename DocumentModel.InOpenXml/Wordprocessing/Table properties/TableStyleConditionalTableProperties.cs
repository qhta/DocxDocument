namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents table style conditional formatting properties for a table in a Wordprocessing document.
/// This class provides common formatting options for tables, such as alignment, indentation, cell margins, cell spacing, borders, and shading, used in table styles for conditional formatting scenarios.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableBorders</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.TableStyleConditionalFormattingTableProperties))]
[DataContract]
[XmlRoot("TableStyleConditionalTableProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(TableStyleProperties))]
public partial class TableStyleConditionalTableProperties : BaseTableProperties<DXW.TableStyleConditionalFormattingTableProperties>
{
}
