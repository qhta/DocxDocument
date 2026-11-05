namespace DocumentModel.Drawings;

/// <summary>
///  Represents an abstract non-generic geometry defining element in DrawingML.
/// </summary>
[KnownType(typeof(CustomGeometry))]
[KnownType(typeof(PresetGeometry))]
public abstract class Geometry : ModelElement
{
}

/// <summary>
/// Generic geometry defining element in DrawingML, providing type-safe access to the underlying OpenXml element of type T.
/// </summary>
/// <typeparam name="T">The type of the underlying OpenXml element.</typeparam>
public class Geometry<T> : Geometry where T : DX.OpenXmlElement
{
  /// <summary>
  /// Gets the specific OpenXml element type associated with this fill formatting instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  public override Type BackstageObjectType => typeof(T);


}