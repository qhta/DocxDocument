using DocumentModel.BaseConverters;

using StringConverter = DocumentModel.OpenXml.StringConverter;

#pragma warning disable CS0659
namespace DocumentModel;

/// <summary>
/// Base class for all model elements, providing property change notification support.
/// </summary>
public abstract partial class ModelElement: INotifyPropertyChanged,
  IEquatable<ModelElement>, /* IChildItem,*/
  ICollectionItem, IModifiable, IUpdatableElement, INotificationSource, ILoadable,
  ISerializationEnabling, IEmptyCheckable, IPropertiesProvider, IWordprocessingDocumentAware
{
  /// <summary>
  /// Different update scopes
  /// </summary>
  [Flags]
  protected enum ModelUpdateScope
  {
    /// <summary>
    /// No scope
    /// </summary>
    None = 0,

    /// <summary>
    /// Model element is loaded from OpenXml
    /// </summary>
    LoadingFromOpenXml = 1,

    /// <summary>
    /// Model element is deserialized form XML.
    /// </summary>
    DeserializingModel = 2,

    /// <summary>
    /// Model element is edited.
    /// </summary>
    EditingModel = 4,

    /// <summary>
    /// Model element data is synchronized with OpenXml.
    /// </summary>
    UpdatingToOpenXml = 8,
  }

  private readonly Dictionary<ModelUpdateScope, int> _updateScopeCounters = new();
  private readonly HashSet<string> _dirtyProperties = new(StringComparer.Ordinal);

  /// <summary>
  /// Checks whether the element is in the specific scope
  /// </summary>
  /// <param name="scope">The specific scope to check</param>
  /// <returns>True if the update scope counter for the specific scope is greater than 0.</returns>
  protected bool HasUpdateScope(ModelUpdateScope scope)
  {
    return _updateScopeCounters.TryGetValue(scope, out var count) && count > 0;
  }

  /// <summary>
  /// Begins specific update scope.
  /// </summary>
  /// <remarks>
  /// Sets or increment update scope counter.
  /// </remarks>
  /// <param name="scope">The specific scope to begin</param>
  /// <returns>The new UpdateScopeHandle.</returns>
  protected IDisposable BeginUpdateScope(ModelUpdateScope scope)
  {
    if (_updateScopeCounters.TryGetValue(scope, out var count))
      _updateScopeCounters[scope] = count + 1;
    else
      _updateScopeCounters[scope] = 1;
    return new UpdateScopeHandle(this, scope);
  }

  /// <summary>
  /// Ends specific update scope.
  /// </summary>
  /// <remarks>
  ///  Decrements or removes update scope counter.
  /// </remarks>
  /// <param name="scope">The specific scope</param>
  private void EndUpdateScope(ModelUpdateScope scope)
  {
    if (!_updateScopeCounters.TryGetValue(scope, out var count))
      return;

    if (count <= 1)
      _updateScopeCounters.Remove(scope);
    else
      _updateScopeCounters[scope] = count - 1;
  }

  /// <summary>
  /// Helper handle class for update scope. When disposed, it ends the update scope.
  /// </summary>
  private sealed class UpdateScopeHandle: IDisposable
  {
    private ModelElement? _owner;
    private readonly ModelUpdateScope _scope;

    /// <summary>
    /// Default constructor.
    /// </summary>
    /// <param name="owner"></param>
    /// <param name="scope"></param>
    public UpdateScopeHandle(ModelElement owner, ModelUpdateScope scope)
    {
      _owner = owner;
      _scope = scope;
    }

    public void Dispose()
    {
      if (_owner == null)
        return;

      _owner.EndUpdateScope(_scope);
      _owner = null;
    }
  }

  /// <summary>
  /// Marks a property with a specific name as dirty and sets is not updated.
  /// </summary>
  /// <param name="propertyName">The name of the property to mark.</param>
  protected void MarkPropertyDirty(string? propertyName)
  {
    if (string.IsNullOrWhiteSpace(propertyName) || propertyName == nameof(IsModified))
      return;

    _dirtyProperties.Add(propertyName);
    SetIsUpdated(false);
  }

  /// <summary>
  /// Clears a list of dirty properties.
  /// </summary>
  protected void ClearDirtyProperties() => _dirtyProperties.Clear();

  /// <summary>
  /// Checks whether a dirty properties list is not empty.
  /// </summary>
  protected bool HasDirtyProperties => _dirtyProperties.Count > 0;

  /// <summary>
  /// Checks whether a property should update backstage immediately.
  /// </summary>
  /// <param name="propertyName">THe name of the property to check.</param>
  /// <returns></returns>
  protected virtual bool ShouldUpdateBackstagePropertyImmediately(string? propertyName)
  {
    if (string.IsNullOrWhiteSpace(propertyName) || propertyName == nameof(IsModified))
      return false;
    if (IsLoading || IsUpdating)
      return false;
    if (HasUpdateScope(ModelUpdateScope.LoadingFromOpenXml) ||
        HasUpdateScope(ModelUpdateScope.DeserializingModel) ||
        HasUpdateScope(ModelUpdateScope.UpdatingToOpenXml))
      return false;

    return true;
  }

  /// <summary>
  /// Tries to sync backstage property when it is possible.
  /// </summary>
  /// <param name="propertyName">The name of the property.</param>
  /// <param name="newValue">The new value of the property.</param>
  /// <param name="context">Context passed to GetBackstageObject.</param>
  protected void TrySyncSingleBackstageProperty
    (string propertyName, object? newValue, [CallerMemberName] string context = "")
  {
    if (!ShouldUpdateBackstagePropertyImmediately(propertyName))
      return;

    var backstageObject = GetBackstageObject(false, context);
    if (backstageObject == null)
      return;

    var propertyInfo = this.GetType().GetProperty(propertyName);
    if (propertyInfo == null)
      return;

    var modelPropertyInfo = this.GetType().GetModelPropertyInfo(propertyInfo.Name);
    if (modelPropertyInfo == null)
      return;

    OpenXmlModelConverter.TryUpdateModelPropertyValue(this, modelPropertyInfo,
      backstageObject, newValue);
  }

  static ModelElement()
  {
    RegisterOpenXmlConversion();
  }

  /// <summary>
  /// Default constructor needed for serialization.
  /// </summary>
  protected ModelElement()
  {
    var instanceType = this.GetType();
    _IsLazyLoadEnabled = ModelTypeMapping.IsLazyLoad(instanceType);
    HasDirectAccess = ModelTypeMapping.HasDirectAccess(instanceType);
    PropertyChanged += ModelElement_PropertyChanged;
  }

  /// <summary>
  /// Enables or disables lazy loading for the collection. 
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public virtual bool IsLazyLoadEnabled => _IsLazyLoadEnabled && BackstageObject != null;

  private readonly bool _IsLazyLoadEnabled;

  /// <summary>
  /// Checks if the current model element has direct access to its underlying OpenXmlElement, based on the presence of the DirectAccessAttribute and the non-null state of the _openXmlElement field.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public bool HasDirectAccess { get; private set; }

  /// <summary>
  /// Initializes a new instance of the ModelElement class with the specified parent element. This constructor is used to establish a parent-child relationship between model elements.
  /// </summary>
  /// <param name="parent"></param>
  /// <param name="openXmlElement"></param>
  protected ModelElement(ModelElement parent, DX.OpenXmlElement? openXmlElement = null): this()
  {
    Parent = parent;
    if (this is IWordprocessingDocumentAware wordprocessingDocumentAware &&
        parent is IWordprocessingDocumentAware parentWordprocessingDocumentAware)
    {
      if (parentWordprocessingDocumentAware.WordprocessingDocument != null)
        wordprocessingDocumentAware.Attach(parentWordprocessingDocumentAware
          .WordprocessingDocument);
    }
  }

  /// <summary>
  /// Returns the parent document of the current model element, if it exists. This property traverses the parent hierarchy to find the nearest ancestor that is a DocumentModel.Wordprocessing.Document instance. If no such ancestor exists, it returns null.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  [NonComparable]
  public virtual DocumentModel.Wordprocessing.Document? ParentDocument
  {
    get
    {
      if (Parent is DocumentModel.Wordprocessing.Document document)
        return document;
      if (Parent != null)
        return (Parent as ModelElement)?.ParentDocument;

      return null;
    }
  }

  /// <summary>
  /// Copy data f from the specified other instance to this instance. This method copies all public properties from the other instance to the current instance, and updates the underlying OpenXml element if applicable.
  /// </summary>
  /// <param name="otherInstance"></param>
  public virtual void CopyFrom(ModelElement otherInstance)
  {
    var modelType = otherInstance.GetType();
    foreach (var modelProperty in modelType.GetModelProperties(true))
    {
      if (modelProperty.IsNotMapped)
        continue;

      var otherValue = modelProperty.GetValue(otherInstance);
      if (otherValue is ModelElement otherElement)
      {
        var thisValue = modelProperty.GetValue(this);
        if (thisValue == null)
        {
          var newElement = (ModelElement)Activator.CreateInstance(otherValue.GetType())!;
          newElement.CopyFrom(otherElement);
          modelProperty.SetValue(this, newElement);
        }
        else if (thisValue is ModelElement thisElement)
        {
          thisElement.CopyFrom(otherElement);
        }
      }
      else if (otherValue != null)
      {
        modelProperty.SetValue(this, otherValue);
      }
    }
    if (otherInstance is IEnumerable otherEnumerable)
    {
      (this as IList)?.Clear();
      foreach (var otherInstanceItem in otherEnumerable)
      {
        if (otherInstanceItem is ModelElement otherElementItem)
        {
          var newElementItem =
            (ModelElement)Activator.CreateInstance(otherElementItem.GetType())!;
          newElementItem.CopyFrom(otherElementItem);
          if (this is IList thisList)
          {
            thisList.Add(newElementItem);
          }
        }
      }
    }
    var updatableElement = ((IUpdatableElement)this).GetBackstageObject(false);
    if (updatableElement != null)
      UpdateData(updatableElement, "Copy");
  }

  /// <summary>
  /// Passes the IsModified up to the parent IModifiable object.
  /// </summary>
  /// <param name = "sender">Sender object that raised the event.</param>
  /// <param name = "args">Event arguments containing the property name.</param>
  private void ModelElement_PropertyChanged(object? sender, PropertyChangedEventArgs args)
  {
    if (IsNotificationEnabled)
      if (args.PropertyName != nameof(IsModified))
        SetIsModified(true);
  }

  /// <summary>
  /// Occurs when a property value changes. Can be subscribed to by listeners to receive notifications of property changes.
  /// </summary>
  public event PropertyChangedEventHandler? PropertyChanged;

  /// <summary>
  /// Updates data and raises a property changed notification for the specified property.
  /// </summary>
  /// <remarks>Call this method to notify listeners that a property value has changed, typically when
  /// implementing the INotifyPropertyChanged interface in data-binding scenarios.</remarks>
  /// <param name = "propertyName">The name of the property that has changed. Cannot be null or empty.</param>
  public virtual void NotifyPropertyChanged(string propertyName)
  {
    MarkPropertyDirty(propertyName);
    if (ShouldUpdateBackstagePropertyImmediately(propertyName))
      UpdatePropertyData(propertyName, new PropertyChangedEventArgs(propertyName));
    if (IsNotificationEnabled)
      PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
  }

  /// <summary>
  /// Updates data and raises a property changed notification for the specified property with old and new value.
  /// </summary>
  /// <remarks>Call this method to notify listeners that a property value has changed, typically when
  /// implementing the INotifyPropertyChanged interface in data-binding scenarios.</remarks>
  /// <param name = "propertyName">The name of the property that has changed. Cannot be null or empty.</param>
  /// <param name = "oldValue">Old value of the property</param>
  /// <param name = "newValue">New value of the property</param>
  public virtual void NotifyPropertyChanged
    (string propertyName, object? oldValue, object? newValue)
  {
    MarkPropertyDirty(propertyName);
    if (ShouldUpdateBackstagePropertyImmediately(propertyName))
      UpdatePropertyData(propertyName,
        new PropertyValueChangedEventArgs(propertyName, oldValue, newValue));
    if (IsNotificationEnabled)
      PropertyChanged?.Invoke(this,
        new PropertyValueChangedEventArgs(propertyName, oldValue, newValue));
  }

  /// <summary>
  /// Raises a property changed notification for the specified property.
  /// </summary>
  /// <remarks>Call this method to notify listeners that a property value has changed, typically when
  /// implementing the INotifyPropertyChanged interface in data-binding scenarios.</remarks>
  /// <param name = "propertyName">The name of the property that has changed. Cannot be null or empty.</param>
  public void OnPropertyChanged(string propertyName)
  {
    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
  }

  /// <summary>
  /// Raises a property changed notification for the specified property with old and new value.
  /// No update to OpenXml element is performed.
  /// </summary>
  /// <remarks>Call this method to notify listeners that a property value has changed, typically when
  /// implementing the INotifyPropertyChanged interface in data-binding scenarios.</remarks>
  /// <param name = "propertyName">The name of the property that has changed. Cannot be null or empty.</param>
  /// <param name = "oldValue">Old value of the property</param>
  /// <param name = "newValue">New value of the property</param>
  public void OnPropertyChanged(string propertyName, object? oldValue, object? newValue)
  {
    PropertyChanged?.Invoke(this,
      new PropertyValueChangedEventArgs(propertyName, oldValue, newValue));
  }

  #region INotificationSource implementation

  /// <summary>
  /// Property name to be used when the object raise PropertyChanged event.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public string? PropertyName { get; set; }

  /// <summary>
  /// Flag to determine if notification is enabled when the object raise PropertyChanged event.
  /// It should be set to true when the object is created.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public bool IsNotificationEnabled
  {
    get => _IsNotificationEnabled ??
           Parent is INotificationSource parentSource && parentSource.IsNotificationEnabled ||
           Collection is INotificationSource collectionSource &&
           collectionSource.IsNotificationEnabled;
    set => _IsNotificationEnabled = value;
  }

  /// <summary>
  /// Helper field for IsNotificationEnabled property. It is set to true when the object is created,
  /// and can disable notification for this object and its children.
  /// </summary>
  protected bool? _IsNotificationEnabled;

  #endregion

  /// <summary>
  /// Invoked on child item property change to raise PropertyChanged event on this model.
  /// </summary>
  /// <param name = "sender">Child item that raised PropertyChanged event.</param>
  /// <param name = "args">Arguments of the event (ignored)</param>
  private void ChildPropertyChanged(object? sender, PropertyChangedEventArgs args)
  {
    if (sender is INotificationSource source)
      if (source.PropertyName is not null)
        NotifyPropertyChanged(source.PropertyName);
  }

  /// <summary>
  /// Invoked on child collection changed to raise PropertyChanged event on this model.
  /// </summary>
  /// <param name = "sender">Collection that raised CollectionChanged event.</param>
  /// <param name = "args">Arguments of the event (ignored)</param>
  private void ChildCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
  {
    if (sender is INotificationSource source)
      if (source.PropertyName is not null)
        NotifyPropertyChanged(source.PropertyName);
  }

  /// <summary>
  /// Determines whether the current ModelElement is equal to another ModelElement instance.
  /// </summary>
  /// <param name = "other">The ModelElement to compare with the current instance. Can be null.</param>
  /// <returns>true if the specified ModelElement is equal to the current instance; otherwise, false.</returns>
  public bool Equals(ModelElement? other)
  {
    if (other is null)
      return false;
    if (ReferenceEquals(this, other))
      return true;

    return false;
  }

  /// <summary>
  /// Determines whether the specified object is equal to the current ModelElement instance.
  /// </summary>
  /// <remarks>Equality is determined by comparing the runtime type and the values of the ModelElement. This
  /// method overrides Object.Equals(Object).</remarks>
  /// <param name = "obj">The object to compare with the current ModelElement instance.</param>
  /// <returns>true if the specified object is a ModelElement and is equal to the current instance; otherwise, false.</returns>
#pragma warning disable CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
  public override bool Equals(object? obj)
  {
    if (obj is null)
      return false;
    if (ReferenceEquals(this, obj))
      return true;

    return false;

    //if (obj.GetType() != GetType())
    //  return false;

    //return DeepComparer.Equals(this.GetType(), this, obj);
  }

  /// <summary>
  /// Determines whether the current ModelElement should be serialized. This method can be overridden in derived classes to implement custom serialization logic.
  /// </summary>
  /// <returns><see langword="true"/>In this implementation, always return true</returns>
  public virtual bool ShouldSerialize()
  {
    return true;
  }

  /// <summary>
  /// Determines whether the specified object should be serialized based on its type and state.   
  /// </summary>
  /// <remarks>If the provided object implements the ISerializationEnabling interface, this method delegates
  /// the decision to the object's ShouldSerialize method. Otherwise, it returns true, indicating that the object
  /// should be serialized by default.</remarks>
  /// <param name="value">The object to evaluate for serialization. If the object implements the ISerializationEnabling interface, its
  /// ShouldSerialize method is used to determine serializability.</param>
  /// <returns>true if the object should be serialized; otherwise, false.</returns>
  public bool ShouldSerialize(object value)
  {
    if (value is ISerializationEnabling serializationEnabling)
      return serializationEnabling.ShouldSerialize();

    return true;
  }

  /// <summary>
  /// Gets a dictionary of known properties for the current model element type, where the keys are property names
  /// and the values are PropertyModel instances containing metadata about each property.
  /// </summary>
  /// <returns></returns>
  /// <exception cref = "NotImplementedException"></exception>
  public KnownProperties GetKnownProperties()
  {
    if (_knownProperties == null)
    {
      var modelType = this.GetType();
      var knownProperties =
        modelType.GetProperty("KnownProperties", BindingFlags.Public | BindingFlags.Static)
          ?.GetValue(null) as KnownProperties;
      if (knownProperties == null)
        knownProperties = new KnownProperties(modelType);
      _knownProperties = new KnownProperties();
      foreach (var kvp in knownProperties)
      {
        var prop = kvp.Value;
        var modelProp = (PropertyModel)prop.Clone()!;
        modelProp.Component = this;
        _knownProperties.Add(modelProp);
      }
    }
    return _knownProperties;
  }

  private KnownProperties? _knownProperties;

  /// <summary>
  /// Sets the underlying Open XML element that can be updated by this model element. This method allows the model to be associated with a specific data source, which may be an OpenXmlElement or another type of object. If null is passed, the model will not have an updatable element.
  /// </summary>
  /// <param name="element">The Open XML element or other object to associate with this model element. Can be null to clear the current association.</param>
  /// <param name="context">The context in which to set the updatable element.</param>
  public void SetBackstageObject(object? element, [CallerMemberName] string context = "")
  {
    _BackstageObject = element;
  }

  /// <summary>
  /// Gets the target model item type corresponding to the specified OpenXml element. This method is intended to be overridden in derived classes to provide a mapping between OpenXml elements and their associated model types. If no mapping is defined, it throws a NotImplementedException.
  /// </summary>
  /// <param name="openXmlElement">The OpenXml element for which to get the corresponding model item type.</param>
  /// <returns>The target model item type corresponding to the specified OpenXml element.</returns>
  public virtual Type? GetTargetModelItemType(DX.OpenXmlElement openXmlElement)
  {
    return null;
  }

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public virtual object? BackstageObject
  {
    [DebuggerStepThrough]
    get => _BackstageObject;
  }

  private object? _BackstageObject;

  /// <summary>
  /// Gets a type of backstage object to create;
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public virtual Type? BackstageObjectType
  {
    get
    {
      if (_BackstageObjectType != null)
        return _BackstageObjectType;

      var modelItemType = this.GetType();
      var openXmlItemTypes = OpenXmlElementMapper.GetOpenXmlElementTypes(modelItemType);
      if (openXmlItemTypes.Length > 1)
        throw new InvalidOperationException(
          $"Multiple OpenXml element types found for model element type {modelItemType}.");

      var openXmlItemType = openXmlItemTypes.FirstOrDefault();
      return openXmlItemType;
    }
  }

  private Type? _BackstageObjectType;

  /// <summary>
  /// Sets a backstage object type
  /// </summary>
  /// <param name="type"></param>
  public void SetBackstageObjectType(Type type)
  {
    _BackstageObjectType = type;
  }

  /// <summary>
  /// Gets the underlying Open XML element in the specified context.
  /// This method returns the object that represents the data source for this model,
  /// which may be an OpenXmlElement or another type of object.
  /// If no updatable element is associated with this model, the method returns null.
  /// Interpretation of the context parameter is implementation-specific and may be used to determine which updatable element to return.
  /// </summary>
  /// <param name="createIfNotExists">Indicates whether to create the updatable element if it does not exist.</param>
  /// <param name="context">The context in which to retrieve the updatable element.</param>
  /// <returns>The underlying Open XML element or other object that represents the data source for this model, or null if no updatable element is associated.</returns>
  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public virtual object? GetBackstageObject
    (bool createIfNotExists, [CallerMemberName] string context = "")
  {
    if (_BackstageObject == null && createIfNotExists)
    {
      var backstageObjectType = BackstageObjectType;
      if (backstageObjectType == null)
        return null;

      //throw new InvalidOperationException($"BackstageObjectType is null " + 
      //       $"when attempting to create a new backstage object for {this}.");
      if (backstageObjectType.IsAbstract)
        throw new InvalidOperationException(
          $"BackstageObjectType ({backstageObjectType}) is abstract " +
          $"when attempting to create a new backstage object for {this}.");

      var backstageObject = Activator.CreateInstance(backstageObjectType);
      SetBackstageObject(backstageObject);
      return backstageObject;
    }
    return _BackstageObject;
  }

  /// <summary>
  /// Parent object that contains this item.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public object? Parent
  {
    [DebuggerStepThrough]
    get;
    private set;
  }

  /// <summary>
  /// Sets the parent object that contains this item. This method is used to establish a parent-child relationship between model elements. The parent can be any object, and it is typically another model element or a collection that contains this item.
  /// </summary>
  /// <param name="parent"></param>
  public virtual void SetParent(object? parent) => Parent = parent;

  /// <summary>
  /// Sets the parent and does nothing more.
  /// </summary>
  /// <param name="parent"></param>
  public void SetParentInternal(object? parent) => Parent = parent;

  /// <summary>
  /// Optional collection that contains this item.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public object? Collection
  {
    [DebuggerStepThrough]
    get => _Collection;
  }

  /// <summary>
  /// Sets the collection object to be used by the instance.
  /// </summary>
  /// <param name = "collection">The collection object to assign. Can be null to clear the current collection.</param>
  public void SetCollection(object? collection)
  {
    _Collection = collection;
  }

  private object? _Collection;

  /// <summary>
  /// Gets a value indicating whether the object has been modified since it was last saved or loaded.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public bool IsModified => _IsModified;

  private bool _IsModified;

  /// <summary>
  /// Sets the IsModified flag to be used by the instance.
  /// </summary>
  /// <param name = "isModified">The isModified value to set.</param>
  public void SetIsModified(bool isModified)
  {
    if (IsLoading)
      return;

    if (_IsModified != isModified)
    {
      _IsModified = isModified;
      if (IsModified)
      {
        if (Parent is IModifiable modifiableParent)
          modifiableParent.SetIsModified(IsModified);
        else if (Collection is IModifiable modifiableCollection)
          modifiableCollection.SetIsModified(IsModified);
      }
      else
      {
        foreach (var prop in this.GetType()
                   .GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
          try
          {
            if (prop.GetIndexParameters().Length == 0 && prop.CanWrite)
              if (prop.GetValue(this) is IModifiable modifiableChild)
                modifiableChild.SetIsModified(IsModified);
          }
          catch (Exception ex)
          {
            Debug.WriteLine($"Error setting IsModified for property '{prop.Name}' " +
                            $"of type '{this.GetType().Name}': {ex.Message}");
          }
        }
      }
      NotifyPropertyChanged(nameof(IsModified));
    }
  }

  /// <summary>
  /// Gets a value indicating whether the object is currently loaded.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public bool IsLoading =>
    _IsLoading ?? (Parent is ILoadable loadableParent && loadableParent.IsLoading);

  private bool? _IsLoading;

  /// <summary>
  /// Changes the loading state of the component. When set to true, it indicates that the component is currently loading, and any modifications made during this time should not trigger change notifications or mark the component as modified. When set to false, it indicates that loading is complete, and subsequent changes will be tracked normally.
  /// </summary>
  /// <param name="isLoading"></param>
  public void SetIsLoading(bool isLoading)
  {
    _IsLoading = isLoading == false ? null : isLoading;
  }

  /// <summary>
  /// Checks if the current model element has been loaded from its data source. 
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public bool IsLoaded => _IsLoaded;

  private bool _IsLoaded;

  /// <summary>
  /// Sets the loaded state of the model element.
  /// When set to true, it indicates that the model element has been successfully loaded from its data source. 
  /// </summary>
  /// <param name="isLoaded"></param>
  public void SetIsLoaded(bool isLoaded)
  {
    _IsLoaded = isLoaded;
  }

  /// <summary>
  /// Checks if all public properties of the current model element are null or empty (for strings and collections).
  /// </summary>
  /// <returns>True if all public properties are null or empty; otherwise, false.</returns>
  public virtual bool IsEmpty()
  {
    return false;

    //foreach (var modelPropertyInfo in this.GetType().GetModelPropertiesInfo().Properties)
    //{
    //  if (modelPropertyInfo.IsDataMember || modelPropertyInfo.IsContentProperty)
    //  {
    //    var prop = modelPropertyInfo.PropertyInfo;
    //    var value = prop.GetValue(this);
    //    if (value != null)
    //    {
    //      if (value is string strValue)
    //      {
    //        if (!string.IsNullOrEmpty(strValue))
    //          return false;
    //      }
    //      else if (value is IEmptyCheckable emptyCheckValue)
    //      {
    //        if (!emptyCheckValue.IsEmpty())
    //          return false;
    //      }
    //      else if (value is IEnumerable enumerableValue)
    //      {
    //        foreach (var item in enumerableValue)
    //        {
    //          if (item != null)
    //            return false;
    //        }
    //      }
    //      else
    //        return false;
    //    }
    //  }
    //}
    //return true;
  }

  /// <summary>
  /// Get next element in the collection. If the current element is not part of a collection, or it is the last element, returns null.
  /// </summary>
  public virtual ModelElement? GetNext()
  {
    if (Collection is IList list)
    {
      int index = list.IndexOf(this);
      if (index >= 0 && index < list.Count - 1)
        return list[index + 1] as ModelElement;
    }
    return null;
  }

  /// <summary>
  /// Tries to lazy load data for the current model element. If lazy loading is enabled and the element is not currently loading or already loaded, this method attempts to load the related data from the specified data source. If successful, it disables lazy loading and marks the element as loaded. Returns true if the data was successfully loaded; otherwise, false.
  /// </summary>
  public virtual bool TryLazyLoad()
  {
    return false;
  }

  /// <summary>
  /// Returns a string that represents the current object, including its type name and, if applicable, its hex identifier.
  /// The string format is "namespace.TypeName HexId" if the object implements IHexIdentObject; otherwise, it is simply "namespace.TypeName".
  /// The  namespace prefix "DocumentModel." is trimmed from the output for clarity.
  /// </summary>
  /// <returns></returns>
  public override string? ToString()
  {
    var str = this.GetType().Name;
    var ns = this.GetType().Namespace;
    if (ns != null)
    {
      ns = ns.TrimStart("DocumentModel.");
      str = ns + "." + str;
    }
    if (this is IHexIdentObject hexIdentObject)
      str += " " + hexIdentObject.HexId;
    else if (this is DMW.ITextualElement textObject)
    {
      var text = textObject.Text;
      if (text != null)
      {
        if (text.Length > 50)
          text = text.Truncate(50, true, true);
        str += " " + text;
      }
    }
    return str;
  }
}