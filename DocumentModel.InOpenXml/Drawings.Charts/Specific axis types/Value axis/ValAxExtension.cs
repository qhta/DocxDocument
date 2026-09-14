namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a value axis, providing additional numbering format options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat3</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ValAxExtension))]
[DataContract]
[XmlRoot("ValAxExtension", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ValAxExtensionList))]
public partial class ValAxExtension : AxisExtension<DXDC.ValAxExtension>
{
}
