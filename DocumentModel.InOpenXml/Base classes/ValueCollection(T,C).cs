namespace DocumentModel;
/// <summary>
///   Represents a collection of values associated with an OpenXml collection, providing synchronization between the document model and OpenXml elements.
///   Supports loading, updating, and detaching data from WordprocessingML or other OpenXml-based collections.
/// </summary>
/// <typeparam name = "ItemType">Specifies the type of items contained in the value collection.</typeparam>
/// <typeparam name = "OpenXmlCollectionType">Specifies the type of the OpenXml collection element being wrapped and synchronized.</typeparam>
public abstract class ValueCollection<ItemType, OpenXmlCollectionType> : ElementCollection<ItemType>, IWordprocessingDocumentAware where ItemType : notnull where OpenXmlCollectionType : DX.OpenXmlElement
{
  ///// <summary>
  ///// OpenXml collection element that this model element collection wraps and synchronizes with. Can be null if not attached to an OpenXml element.
  ///// </summary>
  //protected OpenXmlCollectionType? SourceOpenXmlCompositeElement
  //{
  //  get => DataSource as OpenXmlCollectionType;
  //  set => DataSource = value;
  //}

  ///// <summary>
  ///// Data source for lazy loading. 
  ///// </summary>
  //[XmlIgnore]
  //[JsonIgnore]
  //[NotMapped]
  //public object? DataSource { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Source collection for lazy loading.
  /// If the DataSource is an OpenXmlCompositeElement, this property returns its child elements;
  /// otherwise, it returns DataSource as IEnumerable&lt;DX.OpenXmlElement&gt;.
  /// Setting this property updates the DataSource.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public virtual IEnumerable<DX.OpenXmlElement>? SourceCollection
  {
    get => GetBackstageObject(false) is DX.OpenXmlCompositeElement openXmlElement ? openXmlElement.Elements() :
      GetBackstageObject(false) as IEnumerable<DX.OpenXmlElement>;
    set => SetBackstageObject(value);
  }
  /// <summary>
  ///   The WordprocessingDocument instance to which this value collection is attached, or null if not attached.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public override DXPP.WordprocessingDocument? WordprocessingDocument { get; protected set; }

  /// <summary>
  ///   Initializes a new instance of the <see cref = "ValueCollection{ItemType, OpenXmlCollectionType}"/> class.
  ///   Subscribes to collection change events to synchronize with the underlying OpenXml collection.
  /// </summary>
  /// <remarks>
  /// It must be public to fulfill JsonSerialization requirements.
  /// </remarks>
  // ReSharper disable once PublicConstructorInAbstractClass
  public ValueCollection()
  {
    InitCollectionChangedEventHandler();
  }

  /// <summary>
  ///   Initializes a new instance of the <see cref = "ValueCollection{ItemType, OpenXmlCollectionType}"/> class with the specified OpenXml element.
  /// </summary>
  /// <param name="parent">The parent model element.</param>
  /// <param name = "openXmlElement">The OpenXml collection element to wrap and synchronize with.</param>
  protected ValueCollection(ModelElement parent, DX.OpenXmlElement? openXmlElement = null) : base(parent)
  {
    //DataSource = openXmlElement;
    //if (SourceOpenXmlCompositeElement != null && !ModelTypeMapping.HasDirectAccess(this.GetType()))
    //  LoadData(SourceOpenXmlCompositeElement, "Create");
    InitCollectionChangedEventHandler();
  }

