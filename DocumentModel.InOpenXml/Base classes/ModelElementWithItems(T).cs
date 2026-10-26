namespace DocumentModel;

/// <summary>
/// Abstract base class for model elements that can contain a collection of items, such as mathematical elements, within a document model.
/// </summary>
/// <typeparam name="OpenXmlType"></typeparam>
[DirectAccess]
[ContentProperty(nameof(Items))]
public abstract class ModelElementWithItems<OpenXmlType> : ModelElement<OpenXmlType> where OpenXmlType : DX.OpenXmlCompositeElement
{

  /// <summary>
  ///  Collection of Content items, which can include various mathematical elements.
  /// </summary>
  public ContentItemsCollection Items => _Items ??= new ContentItemsCollection(this, GetBackstageObject(true));
  /// <summary>
  /// Backing field for the Items property, representing the collection of content items within the model element.
  /// </summary>
  protected ContentItemsCollection? _Items;

  /// <summary>
  /// Adds a new ModelElement to the paragraph's items collection.
  /// </summary>
  /// <param name="element">The ModelElement to add to the paragraph's items collection.</param>
  public void Add(ModelElement element)
  {
    Items.AddModelElement(element);
  }
}