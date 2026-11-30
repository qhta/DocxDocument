namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents style conditional table formatting properties for a Wordprocessing document.
/// This class provides access to and management of <see cref = "TableStyleProperties"/> elements, enabling advanced conditional formatting and styling for tables based on style rules.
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
[XmlRoot("TableStyleConditionalProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(TableStyleProperties))]
public partial class TableStyleConditionalProperties : ModelElementCollection<TableStyleProperties, DXW.TableStyleConditionalFormattingTableProperties, DX.OpenXmlElement>
{
}
