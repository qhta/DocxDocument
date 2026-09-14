namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a date axis, providing additional numbering format options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat3</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DateAxExtension))]
[DataContract]
[XmlRoot("DateAxExtension", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DateAxExtensionList))]
public partial class DateAxExtension : AxisExtension<DXDC.DateAxExtension>
{
}
