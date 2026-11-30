namespace DocumentModel.Drawings;
/// <summary>
/// Represents a collection of DrawingML-specific extensions that enable future compatibility and enhanced
/// visual features for graphics, charts, diagrams, and other drawing objects in Office Open XML documents.
/// This specialized extension list focuses on extending Office Art (DrawingML) capabilities while maintaining
/// backward compatibility with older Office versions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Extension</description></item>
/// <item><description>DocumentModel.Drawings.OfficeArtExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.OfficeArtExtensionList))]
[DataContract]
[XmlRoot("OfficeArtExtensionList", Namespace = "DocumentModel")]
[ChildOf(typeof(DMDO.GroupShape))]
[ChildOf(typeof(DMDO.GroupShapeType))]
[ChildOf(typeof(DMDO.Shape))]
[ChildOf(typeof(DMDO.ShapeTree))]
public partial class OfficeArtExtensionList : ModelElementCollection<Extension, DXOD.OfficeArtExtensionList, DXD.Extension>
{
}
