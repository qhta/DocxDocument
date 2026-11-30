namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the PtExtensionList Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.PtExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.PtExtensionList))]
[DataContract]
[XmlRoot("PtExtensionList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(Point))]
public partial class PtExtensionList : ModelElementCollection<PtExtension, DXDD.PtExtensionList, DXD.PtExtension>
{
}
