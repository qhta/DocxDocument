namespace DocumentModel;
/// <summary>
/// Represents a collection of model elements that can be synchronized with an Open XML composite element and its child elements.
/// </summary>
/// <typeparam name = "ItemType">Type of the model element contained in the collection.</typeparam>
/// <typeparam name = "OpenXmlCompositeElement">Type of the Open XML composite element representing the collection.</typeparam>
/// <typeparam name = "OpenXmlItemType">Type of the Open XML element representing individual items.</typeparam>
public abstract class ModelElementCollection<ItemType, OpenXmlCompositeElement, OpenXmlItemType> :
  ModelElementCollection<ItemType, OpenXmlCompositeElement>
  where ItemType : ModelElement
  where OpenXmlCompositeElement : DX.OpenXmlCompositeElement
  where OpenXmlItemType : DX.OpenXmlElement
{
  /// <summary>
  /// Initializes a new instance of the collection with default settings.
  /// </summary>
  /// <remarks>
  /// It must be public to fulfill JsonSerialization requirements.
  /// </remarks>
  // ReSharper disable once PublicConstructorInAbstractClass
  public ModelElementCollection() { }

  /// <summary>
  /// Initializes a new instance of the ModelElementCollection class with the specified parent element.
  /// </summary>
  /// <param name = "parent">The parent ModelElement that owns this collection. Cannot be null.</param>
  /// <param name = "openXmlCollection">The Open XML composite element that represents the collection. Can be null.</param>
  protected ModelElementCollection(ModelElement parent, DX.OpenXmlCompositeElement? openXmlCollection) :
    base(parent, openXmlCollection)
  {
  }

  /// <summary>
  /// Initializes a new instance of the ModelElementCollection class with the specified collection of items.
  /// </summary>
  /// <param name="items">The collection of items to initialize the collection with.</param>
  protected ModelElementCollection(IEnumerable<ItemType> items) : base(items) { }

  /// <summary>
  /// Determines whether the specified Open XML element is of the type that this collection can accept.
  /// </summary>
  /// <param name="item">The OpenXmlElement to check.</param>
  /// <returns>True if the item is accepted; otherwise, false.</returns>
  public override bool AcceptSourceItem(DX.OpenXmlElement item) => item is OpenXmlItemType;

  /// <summary>
  /// Loads model elements from the specified Open XML composite element and populates the collection.
  /// </summary>
  /// <param name = "openXmlModeledCollection">The Open XML composite element containing child elements to load.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  protected override bool LoadDataCollection(OpenXmlCompositeElement openXmlModeledCollection, object? context)
  {
    if (IsLoaded)
      return false;
    SetIsLoading(true);
    this.Clear();
    foreach (var openXmlElement in openXmlModeledCollection.Elements<OpenXmlItemType>().Where(AcceptSourceItem))
    {
      var constructor = typeof(ItemType).GetConstructor([typeof(ModelElement<OpenXmlItemType>), typeof(OpenXmlItemType)]);
      ItemType modelObject;
      if (constructor != null)
      {
        //Debug.WriteLine($"Invoking constructor with parameters (ModelElement<{typeof(OpenXmlItemType).Name}>, {typeof(OpenXmlItemType).Name}) for type {typeof(ItemType).FullName}.");
        modelObject = (ItemType)constructor.Invoke(BindingFlags.DoNotWrapExceptions, null, [this, openXmlElement], null);
      }
      else
      {
        //Debug.WriteLine($"Constructor with parameters (ModelElement<{typeof(OpenXmlItemType).Name}>, {typeof(OpenXmlItemType).Typeface}) not found for type {typeof(ItemType).FullName}. Falling back to parameterless constructor and LoadData method.");
        modelObject = Activator.CreateInstance<ItemType>();
        if (modelObject is ILoadable loadable)
          loadable.LoadData(openXmlElement, context);
      }

      this.Add(modelObject);
    }
    SetIsLoading(false);
    return true;
  }

  /// <summary>
  /// Updates the Open XML composite element to reflect the current state of the collection.
  /// </summary>
  /// <param name = "openXmlCompositeElement">The Open XML composite element to update.</param>
  /// <param name="context">An optional context object for the update operation.</param>
  /// <returns>>true if update was performed, false otherwise.</returns>
  protected override bool TryUpdateDataCollection(OpenXmlCompositeElement openXmlCompositeElement, object? context)
  {
    bool done = false;
    SetBackstageObject(openXmlCompositeElement);
    string? contextStr = (context as NotifyCollectionChangedEventArgs)?.Action.ToString() ?? context?.ToString();
    //if (this is DMCX.SchemaLibrary)
    //  Debug.WriteLine($"Start {this}.TryUpdateDataCollection({openXmlCompositeElement.ChildElements.Count}, {contextStr})");
    if (context is NotifyCollectionChangedEventArgs args)
    {
      if (args.Action == NotifyCollectionChangedAction.Add)
      {
        var itemsAdded = 0;
        foreach (var item in args.NewItems!.Cast<ItemType>())
        {
          var itemBackstage = item.GetBackstageObject(false);
          if (itemBackstage == null)
          {
            itemBackstage = item.GetBackstageObject(true);
            if (itemBackstage != null)
              item.UpdateData(itemBackstage, context);
          }
          if (itemBackstage is OpenXmlItemType openXmlElement)
          {
            if (openXmlElement.Parent != openXmlCompositeElement)
              openXmlCompositeElement.AppendChild(openXmlElement);
            itemsAdded++;
          }
        }
        if (itemsAdded == 0)
          throw new InvalidOperationException($"No items were added to the Open XML composite element in ModelElementCollection({typeof(ItemType).Name},{typeof(OpenXmlItemType).Name},{typeof(OpenXmlCompositeElement).Name}).");
        done = itemsAdded > 0;
      }
      else if (args.Action == NotifyCollectionChangedAction.Remove)
      {
        var itemsRemoved = 0;
        foreach (var item in args.OldItems!.Cast<ItemType>())
        {
          var itemBackstage = item.GetBackstageObject(false);
          if (itemBackstage is DX.OpenXmlElement openXmlElement)
          {
            openXmlElement.Remove();
            itemsRemoved++;
          }
        }
        if (itemsRemoved == 0)
          throw new InvalidOperationException($"No items were removed from the Open XML composite element in ModelElementCollection({typeof(ItemType).Name},{typeof(OpenXmlItemType).Name},{typeof(OpenXmlCompositeElement).Name}).");
        done = itemsRemoved > 0;
      }
      else
        if (args.Action == NotifyCollectionChangedAction.Replace)
        {
          if (args.NewItems == null || args.OldItems == null)
            throw new InvalidOperationException(
              "NewItems and OldItems cannot be null for Replace action in ModelElementCollection.");

          var newItems = args.NewItems!.Cast<ItemType>().ToArray();
          var oldItems = args.OldItems!.Cast<ItemType>().ToArray();

          if (newItems.Count() != oldItems.Count())
            throw new InvalidOperationException(
              "NewItems and OldItems must have the same count for Replace action in ModelElementCollection.");
          var itemsRemoved = 0;
          var itemsAdded = 0;
          var itemsUpdated = 0;
          for (int i = 0; i < newItems.Count(); i++)
          {
            var newItem = newItems[i];
            var oldItem = oldItems[i];
            var oldOpenXmlElement = oldItem.GetBackstageObject(false) as DX.OpenXmlElement;
            var newOpenXmlElement = newItem.GetBackstageObject(true) as DX.OpenXmlElement;
            if (oldOpenXmlElement != newOpenXmlElement)
            {
              if (oldOpenXmlElement != null)
              {
                oldOpenXmlElement.Remove();
                itemsRemoved++;
              }

              if (newOpenXmlElement != null)
              {
                if (newOpenXmlElement.Parent != openXmlCompositeElement)
                  openXmlCompositeElement.AppendChild(newOpenXmlElement);
                itemsAdded++;
              }
            }
            else
            {
              if (newOpenXmlElement != null)
              {
                newItem.UpdateData(newOpenXmlElement, context);
                itemsUpdated++;
              }
            }
          }
          if (itemsRemoved == 0 && itemsAdded == 0 && itemsUpdated == 0)
            throw new InvalidOperationException($"No items were replaced from the Open XML composite element in ModelElementCollection({typeof(ItemType).Name},{typeof(OpenXmlItemType).Name},{typeof(OpenXmlCompositeElement).Name}).");

          done = true;
        }
        else
          if (args.Action == NotifyCollectionChangedAction.Move)
          {
            throw new NotSupportedException($"The Move action is not supported in ModelElementCollection({typeof(ItemType).Name},{typeof(OpenXmlItemType).Name},{typeof(OpenXmlCompositeElement).Name})");
          }
          else
            if (args.Action == NotifyCollectionChangedAction.Reset)
            {
              throw new NotSupportedException($"The Reset action is not supported in ModelElementCollection({typeof(ItemType).Name},{typeof(OpenXmlItemType).Name},{typeof(OpenXmlCompositeElement).Name})");
            }
    }
    else
    {
      var contextString = context as string;
      // For non-collection-changed updates, perform full synchronization by default.
      // Skip only explicit initialization context.
      if (!string.Equals(contextString, "Init", StringComparison.Ordinal))
      {

        var children = openXmlCompositeElement.Elements().Where(item => item is OpenXmlItemType).ToArray();
        foreach (var child in children)
        {
          child.Remove();
        }

        foreach (var item in Items.ToArray())
        {
          var openXmlElement = item.BackstageObject as DX.OpenXmlElement;
          if (openXmlElement == null)
          {
            openXmlElement = item.GetBackstageObject(true) as DX.OpenXmlElement;
            if (openXmlElement == null)
              throw new InvalidOperationException(
                $"Cannot create backstage object for item type {item.GetType().FullName} in ModelElementCollection({typeof(ItemType).Name},{typeof(OpenXmlItemType).Name},{typeof(OpenXmlCompositeElement).Name}).");
            item.UpdateData(openXmlElement, context);
          }
          else
            item.UpdateBackstageObject();
          var n = openXmlCompositeElement.Elements().Count();
          openXmlCompositeElement.AddChildElement(openXmlElement);
          var m = openXmlCompositeElement.Elements().Count();
          if (m-n!=1)
            Debug.WriteLine($"Warning: Adding {openXmlElement} to {openXmlCompositeElement} did not result in exactly one new child element. Before: {n}, After: {m}");
        }

        done = true;
      }
    }
    //if (this is DMCX.SchemaLibrary)
    //  Debug.WriteLine(
    //    $"End {this}.TryUpdateDataCollection({openXmlCompositeElement.ChildElements.Count}, {contextStr}) done={done}");
    return done;
  }

  /// <summary>
  /// Copies the elements from the specified source collection into this collection, replacing any existing elements.
  /// </summary>
  /// <param name="source"></param>
  /// <exception cref="ArgumentNullException"></exception>
  public override void CopyFrom(IEnumerable<ItemType> source)
  {
    var sourceArray = source as ItemType[] ?? source.ToArray();
    Clear();
    foreach (var item in sourceArray)
    {
      var newItem = Activator.CreateInstance<ItemType>();
      newItem.CopyFrom(item);
      Add(newItem);

    }
  }
}