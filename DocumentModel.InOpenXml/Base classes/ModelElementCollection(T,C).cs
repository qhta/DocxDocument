#pragma warning disable CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()

namespace DocumentModel;

/// <summary>
///   Represents a collection of model elements associated with an OpenXml element, providing synchronization between the document model and OpenXml elements.
///   Supports loading, updating, and detaching data from WordprocessingML or other OpenXml-based collections.
/// </summary>
/// <typeparam name = "ItemType">Specifies the type of model elements contained in the collection.</typeparam>
/// <typeparam name = "OpenXmlCollectionType">Specifies the type of the associated OpenXml element being wrapped and synchronized.</typeparam>
public abstract class ModelElementCollection<ItemType, OpenXmlCollectionType>: ModelElementCollection<ItemType>,
  IWordprocessingDocumentAware, IUpdatableElement
  where ItemType: ModelElement
  where OpenXmlCollectionType: DX.OpenXmlCompositeElement
{
  /// <summary>
  /// OpenXml collection element that this model element collection wraps and synchronizes with. Can be null if not attached to an OpenXml element.
  /// </summary>
  protected OpenXmlCollectionType? SourceOpenXmlCompositeElement
  {
    get => BackstageObject as OpenXmlCollectionType;
    //set => SetBackstageObject(value);
  }

  /// <summary>
  ///   The WordprocessingDocument instance to which this model element collection is attached, or null if not attached.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public override DXPP.WordprocessingDocument? WordprocessingDocument { get; protected set; }

  /// <summary>
  ///   Initializes a new instance of the <see cref = "ModelElementCollection{ItemType, OpenXmlCollectionType}"/> class.
  ///   Subscribes to collection change events to synchronize with the underlying OpenXml collection.
  /// </summary>
  /// <remarks>
  /// It must be public to fulfill JsonSerialization requirements.
  /// </remarks>

  // ReSharper disable once PublicConstructorInAbstractClass
  protected ModelElementCollection(): base()
  {
    InitCollectionChangedEventHandler();
  }
  
  /// <summary>
  /// Initializes a new instance of the <see cref = "ModelElementCollection{ItemType, OpenXmlCollectionType}"/> class with the specified parent element.
  /// </summary>
  /// <param name="parent">The parent model element that owns this collection. Cannot be null.</param>
  /// <param name="openXmlCollection">The OpenXml collection element to wrap and synchronize with. Can be null.</param>
  protected ModelElementCollection
    (ModelElement parent, DX.OpenXmlElement? openXmlCollection = null): base(parent, openXmlCollection)
  {
    if (SourceOpenXmlCompositeElement != null && !IsLazyLoadEnabled && !HasDirectAccess)
      LoadDataOnInit(SourceOpenXmlCompositeElement);
    InitCollectionChangedEventHandler();
  }

  /// 
  /// <summary>
  /// Initializes a new instance of the <see cref = "ModelElementCollection{ItemType, OpenXmlCollectionType}"/> class with the specified collection of items.
  /// </summary>
  /// <param name="items">The collection of items to initialize the collection with.</param>
  protected ModelElementCollection(IEnumerable<ItemType> items) : base(items) { }

  /// <summary>
  /// Initializes collection changed event handler to update data on change.
  /// </summary>
  private void InitCollectionChangedEventHandler()
  {
    CollectionChanged += (sender, e) =>
    {
      //Debug.WriteLine($"CollectionChanged event triggered. Action: {e.Action}, IsLoading: {IsLoading}, OpenXmlCollection: {SourceOpenXmlCompositeElement}");
      if (IsLoading || SourceOpenXmlCompositeElement == null)
        return;

      if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove ||
          e.Action == NotifyCollectionChangedAction.Replace || e.Action == NotifyCollectionChangedAction.Reset)
      {
        //Debug.WriteLine($"Updating data for OpenXmlCollection: {SourceOpenXmlCompositeElement}");
        UpdateData(SourceOpenXmlCompositeElement, "Init");
      }
    };
  }

  /// <summary>
  ///   Attaches this model element collection to the specified WordprocessingDocument.
  /// </summary>
  /// <param name = "wordprocessingDocument">The WordprocessingDocument to attach to.</param>
  public override void Attach(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    WordprocessingDocument = wordprocessingDocument;
  }

  /// <summary>
  /// Attaches the specified WordprocessingDocument and loads its associated data into the current instance.
  /// </summary>
  /// <remarks>This method combines the attachment of a WordprocessingDocument with the loading of its data,
  /// ensuring that the current instance is initialized and ready for further operations. If the document is already
  /// attached, calling this method will reload its data.</remarks>
  /// <param name="wordprocessingDocument">The WordprocessingDocument to attach and load data from. Cannot be null.</param>
  public override void AttachAndLoad(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    Attach(wordprocessingDocument);
    LoadBackstageData("AttachAndLoad");
  }

  /// <summary>
  /// Attaches the specified WordprocessingDocument to the current instance and updates its data.
  /// </summary>
  /// <param name="wordprocessingDocument">The WordprocessingDocument to attach and update. Cannot be null.</param>
  public override void AttachAndUpdate(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    Attach(wordprocessingDocument);
    UpdateBackstageObject("AttachAndUpdate");
  }

  /// <summary>
  ///   Detaches this model element collection from the attached document, clearing the underlying OpenXml element reference.
  ///   After detaching, further access to OpenXml properties is not possible until re-attached.
  /// </summary>
  public override void Detach()
  {
    WordprocessingDocument = null;
    SetBackstageObject(null, "Detach");
  }

  /// <summary>
  /// Override of LoadData that loads data from the attached OpenXmlCollection. Returns false if the OpenXmlCollection is not attached.
  /// </summary>
  public override bool LoadBackstageData(object? context)
  {
    if (SourceOpenXmlCompositeElement != null)
    {
      LoadData(SourceOpenXmlCompositeElement, context);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Override of TryUpdateModelProperty that updates the attached OpenXmlCollection with current data. Returns false if the OpenXmlCollection is not attached.
  /// </summary>
  public override bool UpdateBackstageObject(object? context = null)
  {
    var openXmlCollection = SourceOpenXmlCompositeElement ?? GetBackstageObject(true);
    if (openXmlCollection != null)
    {
      UpdateData(openXmlCollection, context);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Returns OpenXmlCollectionType
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped] 
  public override Type BackstageObjectType => typeof(OpenXmlCollectionType);

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, no updates will be performed.
  /// </summary>
  public override OpenXmlCollectionType? GetBackstageObject(bool createIfNotExists, [CallerMemberName] string context = "")
  {
    var openXmlElement = base.GetBackstageObject(createIfNotExists, context);
    if (openXmlElement == null)
    {
      var modelItemType = this.GetType();
      var openXmlItemTypes = OpenXmlElementMapper.GetOpenXmlElementTypes(modelItemType);
      if (openXmlItemTypes.Length > 1)
        throw new InvalidOperationException($"Multiple OpenXml element types found for model element type {modelItemType}.");
      var openXmlItemType = openXmlItemTypes.FirstOrDefault();
      if (openXmlItemType == null || openXmlItemType.IsAbstract)
        return null;
      openXmlElement = Activator.CreateInstance(openXmlItemType) as OpenXmlCollectionType;
      base.SetBackstageObject(openXmlElement);
    }
    return (OpenXmlCollectionType?)openXmlElement;
  }


  /// <summary>
  ///   Loads data from the specified OpenXml element into this model element collection.
  ///   Sets the isLoading flag to true while loading data to avoid unnecessary updates by collection change events.
  /// </summary>
  /// <param name = "openXmlObject">The OpenXml element to load data from.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  public override bool LoadData(object openXmlObject, object? context)
  {
    if (openXmlObject is OpenXmlCollectionType openXmlModeledElement)
    {
      var ok = false;
      if (LoadCollectionProperties(openXmlModeledElement, context)) ok = true;
      if (LoadDataCollection(openXmlModeledElement, context)) ok = true;
      return ok;
    }
    return false;
  }

  /// <summary>
  ///   Loads properties data from the modeled OpenXml collection into this model element collection instance.
  /// </summary>
  /// <param name = "openXmlObject">The OpenXml collection to load data from.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  protected virtual bool LoadCollectionProperties(OpenXmlCollectionType openXmlObject, object? context)
  {
    SetIsLoaded(true);
    var ok = OpenXmlModelConverter.TryLoadModelProperties(this, openXmlObject, this.GetType(), openXmlObject.GetType());
    SetIsLoaded(false);
    return ok;
  }

  /// <summary>
  ///   Loads data from the modeled OpenXml collection into this model element collection instance.
  ///   Must be implemented by derived classes to define the mapping logic.
  /// </summary>
  /// <param name = "openXmlModeledCollection">The OpenXml collection to load data from.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  protected abstract bool LoadDataCollection(OpenXmlCollectionType openXmlModeledCollection, object? context);

  /// <summary>
  ///   Updates collection-level properties from this model collection to the specified OpenXml collection.
  /// </summary>
  /// <param name = "openXmlObject">The OpenXml collection to update.</param>
  /// <param name="context">An optional context object for the update operation.</param>
  /// <returns>True if at least one collection-level property was updated; otherwise, false.</returns>
  protected virtual bool UpdateCollectionProperties(OpenXmlCollectionType openXmlObject, object? context)
  {
    return OpenXmlModelConverter.TryUpdateModelProperties(this, openXmlObject, openXmlObject.GetType(), this.GetType());
  }

  /// <summary>
  ///   Stores data from this model element collection to the specified OpenXml element.
  ///   Calls the abstract <see cref = "TryUpdateDataCollection"/> method for the actual mapping logic.
  /// </summary>
  /// <param name = "openXmlObject">The OpenXml element to store data to.</param>
  /// <param name = "context">An optional context object for the update operation.</param>
  public override bool UpdateData(object openXmlObject, object? context)
  {
    if (openXmlObject is OpenXmlCollectionType openXmlModeledElement)
    {
      bool done = false;
      if (UpdateCollectionProperties(openXmlModeledElement, context))
        done = true;
      if (TryUpdateDataCollection(openXmlModeledElement, context))
        done = true;
      return done;
    }
    return false;
  }

  /// <summary>
  ///   Stores data from this model element collection instance to the modeled OpenXml collection.
  ///   Must be implemented by derived classes to define the mapping logic.
  /// </summary>
  /// <param name = "openXmlCompositeElement">The OpenXml collection to store data to.</param>
  /// <param name="context">An optional context object for the update operation.</param>
  /// <returns>True if the update was successful; otherwise, false.</returns>
  protected abstract bool TryUpdateDataCollection(OpenXmlCollectionType openXmlCompositeElement, object? context);
}