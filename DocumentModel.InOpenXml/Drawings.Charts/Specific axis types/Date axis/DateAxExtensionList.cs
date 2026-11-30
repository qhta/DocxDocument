namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of date axis extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DateAxExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DateAxExtensionList))]
[DataContract]
[XmlRoot("DateAxExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DateAxis))]
public partial class DateAxExtensionList : ModelElementCollection<DateAxExtension>
{
}
