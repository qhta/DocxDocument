namespace DocumentModel;

/// <summary>
/// Represents an abstract base class for model elements that encapsulate OpenXml elements, providing a foundation for type-safe interactions and management of underlying OpenXml structures.
/// </summary>
public abstract class AbstractModelElement : ModelElement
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
