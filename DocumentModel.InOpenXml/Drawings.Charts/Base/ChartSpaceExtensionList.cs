namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the ChartSpaceExtensionList Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartSpaceExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ChartSpaceExtensionList))]
[DataContract]
[XmlRoot("ChartSpaceExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ChartSpace))]
public partial class ChartSpaceExtensionList : ModelElementCollection<ChartSpaceExtension, DXDC.ChartSpaceExtensionList, DXDC.ChartSpaceExtension>
{
}
