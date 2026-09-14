namespace DocumentModel.Vml;
/// <summary>
///   Defines the ShapeHandles Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.ShapeHandle</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXV.ShapeHandles))]
[DataContract]
[XmlRoot("ShapeHandles", Namespace = "DocumentModel.Vml")]
public class ShapeHandles : ModelElementCollection<ShapeHandle, DXV.ShapeHandles, DXV.ShapeHandle>
{
}
