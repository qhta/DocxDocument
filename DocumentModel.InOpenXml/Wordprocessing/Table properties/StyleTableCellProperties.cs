namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents style table cell properties for a table cell in a Wordprocessing document.
/// This class provides common formatting options for table cells, such as shading, text wrapping, margins, and vertical alignment, used in table styles.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableCellMargin</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.StyleTableCellProperties))]
[DataContract]
[XmlRoot("StyleTableCellProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Style))]
[ChildOf(typeof(StyleDefinitions))]
public partial class StyleTableCellProperties : BaseTableCellProperties<DXW.StyleTableProperties>
{
}
