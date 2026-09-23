namespace DocumentModel.Drawings.Office;
/// <summary>
/// Specific DXOD.Transform2D mapping type.
/// </summary>
[OpenXmlType(typeof(DXOD.Transform2D))]
[DataContract]
[XmlRoot("Transform2D", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(Shape))]
public partial class Transform2D : DMD.Transform2D<DXOD.Transform2D>
{

}