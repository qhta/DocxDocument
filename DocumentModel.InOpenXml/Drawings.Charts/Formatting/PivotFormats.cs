namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Pivot chart format persistence data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.PivotFormat</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.PivotFormats))]
[DataContract]
[XmlRoot("PivotFormats", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Chart))]
public partial class PivotFormats : ModelElementCollection<PivotFormat, DXDC.PivotFormats, DXDC.PivotFormat>
{
}
