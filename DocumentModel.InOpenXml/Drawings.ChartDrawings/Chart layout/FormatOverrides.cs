namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents a collection of format overrides that customize specific formatting aspects of chart elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.FormatOverride</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.FormatOverrides))]
[DataContract]
[XmlRoot("FormatOverrides", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ChartSpace))]
public partial class FormatOverrides : ModelElementCollection<FormatOverride, DXO16DCD.FormatOverrides, DXO16DCD.FormatOverride>
{
}
