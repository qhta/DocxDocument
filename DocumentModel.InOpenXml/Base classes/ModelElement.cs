using DocumentModel.BaseConverters;

using StringConverter = DocumentModel.OpenXml.StringConverter;

#pragma warning disable CS0659
namespace DocumentModel;

/// <summary>
/// Base class for all model elements, providing property change notification support.
/// </summary>
public abstract partial class ModelElement : INotifyPropertyChanged, IEquatable<ModelElement>, IChildItem,
  ICollectionItem, IModifiable, IUpdatableElement, INotificationSource, ILoadable, ISerializationEnabling, IEmptyCheckable,
  IPropertiesProvider, IWordprocessingDocumentAware
{
  static ModelElement()
  {
    RegisterOpenXmlConversion();
  }

  /// <summary>
  /// Default constructor needed for serialization.
  /// </summary>
  protected ModelElement()
  {
    PropertyChanged += ModelElement_PropertyChanged;
  }

  /// <summary>
  /// Initializes a new instance of the ModelElement class with the specified parent element. This constructor is used to establish a parent-child relationship between model elements.
  /// </summary>
  /// <param name="parent"></param>
  protected ModelElement(ModelElement parent) : this()
  {
    Parent = parent;
    if (this is IWordprocessingDocumentAware wordprocessingDocumentAware
        && parent is IWordprocessingDocumentAware parentWordprocessingDocumentAware)
    {
      if (parentWordprocessingDocumentAware.WordprocessingDocument != null)
        wordprocessingDocumentAware.Attach(parentWordprocessingDocumentAware.WordprocessingDocument);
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
        else
          if (thisValue is ModelElement thisElement)
          {
            thisElement.CopyFrom(otherElement);
          }
      }
      else
        if (otherValue != null)
        {
          modelProperty.SetValue(this, otherValue);
        }
    }

    if (otherInstance is IEnumerable otherEnumerable)
    {
      foreach (var otherInstanceItem in otherEnumerable)
      {
        if (otherInstanceItem is ModelElement otherElementItem)
        {
          var newElementItem = (ModelElement)Activator.CreateInstance(otherElementItem.GetType())!;
          newElementItem.CopyFrom(otherElementItem);
          if (this is IList thisList)
            thisList.Add(newElementItem);
        }
      }
    }

    var updatableElement = ((IUpdatableElement)this).GetBackstageObject();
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
  /// Registers conversion delegates for handling Guid values in OpenXml serialization and deserialization operations.
  /// </summary>
  /// <remarks>Call this method before performing OpenXml conversions involving Guid types to ensure correct
  /// serialization and deserialization. This method is typically invoked during application initialization and only
  /// needs to be called once per process.</remarks>
  public static void RegisterOpenXmlConversion()
  {
    OpenXmlModelConverter.ConvertFromOpenXmlDelegates[typeof(Guid)] = ConvertGuidFromOpenXml;
    OpenXmlModelConverter.ConvertToOpenXmlDelegates[typeof(Guid)] = ConvertToGuidOpenXml;
  }

  /// <summary>
  /// Converts an OpenXml element representing a GUID value to a .NET Guid object if possible.
  /// </summary>
  /// <remarks>If the OpenXml element does not contain a valid GUID string or the model type is not Guid, the
  /// method returns null. This method is intended for scenarios where OpenXml elements are mapped to strongly typed
  /// .NET models.</remarks>
  /// <param name = "openXmlElement">The OpenXml element to convert. Should be a DX.StringValue containing a valid GUID string, or null.</param>
  /// <param name = "modelType">The target model type. Must be typeof(Guid) to perform the conversion.</param>
  /// <returns>A Guid object if the OpenXml element contains a valid GUID string and the model type is Guid; otherwise, null.</returns>
  private static object? ConvertGuidFromOpenXml(object? openXmlElement, Type modelType)
  {
    if (modelType == typeof(Guid))
    {
      if (openXmlElement is DX.StringValue stringValue)
      {
        if (Guid.TryParse(stringValue.Value, out var guid))
          return guid;
      }
      return SimpleValueConverter.ConvertFrom(openXmlElement, modelType);
    }
    return null;
  }

  /// <summary>
  /// Converts a <see cref = "Guid"/> object to an OpenXml-compatible value if the specified type is supported.
  /// </summary>
  /// <remarks>The method returns <see langword="null"/> if the input object is not a <see cref = "Guid"/> or if
  /// the specified OpenXml type is not supported. The string representation uses the "B" format and is converted to
  /// uppercase.</remarks>
  /// <param name = "modelObject">The object to convert. Must be a <see cref = "Guid"/> instance to perform the conversion; otherwise, no conversion
  /// is performed.</param>
  /// <param name = "openXmlType">The target OpenXml type to convert to. Currently, only <see cref = "DX.StringValue"/> is supported.</param>
  /// <returns>An instance of <see cref = "DX.StringValue"/> containing the uppercase, bracketed string representation of the <see 
  ///cref = "Guid"/> if conversion is successful; otherwise, <see langword="null"/>.</returns>
  private static object? ConvertToGuidOpenXml(object? modelObject, Type openXmlType)
  {
    if (modelObject is Guid guid)
    {
      if (openXmlType == typeof(DX.StringValue))
      {
        var text = guid.ToString("B").ToUpper();
        return new DX.StringValue(text);
      }
      return SimpleValueConverter.ConvertTo(modelObject, openXmlType);
    }
    return null;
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
  public virtual void NotifyPropertyChanged(string propertyName, object? oldValue, object? newValue)
  {
    UpdatePropertyData(propertyName, new PropertyValueChangedEventArgs(propertyName, oldValue, newValue));
    if (IsNotificationEnabled)
      PropertyChanged?.Invoke(this, new PropertyValueChangedEventArgs(propertyName, oldValue, newValue));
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
    PropertyChanged?.Invoke(this, new PropertyValueChangedEventArgs(propertyName, oldValue, newValue));
  }

  /// <summary>
  /// Gets the first element of the specified OpenXmlType from OpenXmlCompositeElement and converts it to ModelType.
  /// </summary>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <typeparam name="OpenXmlType">Type of the OpenXml element to find.</typeparam>
  /// <param name="field">A reference to the field to be read. If the field is not null, its value will be returned first.</param>
  /// <param name="openXmlParentElement">Composite element to search for the specified OpenXmlType.</param>
  /// <returns>The first element of the specified OpenXmlType converted to ModelType, or null if not found.</returns>
  protected ModelType? GetElement<ModelType, OpenXmlType>(ref ModelType? field,
    DX.OpenXmlCompositeElement? openXmlParentElement)
    where OpenXmlType : DX.OpenXmlElement
  {
    if (field != null)
      return field;
    if (openXmlParentElement == null)
      return default;

    var result = OpenXmlModelConverter.ConvertFrom<ModelType, OpenXmlType>(openXmlParentElement.Elements<OpenXmlType>()
      .FirstOrDefault());
    field = result;
    return result;
  }

  /// <summary>
  /// Gets a collection of elements of the specified OpenXmlType from OpenXmlCompositeElement and converts them to ModelType.
  /// </summary>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <typeparam name="OpenXmlType">Type of the OpenXml element to find.</typeparam>
  /// <param name="field">A reference to the field to be read. If the field is not null, its value will be returned first.</param>
  /// <param name="openXmlParentElement">Composite element to search for the specified OpenXmlType.</param>
  /// <returns>The collection of elements of the specified OpenXmlType converted to ModelType, or null if not found.</returns>
  protected ModelType? GetElementCollection<ModelType, OpenXmlType>(ref ModelType? field,
    DX.OpenXmlCompositeElement? openXmlParentElement)
    where OpenXmlType : DX.OpenXmlElement
  {
    if (field != null)
      return field;
    if (openXmlParentElement == null)
      return default;

    var result = OpenXmlModelConverter.ConvertFrom<ModelType, OpenXmlType>(openXmlParentElement.Elements<OpenXmlType>());
    field = result;
    return result;
  }

  /// <summary>
  /// Gets or creates the first element of the specified OpenXmlType from OpenXmlCompositeElement and converts it to ModelType.
  /// </summary>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <typeparam name="OpenXmlType">Type of the OpenXml element to find.</typeparam>
  /// <param name="openXmlParentElement">Composite element to search for the specified OpenXmlType.</param>
  /// <returns>The element of the specified OpenXmlType converted to ModelType.</returns>
  protected ModelType GetOrCreateElement<ModelType, OpenXmlType>(DX.OpenXmlCompositeElement? openXmlParentElement)
    where ModelType : ModelElement<OpenXmlType>
    where OpenXmlType : DX.OpenXmlElement
  {
    var openXmlElement = openXmlParentElement?.Elements<OpenXmlType>().FirstOrDefault();
    if (openXmlElement == null)
    {
      openXmlElement = Activator.CreateInstance<OpenXmlType>();
      openXmlParentElement?.AppendChild(openXmlElement);
    }
    var modelValue = OpenXmlModelConverter.ConvertFrom<ModelType, OpenXmlType>(openXmlElement)!;
    if (modelValue is ModelElement modelElement)
      modelElement.Parent = this;
    if (modelValue is IUpdatableElement updatable)
      updatable.SetBackstageObject(openXmlElement);
    return modelValue;
  }



  /// <summary>
  /// Convert an object of the OpenXmlElement property to ModelType.
  /// </summary>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <param name="field">A reference to the field to be read. If the field is not null, its value will be returned first.</param>
  /// <param name="openXmlElement">The OpenXml element associated with the property.</param>
  /// <param name="propertyName">The name of the property associated with the value.</param>
  /// <returns>The converted model value, or null if the OpenXml value is null.</returns>
  protected ModelType? GetProperty<ModelType>(ref ModelType? field, DX.OpenXmlElement? openXmlElement, string propertyName) where ModelType : class
  {
    if (openXmlElement == null)
      return null;

    var valProperty = openXmlElement.GetType()?.GetProperty(propertyName);
    if (valProperty != null)
    {
      var valValue = valProperty.GetValue(openXmlElement);
      if (valValue != null)
        return GetProperty<ModelType>(ref field, valValue);
    }
    return null;
  }

  /// <summary>
  /// Convert an object of the OpenXmlElement property to ModelType.
  /// </summary>
  /// <param name="field">A reference to the field to be read. If the field is not null, its value will be returned first.</param>
  /// <param name="openXmlElement">The OpenXml element associated with the property.</param>
  /// <param name="propertyName">The name of the property associated with the value.</param>
  /// <returns>The converted model value, or null if the OpenXml value is null.</returns>
  protected string? GetStringProperty(ref String? field, DX.OpenXmlElement? openXmlElement, string propertyName)
  {
    if (openXmlElement == null)
      return null;

    var valProperty = openXmlElement.GetType()?.GetProperty(propertyName);
    if (valProperty != null)
    {
      var valValue = valProperty.GetValue(openXmlElement);
      if (valValue != null)
        return GetProperty(ref field, valValue);
    }
    return null;
  }
  /// <summary>
  /// Convert a value of the OpenXml value to ModelType.
  /// </summary>
  /// <param name="field">A reference to the field to be updated. The field will be set to the converted value if the OpenXml value is not null.</param>
  /// <param name="openXmlValue">The OpenXml value to convert.</param>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <returns>The converted model value, or null if the OpenXml value is null.</returns>
  protected ModelType? GetProperty<ModelType>(ref ModelType? field, object? openXmlValue) where ModelType: class
  {
    if (field != null)
      return field;
    if (openXmlValue == null)
      return null;

    var modelValue = OpenXmlModelConverter.ConvertFrom(openXmlValue, typeof(ModelType));
    if (modelValue is ModelElement modelElement)
      modelElement.Parent = this;
    if (modelValue is IUpdatableElement updatable)
      updatable.SetBackstageObject(openXmlValue);
    field = (ModelType?)modelValue;
    return (ModelType?)modelValue;
  }

  /// <summary>
  /// Convert a value of the OpenXmlElement property to ModelType.
  /// </summary>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <param name="field">A reference to the field to be updated. The field will be set to the converted value if the OpenXml value is not null.</param>
  /// <param name="openXmlElement">The OpenXml element associated with the property.</param>
  /// <param name="propertyName">The name of the property associated with the value.</param>
  /// <returns>The converted model value, or null if the OpenXml value is null.</returns>
  protected ModelType? GetValueProperty<ModelType>(ref ModelType? field,
    DX.OpenXmlElement? openXmlElement, string propertyName) where ModelType : struct
  {
    if (field != null)
      return field;
    if (openXmlElement == null)
      return null;

    var valProperty = openXmlElement.GetType()?.GetProperty(propertyName);
    if (valProperty != null)
    {
      var valValue = valProperty.GetValue(openXmlElement);
      if (valValue != null)
        return GetValueProperty(ref field, valValue);
    }
    return null;
  }

  /// <summary>
  /// Convert a value of the OpenXml value to ModelType.
  /// </summary>
  /// <param name="field">A reference to the field to be updated. The field will be set to the converted value if the OpenXml value is not null.</param>
  /// <param name="openXmlValue">The OpenXml value to convert.</param>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <returns>The converted model value, or null if the OpenXml value is null.</returns>
  protected ModelType? GetValueProperty<ModelType>(ref ModelType? field, object? openXmlValue) where ModelType: struct
  {
    if (field != null)
      return field;
    if (openXmlValue == null)
      return null;

    var modelValue = SimpleValueConverter.ConvertFrom(openXmlValue, typeof(ModelType));
    field = (ModelType?)modelValue; 
    return (ModelType?)modelValue;
  }

  /// <summary>
  /// Convert a value of the OpenXml value to ModelType.
  /// </summary>
  /// <param name="field">The field to be updated with the converted value.</param>
  /// <param name="openXmlValue">The OpenXml value to convert.</param>
  /// <returns>The converted model value, or null if the OpenXml value is null.</returns>
  protected string? GetStringProperty(ref string? field, object? openXmlValue)
  {
    if (field != null)
      return field;
    if (openXmlValue == null)
      return null;

    var modelValue = StringConverter.ConvertFrom(openXmlValue);
    field = (string?)modelValue;
    return (string?)modelValue;
  }

  /// <summary>
  /// Updates the specified field with a new value and raises a property change notification if the value has changed.
  /// </summary>
  /// <remarks>This method is typically used in property setters to implement the INotifyPropertyChanged
  /// pattern. The property change notification is only raised if the field value actually changes.</remarks>
  /// <param name = "field">A reference to the field to be updated. The field will be set to <paramref name = "value"/> if its current value
  /// is not equal to <paramref name = "value"/>.</param>
  /// <param name = "value">The new value to assign to the field. If the value differs from the current field value, the field is updated and
  /// a property change notification is triggered.</param>
  /// <param name = "propertyName">The name of the property associated with the field. Used to identify which property has changed when raising the
  /// notification.</param>
  protected void UpdateField<FieldType>(ref FieldType? field, FieldType? value, [CallerMemberName] string propertyName = "")
  {
    object? newValue = value;
    if (newValue is string stringValue && stringValue.Length == 0)
      newValue = (string?)null;
    if (!Equals(field, newValue))
    {
      var oldValue = field;
      if (field is IChildItem oldChild && oldChild.Parent == this)
        oldChild.SetParent(null);
      DXPP.WordprocessingDocument? oldWordprocessingDocument = null;
      if (field is IWordprocessingDocumentAware oldWDAValue && oldWDAValue.WordprocessingDocument != null)
      {
        oldWordprocessingDocument = oldWDAValue.WordprocessingDocument;
        oldWDAValue.Detach();
      }
      else
        oldWordprocessingDocument = (this as IWordprocessingDocumentAware)?.WordprocessingDocument;

      field = (FieldType?)newValue;
      if (field is IChildItem newChild && newChild.Parent == null)
        newChild.SetParent(this);
      if (!IsLoading && newValue is IWordprocessingDocumentAware newWDAValue && oldWordprocessingDocument != null)
        newWDAValue.AttachAndUpdate(oldWordprocessingDocument);
      if (newValue is INotifyCollectionChanged collection)
        collection.CollectionChanged += ChildCollectionChanged;
      if (newValue is INotifyPropertyChanged notificator)
        notificator.PropertyChanged += ChildPropertyChanged;
      if (newValue is INotificationSource source)
        source.PropertyName = propertyName;
      if (IsNotificationEnabled)
        NotifyPropertyChanged(propertyName, oldValue, newValue);

      if (!IsLoading)
      {
        if (this is IWordprocessingDocumentAware wordprocessingDocumentAware)
        {
          var wordprocessingDocument = wordprocessingDocumentAware.WordprocessingDocument;
          if (wordprocessingDocument != null)
          {
            wordprocessingDocumentAware.AttachAndUpdate(wordprocessingDocument);
          }
        }
        var backstageObject = GetBackstageObject("UpdateField");
        if (backstageObject != null)
        {
          var propertyInfo = this.GetType().GetProperty(propertyName);
          if (propertyInfo != null)
          {
            var modelPropertyInfo = this.GetType().GetModelPropertyInfo(propertyInfo.Name);
            if (modelPropertyInfo == null)
              return;
            DiagnosticTools.CountDirectCall(typeof(ModelElement), "TryUpdateModelProperty", $"Updating {propertyName}");
            OpenXmlModelConverter.TryUpdateModelProperty(this, modelPropertyInfo, backstageObject,
              backstageObject.GetType(), newValue);
          }
        }
      }
    }
  }
  /// <summary>
  /// Updates the specified field with a new value and raises a property change notification if the value has changed.
  /// </summary>
  /// <remarks>This method is typically used in property setters to implement the INotifyPropertyChanged
  /// pattern. The property change notification is only raised if the field value actually changes.</remarks>
  /// <param name = "fieldValue">A reference to the field to be updated. The field will be set to <paramref name = "newValue"/> if its current value
  /// is not equal to <paramref name = "newValue"/>.</param>
  /// <param name = "newValue">The new value to assign to the field. If the value differs from the current field value, the field is updated and
  /// a property change notification is triggered.</param>
  /// <param name = "propertyName">The name of the property associated with the field. Used to identify which property has changed when raising the
  /// notification.</param>
  protected void UpdateStringField(ref string? fieldValue, string? newValue, [CallerMemberName] string propertyName = "")
  {
    if (newValue is string stringValue && stringValue.Length == 0)
      newValue = null;
    if (!Equals(fieldValue, newValue))
    {
      var oldValue = fieldValue;

      fieldValue = newValue;
      if (IsNotificationEnabled)
        NotifyPropertyChanged(propertyName, oldValue, newValue);
    }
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
    get => _IsNotificationEnabled ?? Parent is INotificationSource parentSource && parentSource.IsNotificationEnabled ||
      Collection is INotificationSource collectionSource && collectionSource.IsNotificationEnabled;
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
        modelType.GetProperty("KnownProperties", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as
          KnownProperties;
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
  /// Loads data into the current model element from an external source. This method is intended to be overridden in derived classes to implement specific data loading logic. The base implementation throws a NotImplementedException, indicating that derived classes must provide their own implementation.
  /// </summary>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  /// <exception cref="NotImplementedException"></exception>
  public virtual bool LoadBackstageData(object? context)
  {
    var updatedObject = ((IUpdatableElement)this).GetBackstageObject();
    if (updatedObject != null)
    {
      return LoadData(updatedObject, context);
    }
    return false;
  }

  /// <summary>
  /// Attempts to load data into the current model element from the specified Open XML object.
  /// This method calls the LoadData method and returns its result, allowing for a more flexible approach to data loading that can be overridden in derived classes.
  /// </summary>
  /// <param name="openXmlObject">The Open XML object to load data from.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  public virtual bool TryLoadData(object openXmlObject, object? context) => LoadData(openXmlObject, context);

  /// <summary>
  /// This method wraps the virtual LoadData method to be called on initialization of the model element. 
  /// </summary>
  /// <param name="openXmlElement">The Open XML element to load data from.</param>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  public bool LoadDataOnInit(DX.OpenXmlElement openXmlElement)
  {
    return LoadData(openXmlElement, "Init");
  }

  /// <summary>
  /// Populates the current model element's properties with values from the specified Open XML element.
  /// </summary>
  /// <remarks>This method maps properties from the provided Open XML element to the corresponding properties of
  /// the model element. Only writable properties are updated. Override this method in a derived class to customize the
  /// data loading behavior.</remarks>
  /// <param name = "openXmlObject">The Open XML element or other object containing the data to load into the model element.
  /// Must be compatible with the current model element type.</param>
  /// <param name="context"></param>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  public virtual bool LoadData(object openXmlObject, object? context)
  {
    if (IsLoaded)
      return false;
    SetIsLoading(true);
    SetBackstageObject(openXmlObject);
    OpenXmlModelConverter.LoadData(this, openXmlObject);
    SetIsLoading(false);
    SetIsLoaded(true);
    return true;
  }


  /// <summary>
  /// Updates the current model element's data in an external source. This method is intended to be overridden in derived classes to implement specific data updating logic. The base implementation throws a NotImplementedException, indicating that derived classes must provide their own implementation.
  /// </summary>
  /// <returns>True if the data was successfully updated; otherwise, false.</returns>
  public virtual bool UpdateBackstageObject(object? context)
  {
    var updatedObject = ((IUpdatableElement)this).GetBackstageObject();
    if (updatedObject != null)
    {
      UpdateData(updatedObject, context);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Updates the specified Open XML element with the current values of this model's public properties.
  /// </summary>
  /// <remarks>This method maps each public property of the model to a corresponding property on the Open XML
  /// element and sets its value. Derived classes can override this method to customize the update behavior. The method
  /// does not perform validation on the Open XML element; callers should ensure it is compatible with the model
  /// type.</remarks>
  /// <param name = "openXmlObject">The Open XML element or other object to update with property values from this model.
  ///   Must not be null.</param>
  /// <param name="context">An optional context object that can be used to pass additional information for the update operation.</param>
  public virtual bool UpdateData(object openXmlObject, object? context)
  {
    var openXmlType = openXmlObject.GetType();
    var result = OpenXmlModelConverter.UpdateData(this, openXmlObject, openXmlType);
    DiagnosticTools.CountDirectCall(typeof(ModelElement), "TryUpdateModelProperty", $"Updating {openXmlType.Name}");
    return result;
  }

  /// <summary>
  /// Updates the value of the specified property in the underlying Open XML element, if it is available.
  /// </summary>
  /// <remarks>If the underlying Open XML element is not available, no update is performed. This method does not
  /// throw an exception if the property or element is missing.</remarks>
  /// <param name = "propertyName">The name of the property to update. This value cannot be null.</param>
  /// <param name="context">An optional context object that can be used to pass additional information for the update operation.</param>
  public virtual void UpdatePropertyData(string propertyName, object? context)
  {
    var updatableObject = ((IUpdatableElement)this).GetBackstageObject();
    if (updatableObject == null)
      return;

    var modelProperty = this.GetType().GetModelPropertyInfo(propertyName);
    if (modelProperty == null)
      return;

    var openXmlType = updatableObject.GetType()!;
    var openXmlProperty = OpenXmlPropertyMap.GetOpenXmlProperty(modelProperty.PropertyInfo, openXmlType);
    if (openXmlProperty == null)
      return;

    OpenXmlModelConverter.TryUpdateOpenXmlProperty(this, modelProperty, updatableObject, openXmlProperty);
  }

  ///// <summary>
  ///// Gets a dictionary of type features for the current model element type. The keys are Type objects representing the feature types, and the values are objects representing the feature instances. This dictionary can be used to store and retrieve additional metadata or behavior associated with specific types in the model.
  ///// </summary>
  //public static Dictionary<Type, IFeatureCollection> TypeFeatures = new Dictionary<Type, IFeatureCollection>();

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
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// </summary>
  public object? BackstageObject
  {
    get => _BackstageObject;
    set => _BackstageObject = value;
  }

  private object? _BackstageObject;

  /// <summary>
  /// Gets the underlying Open XML element in the specified context.
  /// This method returns the object that represents the data source for this model,
  /// which may be an OpenXmlElement or another type of object.
  /// If no updatable element is associated with this model, the method returns null.
  /// Interpretation of the context parameter is implementation-specific and may be used to determine which updatable element to return.
  /// </summary>
  /// <param name="context">The context in which to retrieve the updatable element.</param>
  /// <returns></returns>
  public virtual DX.OpenXmlElement? GetBackstageElement([CallerMemberName] string context = "") => null;

  /// <summary>
  /// Gets the underlying Open XML element in the specified context.
  /// This method returns the object that represents the data source for this model,
  /// which may be an OpenXmlElement or another type of object.
  /// If no updatable element is associated with this model, the method returns null.
  /// Interpretation of the context parameter is implementation-specific and may be used to determine which updatable element to return.
  /// </summary>
  /// <param name="context">The context in which to retrieve the updatable element.</param>
  /// <returns>The underlying Open XML element or other object that represents the data source for this model, or null if no updatable element is associated.</returns>
  public virtual object? GetBackstageObject([CallerMemberName] string context = "") =>  _BackstageObject;

  /// <summary>
  /// Parent object that contains this item.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public object? Parent { [DebuggerStepThrough] get; private set; }

  /// <summary>
  /// Sets the parent object that contains this item. This method is used to establish a parent-child relationship between model elements. The parent can be any object, and it is typically another model element or a collection that contains this item.
  /// </summary>
  /// <param name="parent"></param>
  public void SetParent(object? parent) => Parent = parent;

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
        foreach (var prop in this.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
          try
          {
            if (prop.GetIndexParameters().Length == 0 && prop.CanWrite)
              if (prop.GetValue(this) is IModifiable modifiableChild)
                modifiableChild.SetIsModified(IsModified);
          }
          catch (Exception ex)
          {
            Debug.WriteLine(
              $"Error setting IsModified for property '{prop.Name}' of type '{this.GetType().Name}': {ex.Message}");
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
  public bool IsLoading => _IsLoading ?? (Parent is ILoadable loadableParent && loadableParent.IsLoading);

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
    foreach (var modelPropertyInfo in this.GetType().GetModelPropertiesInfo().Properties)
    {
      if (modelPropertyInfo.IsDataMember || modelPropertyInfo.IsContentProperty)
      {
        var prop = modelPropertyInfo.PropertyInfo;
        var value = prop.GetValue(this);
        if (value != null)
        {
          if (value is string strValue)
          {
            if (!string.IsNullOrEmpty(strValue))
              return false;
          }
          else if (value is IEmptyCheckable emptyCheckValue)
          {
            if (!emptyCheckValue.IsEmpty())
              return false;
          }
          else if (value is IEnumerable enumerableValue)
          {
            foreach (var item in enumerableValue)
            {
              if (item != null)
                return false;
            }
          }
          else
            return false;
        }
      }
    }
    return true;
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
  ///   The WordprocessingDocument instance to which this model element is attached, or null if not attached.
  ///   This property resolves the document context by checking the current element, its collection, or its parent.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public virtual DXPP.WordprocessingDocument? WordprocessingDocument
  {
    //[DebuggerStepThrough]
    get
    {
      if (_WordprocessingDocument != null)
      {
        return _WordprocessingDocument;
      }

      if (Collection is IWordprocessingDocumentAware collectionAware)
      {
        var result = collectionAware.WordprocessingDocument;
        return result;
      }
      if (Parent is IWordprocessingDocumentAware parentAware)
      {
        var result = parentAware.WordprocessingDocument;
        return result;
      }
      return null;
    }

    [DebuggerStepThrough]
    protected set => _WordprocessingDocument = value;
  }
  private DXPP.WordprocessingDocument? _WordprocessingDocument;

  /// <summary>
  ///   Attaches this model element to the specified WordprocessingDocument.
  /// </summary>
  /// <param name = "wordprocessingDocument">The WordprocessingDocument to attach to.</param>
  public virtual void Attach(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    WordprocessingDocument = wordprocessingDocument;
  }

  /// <summary>
  ///   Attaches this model element to the specified WordprocessingDocument and loads data from the document's package properties or OpenXml part.
  /// </summary>
  /// <param name = "wordprocessingDocument">The WordprocessingDocument to attach to and load data from.</param>
  public virtual void AttachAndLoad(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    Attach(wordprocessingDocument);
    LoadBackstageData("AttachAndLoad");
  }

  /// <summary>
  ///   Attaches this model element to the specified WordprocessingDocument and updates the document's package properties or OpenXml part with current data.
  /// </summary>
  /// <param name = "wordprocessingDocument">The WordprocessingDocument to attach to and update.</param>
  public virtual void AttachAndUpdate(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    Attach(wordprocessingDocument);
    UpdateBackstageObject("AttachAndUpdate");
  }

  /// <summary>
  ///   Detaches this model element from the attached document, clearing the underlying OpenXml element reference.
  ///   After detaching, further access to OpenXml properties is not possible until re-attached.
  /// </summary>
  public virtual void Detach()
  {
    WordprocessingDocument = null;
    SetBackstageObject(null, "Detach");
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