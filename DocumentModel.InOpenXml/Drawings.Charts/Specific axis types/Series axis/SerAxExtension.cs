namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a series axis, providing additional numbering format options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat3</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.SerAxExtension))]
[DataContract]
[XmlRoot("SerAxExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class SerAxExtension : AxisExtension<DXDC.SerAxExtension>
{
}