  /// <summary>
  /// Initializes collection changed event handler to update data on change.
  /// </summary>
  private void InitCollectionChangedEventHandler()
  {
    CollectionChanged += (sender, e) =>
    {
      //Debug.WriteLine($"CollectionChanged event triggered. Action: {e.Action}, IsLoading: {IsLoading}, OpenXmlCollection: {SourceOpenXmlCompositeElement}");
      if (IsLoading || GetBackstageObject(false) == null)
        return;
      if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Replace || e.Action == NotifyCollectionChangedAction.Reset)
      {
        var backstageObject = GetBackstageObject(false);
        if (backstageObject != null)
          UpdateData(backstageObject, "Init");
      }
    };
  }

  /// <summary>
  ///   Attaches this value collection to the specified WordprocessingDocument.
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
  ///   Detaches this value collection from the attached document, clearing the underlying OpenXml element reference.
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
    var backstageObject = GetBackstageObject(true);
    if (backstageObject != null)
    {
      LoadData(backstageObject, context);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Override of TryUpdateModelProperty that updates the attached OpenXmlCollection with current data. Returns false if the OpenXmlCollection is not attached.
  /// </summary>
  public override bool UpdateBackstageObject(object? context)
  {
    var backstageObject = GetBackstageObject(true);
    if (backstageObject != null)
    {
      UpdateData(backstageObject, context);
      return true;
    }
    return false;
  }

  /// <summary>
  ///   Returns the wrapped OpenXml collection element instance, or null if not set.
  /// </summary>
  /// <returns>The OpenXml collection element instance, or null if not set.</returns>
  public override object? GetBackstageObject(bool createIfNotExists, [CallerMemberName] string context = "")
  {
    var backstageObject = base.GetBackstageObject(createIfNotExists, context);
    if (backstageObject == null)
      backstageObject = (Parent as IUpdatable)?.GetBackstageObject(createIfNotExists, context) as OpenXmlCollectionType;
    return backstageObject;
  }

  ///// <summary>
  /////   Assigns the wrapped OpenXml collection element instance.
  ///// </summary>
  ///// <param name = "element">The OpenXml collection element to assign.</param>
  ///// <param name="context">An optional context object for the update operation.</param>
  //public void SetBackstageObject(OpenXmlCollectionType? element, object? context = null)
  //{
  //  if (element is null)
  //    SourceOpenXmlCompositeElement = null;
  //  else if (element is OpenXmlCollectionType openXmlCollection)
  //    SourceOpenXmlCompositeElement = openXmlCollection;
  //  else
  //    throw new ArgumentException($"Expected an element of type {typeof(OpenXmlCollectionType).FullName}, but received {element.GetType().FullName}.");
  //}

  /// <summary>
  ///   Loads data from the specified OpenXml element into this value collection.
  ///   Sets the isLoading flag to true while loading data to avoid unnecessary updates by collection change events.
  /// </summary>
  /// <param name = "openXmlObject">The OpenXml element to load data from.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  protected override bool LoadDataCore(object openXmlObject, object? context)
  {
    if (openXmlObject is OpenXmlCollectionType openXmlModeledElement)
    {
      return LoadDataCollection(openXmlModeledElement, context);
    }
    return false;
  }

  /// <summary>
  ///   Loads data from the modeled OpenXml collection into this value collection instance.
  ///   Must be implemented by derived classes to define the mapping logic.
  /// </summary>
  /// <param name = "openXmlModeledCollection">The OpenXml collection to load data from.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  protected abstract bool LoadDataCollection(OpenXmlCollectionType openXmlModeledCollection, object? context);

  /// <summary>
  ///   Stores data from this value collection to the specified OpenXml element.
  ///   Calls the abstract <see cref = "UpdateDataCollection"/> method for the actual mapping logic.
  /// </summary>
  /// <param name = "openXmlObject">The OpenXml element to store data to.</param>
  /// <param name = "context">An optional context object for the update operation.</param>
  protected override bool UpdateDataCore(object openXmlObject, object? context)
  {
    if (openXmlObject is OpenXmlCollectionType openXmlModeledElement)
    {
      return UpdateDataCollection(openXmlModeledElement, context);
    }
    return false;
  }

  /// <summary>
  ///   Stores data from this value collection instance to the modeled OpenXml collection.
  ///   Must be implemented by derived classes to define the mapping logic.
  /// </summary>
  /// <param name = "openXmlModeledCollection">The OpenXml collection to store data to.</param>
  /// <param name="context">An optional context object for the update operation.</param>
  protected abstract bool UpdateDataCollection(OpenXmlCollectionType openXmlModeledCollection, object? context);
}