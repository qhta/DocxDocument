namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of band formats for a surface chart.
///   Each band format defines the visual appearance of a specific range or band in the chart.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.BandFormat</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.BandFormats))]
[DataContract]
[XmlRoot("BandFormats", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Surface3DChart))]
[ChildOf(typeof(SurfaceChart))]
public partial class BandFormats : ModelElementCollection<BandFormat, DXDC.BandFormats, DXDC.BandFormat>
{
}
