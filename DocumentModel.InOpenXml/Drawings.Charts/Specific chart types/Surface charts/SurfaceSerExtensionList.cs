namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of surface chart series extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.Surface3DChartExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Surface3DChartExtensionList))]
[DataContract]
[XmlRoot("SurfaceSerExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Surface3DChart))]
public partial class SurfaceSerExtensionList : ModelElementCollection<SurfaceSerExtension, DXDC.Surface3DChartExtensionList, DXDC.Surface3DChartExtension>
{
}
