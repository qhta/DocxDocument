namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a level in a multi-level string cache, containing string points.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.StringPoint</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Level))]
[DataContract]
[XmlRoot("Level", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(MultiLevelStringCache))]
public partial class Level : ModelElementCollection<StringPoint, DXDC.Level, DXDC.StringPoint>
{
}
