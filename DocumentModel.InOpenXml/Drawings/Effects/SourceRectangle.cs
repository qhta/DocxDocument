namespace DocumentModel.Drawings;

/// <summary>
/// SourceRectangle is a specialized type of RelativeRectangleType that represents a rectangle used for filling purposes in drawing effects. It inherits from RelativeRectangleType and overrides the IsEmpty method to always return false, indicating that a SourceRectangle is never considered empty in this context. This class is typically used in scenarios where a fill rectangle is required, such as in stretch effects or other drawing operations that involve filling areas within shapes or elements.
/// </summary>
[OpenXmlType(typeof(DXD.SourceRectangle))]
[DataContract]
[XmlRoot("SourceRectangle", Namespace = "DocumentModel.Drawings")]
public partial class SourceRectangle: RelativeRectangleType<DXD.SourceRectangle>
{

}