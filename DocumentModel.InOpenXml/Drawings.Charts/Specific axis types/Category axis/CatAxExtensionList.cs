namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of category axis extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CatAxisExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.CatAxExtensionList))]
[DataContract]
[XmlRoot("CatAxExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
public class CatAxExtensionList : ModelElementCollection<CatAxisExtension>
{
}
