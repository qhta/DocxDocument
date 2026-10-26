namespace DocumentModel.Drawings;

/// <summary>
///  Represents an abstract non-generic fill formatting element in DrawingML.
/// </summary>
public abstract class Fill : ModelElement
{
}

/// <summary>
/// Generic fill formatting element in DrawingML, providing type-safe access to the underlying OpenXml element of type T.
/// </summary>
/// <typeparam name="T">The type of the underlying OpenXml element.</typeparam>
public class Fill<T> : Fill where T : DX.OpenXmlElement
{
  /// <summary>
  /// Gets the specific OpenXml element type associated with this fill formatting instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  public override Type BackstageObjectType => typeof(T);


}