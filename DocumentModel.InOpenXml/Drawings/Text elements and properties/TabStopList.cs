namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of tab stops for text layout and formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.TabStop</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.TabStopList))]
[DataContract]
[XmlRoot("TabStopList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ParagraphProperties))]
public partial class TabStopList : ModelElementCollection<TabStop, DXD.TabStopList, DXD.TabStop>
{
}
