namespace DocumentModel;

[DirectAccess]
[ContentProperty(nameof(Items))]
public abstract class ModelElementWithItems<OpenXmlType> : ModelElement<OpenXmlType> where OpenXmlType : DX.OpenXmlCompositeElement
{

  /// <summary>
  ///  Collection of Content items, which can include various mathematical elements.
  /// </summary>
  public ContentItemsCollection Items => _Items ??= new ContentItemsCollection(this, GetBackstageElement());

  private ContentItemsCollection? _Items;


  /// <summary>
  /// Adds a new ModelElement to the paragraph's items collection.
  /// </summary>
  /// <param name="element">The ModelElement to add to the paragraph's items collection.</param>
  public void Add(ModelElement element)
  {
    Items.AddModelElement(element);
  }
}