namespace DocumentModel.Drawings;

/// <summary>
/// TileRectangle is a specialized type of RelativeRectangleType that represents a rectangle used for filling purposes in drawing effects. It inherits from RelativeRectangleType and overrides the IsEmpty method to always return false, indicating that a TileRectangle is never considered empty in this context. This class is typically used in scenarios where a fill rectangle is required, such as in stretch effects or other drawing operations that involve filling areas within shapes or elements.
/// </summary>
[OpenXmlType(typeof(DXD.TileRectangle))]
[DataContract]
[XmlRoot("TileRectangle", Namespace = "DocumentModel.Drawings")]
public partial class TileRectangle: RelativeRectangleType<DXD.TileRectangle>
{
  /// <summary>
  ///  Indicates whether the rectangle is empty. In this implementation, it always returns false, as TileRectangle is also used as a boolean flag to indicate the presence of a fill rectangle, and an empty rectangle is not considered valid in this context.
  /// </summary>
  /// <returns></returns>
  public override bool IsEmpty() => false;
}