namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the ValAxExtensionList Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ValAxExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ValAxExtensionList))]
[DataContract]
[XmlRoot("ValAxExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ValueAxis))]
public partial class ValAxExtensionList : ModelElementCollection<ValAxExtension>
{
}
