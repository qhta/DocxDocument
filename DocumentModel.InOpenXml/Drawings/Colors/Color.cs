namespace DocumentModel.Drawings;


/// <summary>
///  Represents an abstract non-generic color element in DrawingML.
/// </summary>
[DirectAccess(false)]
public abstract class Color: ModelElement
{

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override DX.OpenXmlElement? GetBackstageObject(bool createIfNotExists, [CallerMemberName] string context = "")
  {
    return base.GetBackstageObject(createIfNotExists, context) as DX.OpenXmlElement;
  }
}

/// <summary>
/// Generic color element in DrawingML, providing type-safe access to the underlying OpenXml element of type T.
/// </summary>
/// <typeparam name="T">The type of the underlying OpenXml element.</typeparam>
[DirectAccess(false)]
public class Color<T>: Color where T: DX.OpenXmlElement
{
  /// <summary>
  /// Gets the specific OpenXml element type associated with this color instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  public override Type BackstageObjectType => typeof(T);
  
  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override T? GetBackstageObject(bool createIfNotExists, [CallerMemberName] string context = "")
  {
    return base.GetBackstageObject(createIfNotExists, context) as T;
  }
}