using DocumentModel;

//using Microsoft.Office.Interop.Word;

namespace DocumentModel;
/// <summary>
///   Represents a collection of model elements associated with an OpenXml element, providing synchronization between the document model and OpenXml representation.
///   Supports initialization from an existing collection and advanced collection management for WordprocessingML or other OpenXml-based elements.
/// </summary>
/// <typeparam name = "ItemType">Specifies the type of model elements contained in the collection.</typeparam>
[LazyLoad]
public abstract partial class ModelElementCollection<ItemType> : ElementCollection<ItemType>

  where ItemType : ModelElement
{

  /// <summary>
  ///   Initializes a new instance of the <see cref = "ModelElementCollection{ItemType}"/> class.
  /// </summary>
  protected ModelElementCollection(): base()
  {
  }

  /// <summary>
  /// Initializes a new instance of the ModelElementCollection class with the specified parent element and OpenXml
  /// composite element as the data source.
  /// </summary>
  /// <param name="parent">The parent ModelElement that will own this collection. Cannot be null.</param>
  /// <param name="openXmlElement">The OpenXmlCompositeElement that serves as the data source for the collection. Can be null.</param>
  protected ModelElementCollection(ModelElement parent, DX.OpenXmlElement? openXmlElement) : base(parent)
  {
    SetBackstageObject(openXmlElement);
  }

  /// <summary>
  ///   Initializes a new instance of the <see cref = "ModelElementCollection{ItemType}"/> class that contains elements copied from the specified collection.
  /// </summary>
  /// <param name = "items">The collection of items to copy into the new collection. Cannot be null.</param>
  protected ModelElementCollection(IEnumerable<ItemType> items) : base(items)
  {
  }

  /// <summary>
  /// Overriden accessor for the Items collection that ensures lazy loading is attempted before returning the collection.
  /// </summary>
  protected override ObservableCollection<ItemType> Items
  {
    get
    {
      if (IsLazyLoadEnabled)
        TryLazyLoad();
      return base.Items;
    }
  }

  /// <summary>
  /// Returns the number of items in the collection.
  /// </summary>
  public override int Count
  {
    get
    {
      if (HasDirectAccess)
      {
         if (SourceCollection!=null)
           return GetSourceElements().Count(AcceptSourceItem);
      }
      else
      if (IsLazyLoadEnabled)
        TryLazyLoad();
      
      return Items.Count;
    }
  }

  /// <summary>
  /// Checks if the collection is empty.
  /// A collection is considered empty if all its properties are null or empty
  /// (as determined by the base implementation of IsEmpty())
  /// and it contains no items or if all items in the collection are themselves empty
  /// (i.e., they implement IEmptyCheckable and return true for IsEmpty()).
  /// </summary>
  /// <returns></returns>
  public override bool IsEmpty()
  {
    if (HasDirectAccess)
      return !GetSourceElements().Any(AcceptSourceItem);

    if (IsLazyLoadEnabled)
      TryLazyLoad();

    return !Items.Any();
  }

  /// <summary>
  /// Returns or assigns the item at the specified index.
  /// </summary>
  /// <param name = "index">The zero-based index.</param>
  public override ItemType this[int index]
  {
    get
    {
      if (HasDirectAccess)
        throw new InvalidOperationException("Cannot access item by integer index when HasDirectAccess is true.");

      if (IsLazyLoadEnabled)
        TryLazyLoad(index);

      return Items[index];
    }
    set
    {
      if (HasDirectAccess)
        throw new InvalidOperationException("Cannot access item by integer index when HasDirectAccess is true.");

      if (IsLazyLoadEnabled)
        TryLazyLoad(index);

      Items[index] = value;
    }
  }

  /// <summary>
  /// Returns an enumerator that iterates through the collection.
  /// </summary>
  public override IEnumerator<ItemType> GetEnumerator()
  {
    if (HasDirectAccess)
      return EnumerateDirectly().GetEnumerator();

    if (IsLazyLoadEnabled && !IsLoaded)
      return EnumerateLazy().GetEnumerator();

    return base.GetEnumerator();
  }

  /// <summary>
  /// Gets the source elements from the SourceCollection.
  /// </summary>
  protected virtual IEnumerable<DX.OpenXmlElement> GetSourceElements()
  {

    var sourceCollection = SourceCollection;
    if (sourceCollection != null)
    {
        foreach (var element in sourceCollection)
        {
          yield return element;
        }
    }
    //else
    //{
    //  foreach (var item in Items.ToArray())
    //  {
    //    var openXmlElement = item.BackstageObject as DX.OpenXmlElement;
    //    if (openXmlElement == null)
    //    {
    //      var openXmlElementType = ModelTypeMapping.GetOpenXmlTypeForModelType(item.GetType());
    //      if (openXmlElementType != null)
    //      {
    //        if (OpenXmlModelConverter.ConvertTo(item, openXmlElementType) is DX.OpenXmlElement element)
    //        {
    //          item.SetBackstageObject(element);
    //          openXmlElement = element;
    //        }
    //      }
    //      if (openXmlElement != null)
    //        yield return openXmlElement;
    //    }
    //  }
    //}
  }

  /// <summary>
  /// Enumerates the items in the collection, returning them directly after converting from the source collection.
  /// </summary>
  protected virtual IEnumerable<ItemType> EnumerateDirectly()
  {
    OpenXmlModelConverter.Init();

    var sourceCollection = GetSourceElements();  
    foreach (var openXmlItem in sourceCollection)
    {
      if (!AcceptSourceItem(openXmlItem))
        continue;
      var modelItemType = GetTargetModelItemType(openXmlItem);
      if (modelItemType == null)
        continue;
      var modelItem = OpenXmlModelConverter.ConvertFrom(openXmlItem, modelItemType);
      if (modelItem is not ItemType item)
        throw new InvalidOperationException($"Failed to convert OpenXmlElement {openXmlItem} to {typeof(ItemType).Name}");
      item.SetParentInternal(this);
      yield return item;
    }
  }

  /// <summary>
  /// Enumerates the items in the collection, loading them lazily from the source collection if lazy loading is enabled.
  /// </summary>
  protected virtual IEnumerable<ItemType> EnumerateLazy()
  {

    // yield already-loaded items first
    foreach (var existing in base.Items)
      yield return existing;

    if (IsLazyLoadEnabled && !IsLoading && !IsLoaded)
    {
      int alreadyLoaded = base.Items.Count;
      //Debug.WriteLine($"TryEnumerateLazy ({alreadyLoaded}) begin");
      SetIsLoading(true);
      OpenXmlModelConverter.Init();
      if (this is DMDPR.CustomProperties)
        Debug.Assert(true);
      var sourceCollection = SourceCollection ??
                             throw new InvalidOperationException(
                               "Can't lazy load data because the source collection is null.");

      var sourceArray = GetSourceElements().Where(AcceptSourceItem).Skip(alreadyLoaded).ToArray();
      int i;
      for (i = 0; i < sourceArray.Length; i++)
      {
        int justLoading = alreadyLoaded + i;
        var openXmlItem = sourceArray[i];
        var modelItemType = GetTargetModelItemType(openXmlItem);
        Debug.Assert(modelItemType != null, "modelItemType should not be null");
        var modelItem = OpenXmlElementConverter.ConvertFrom(openXmlItem, modelItemType);
        if (modelItem is not ItemType item)
          throw new InvalidOperationException($"Failed to convert OpenXmlElement {openXmlItem} to {modelItemType.Name}");

        Add(item);
        yield return item;
      }
      SetIsLoaded(i == sourceArray.Length);
      SetIsLoading(false);
      //Debug.WriteLine($"TryEnumerateLazy return {IsLoaded}");
    }
  }

  /// <summary>
  /// Source collection for lazy loading.
  /// If the <see cref="BackstageObject"/> is an OpenXmlCompositeElement, this property returns its child elements;
  /// otherwise, it returns BackstageObject as IEnumerable&lt;DX.OpenXmlElement&gt;.
  /// Setting this property updates the BackstageObject.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public virtual IEnumerable<DX.OpenXmlElement>? SourceCollection
  {
    get
    {
      return _SourceCollection ??= (BackstageObject as DX.OpenXmlCompositeElement)?.Elements()
        ?? BackstageObject as IEnumerable<DX.OpenXmlElement>;
    }
    set => _SourceCollection = value;
  }
  private IEnumerable<DX.OpenXmlElement>? _SourceCollection;

  /// <summary>
  /// If LazyLoad is enabled, this method loads the related data from the data source and disables lazy loading.
  /// </summary>
  public override bool TryLazyLoad()
  {
    return TryLazyLoad(int.MaxValue);
  }

  /// <summary>
  /// If LazyLoad is enabled, this method loads the related data from the data source until the specified untilIndex.
  /// <para>
  /// If untilIndex is greater than the number of items in the source collection, it loads all items and disables lazy loading.
  /// </para>
  /// </summary>
 
  public virtual bool TryLazyLoad(int untilIndex)
  {
    if (IsLazyLoadEnabled && !IsLoading && !IsLoaded)
    {
     //Debug.WriteLine($"TryLazyLoad ({untilIndex}) begin");
      SetIsLoading(true);
      OpenXmlModelConverter.Init();
      var sourceCollection = SourceCollection;
      if (sourceCollection is null)
        throw new InvalidOperationException("Can't lazy load data because the source collection is null.");
      //Debug.WriteLine($"Lazy loading data for {GetType().Name}");

      int alreadyLoaded = base.Items.Count;

      var sourceArray = sourceCollection.Where(AcceptSourceItem).Skip(alreadyLoaded).ToArray();
      int i;
      for (i = 0; i < sourceArray.Length; i++)
      {
        int justLoading = alreadyLoaded+i;
        if (justLoading > untilIndex)
          break;
        var openXmlItem = sourceArray[i];
        var modelItemType = GetTargetModelItemType(openXmlItem);
        if (modelItemType == null)
          throw new InvalidOperationException($"Model item type unknown when converting from {openXmlItem}");
        //Debug.WriteLine($"TryLazyLoad {openXmlItem.LocalName}, {modelItemType}, {justLoading}");
        var modelItem = OpenXmlModelConverter.ConvertFrom(openXmlItem, modelItemType);
        if (modelItem is ItemType item)
        {
          Add(item);
        }
        else
        {
          throw new InvalidOperationException($"Failed to convert OpenXmlElement {openXmlItem} to {modelItemType.Name}");

        }
      }
      SetIsLoaded(i == sourceArray.Length);
      SetIsLoading(false);
      //Debug.WriteLine($"TryLazyLoad return {IsLoaded}");
    }
    return IsLoaded;
  }

  /// <summary>
  /// Gets the target model item type for the specified OpenXmlElement. 
  /// </summary>
  /// <param name="openXmlElement">The OpenXmlElement to get the target model item type for.</param>
  /// <returns>The target model item type.  </returns>
  public override Type? GetTargetModelItemType(DX.OpenXmlElement openXmlElement) => typeof(ItemType);

  /// <summary>
  /// Checks if the specified OpenXmlElement should be accepted as a valid source item for this collection.
  /// </summary>
  /// <param name="item">The OpenXmlElement to check.</param>
  /// <returns>True if the item is accepted; otherwise, false.</returns>
  public virtual bool AcceptSourceItem(DX.OpenXmlElement item) => true;

}