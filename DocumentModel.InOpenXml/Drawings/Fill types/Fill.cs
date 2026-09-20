namespace DocumentModel.Drawings;

/// <summary>
///  Represents an abstract non-generic fill formatting element in DrawingML.
/// </summary>
public abstract class Fill : ModelElement
{
  /// <summary>
  ///  Gets the specific OpenXml element type associated with this fill formatting instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  protected abstract Type OpenXmlElementType { get; }

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override DX.OpenXmlElement? GetBackstageObject([CallerMemberName] string context = "")
  {
    var openXmlElement = base.GetBackstageObject(context) as DX.OpenXmlElement;
    if (openXmlElement == null)
    {
      var modelItemType = this.GetType();
      var openXmlItemType = OpenXmlElementType;
      if (openXmlItemType.IsAbstract)
        return null;
      openXmlElement = Activator.CreateInstance(openXmlItemType) as DX.OpenXmlElement;
      base.SetBackstageObject(openXmlElement);
    }
    return openXmlElement;
  }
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
  protected override Type OpenXmlElementType => typeof(T);


  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override T? GetBackstageObject([CallerMemberName] string context = "")
  {
    var openXmlElement = base.GetBackstageObject(context) as T;
    if (openXmlElement == null)
    {
      var modelItemType = this.GetType();
      var openXmlItemType = OpenXmlElementType;
      if (openXmlItemType.IsAbstract)
        return null;
      openXmlElement = Activator.CreateInstance(openXmlItemType) as T;
      base.SetBackstageObject(openXmlElement);
    }
    return openXmlElement;
  }
}