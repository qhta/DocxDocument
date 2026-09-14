namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a category axis, providing additional numbering format options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat3</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.CatAxExtension))]
[DataContract]
[XmlRoot("CatAxisExtension", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(CatAxExtensionList))]
public partial class CatAxisExtension : AxisExtension<DXDC.CatAxExtension>
{
}
