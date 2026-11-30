namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents previous section properties for a section in a Wordprocessing document.
/// This class is used to store section property settings that were in place before a specific set of revisions, enabling tracking and management of historical section configurations.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DocGrid</description></item>
/// <item><description>DocumentModel.Wordprocessing.EndnoteProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.FootnoteProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.LineNumberType</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageBorders</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageMargin</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageNumberType</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageSize</description></item>
/// <item><description>DocumentModel.Wordprocessing.PaperSource</description></item>
/// <item><description>DocumentModel.Wordprocessing.PrinterSettingsReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.TextColumns</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.PreviousSectionProperties))]
[DataContract]
[XmlRoot("PreviousSectionProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(SectionPropertiesChange))]
public partial class PreviousSectionProperties : BaseSectionProperties<DXW.PreviousSectionProperties>
{
}
