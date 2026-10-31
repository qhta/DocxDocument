using DocumentModel.BaseConverters;

using StringConverter = DocumentModel.OpenXml.StringConverter;

#pragma warning disable CS0659
namespace DocumentModel;

/// <summary>
/// Base class for all model elements, providing property change notification support.
/// </summary>
public abstract partial class ModelElement
{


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
  /// <param name="defaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>A Guid object if the OpenXml element contains a valid GUID string and the model type is Guid; otherwise, null.</returns>
  private static object? ConvertGuidFromOpenXml(object? openXmlElement, Type modelType, string? defaultValue)
  {
    if (modelType == typeof(Guid))
    {
      if (openXmlElement is DX.StringValue stringValue)
      {
        if (Guid.TryParse(stringValue.Value, out var guid))
          return guid;
      }
      return SimpleValueConverter.ConvertFrom(openXmlElement, modelType, defaultValue);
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
  /// <param name="defaultValue">Default OpenXmlValue string suppressed in the target element</param>
  /// <returns>An instance of <see cref = "DX.StringValue"/> containing the uppercase, bracketed string representation of the <see 
  ///cref = "Guid"/> if conversion is successful; otherwise, <see langword="null"/>.</returns>
  private static object? ConvertToGuidOpenXml(object? modelObject, Type openXmlType, string? defaultValue)
  {
    if (modelObject is Guid guid)
    {
      if (openXmlType == typeof(DX.StringValue))
      {
        var text = guid.ToString("B").ToUpper();
        return new DX.StringValue(text);
      }
      return SimpleValueConverter.ConvertTo(modelObject, openXmlType, defaultValue);
    }
    return null;
  }

  /// <summary>
  /// Gets the first element of the specified OpenXmlType from OpenXmlCompositeElement and converts it to ModelType.
  /// </summary>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <param name="field">A reference to the field to be read. If the field is not null, its value will be returned first.</param>
  /// <param name="openXmlParentElement">Composite element to search for the specified OpenXmlType.</param>
  /// <param name="defaultValue">Default OpenXmlValue string used when no value is provided</param>
  /// <param name="openXmlTypes">An array of OpenXml types to search for. </param>
  /// <returns>The first element of the specified OpenXmlType converted to ModelType, or null if not found.</returns>
  private ModelType? GetElement<ModelType>(ref ModelType? field,
    DX.OpenXmlElement? openXmlParentElement, string? defaultValue, params Type[] openXmlTypes)
  {
    if (field != null)
      return field;
    if (openXmlParentElement == null)
      return default;

    var modelType = typeof(ModelType).GetNotNullableType();
    foreach (var openXmlType in openXmlTypes)
    {
      var openXmlElement = openXmlParentElement.ChildElements.FirstOrDefault(item => item.GetType() == openXmlType);
      if (openXmlElement != null)
      {
        if (openXmlType==typeof(DXW.VerticalMerge))
          Debug.Assert(true);
        var currentModelType = modelType;
        if (modelType.IsAbstract)
          currentModelType = OpenXmlElementMapper.GetModelElementType(openXmlElement.GetType());
        if (currentModelType == null)
          continue;
        var result = (ModelType?)OpenXmlModelConverter.ConvertFrom(openXmlElement, currentModelType, defaultValue);
        field = result;
        return result;
      }
    }
    return default;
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
    DX.OpenXmlElement? openXmlParentElement)
    where ModelType : IList, new()
    where OpenXmlType : DX.OpenXmlElement
  {
    if (field != null)
      return field;
    if (openXmlParentElement == null)
      return default;

    var openXmlElements = openXmlParentElement.Elements<OpenXmlType>().ToArray();
    if (!openXmlElements.Any())
      return default;

    var modelTypeInterface =
      typeof(ModelType).GetInterfaces().FirstOrDefault(intf => intf.Name.StartsWith("ICollection`"));
    if (modelTypeInterface == null)
      throw new InvalidOperationException("ModelType does not implement ICollection<>");

    var modelItemType = modelTypeInterface.GenericTypeArguments.FirstOrDefault();
    if (modelItemType == null)
      throw new InvalidOperationException("ModelType does not have a generic type argument");
    var result = Activator.CreateInstance<ModelType>();
    if (result is ILoadable loadable)
      loadable.SetBackstageObject(openXmlParentElement);

    foreach (var openXmlElement in openXmlElements)
    {
      var modelElement = OpenXmlModelConverter.ConvertFrom(openXmlElement, modelItemType, null);
      if (modelElement != null)
        result.Add(modelElement);
    }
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
  /// Gets a property of the specified name from the specified OpenXmlElement and converts it to ModelType. If the field is already set, its value is returned directly. If the OpenXmlElement is null or the property is not found, null is returned. Otherwise, the property value is converted to the specified ModelType and stored in the field.
  /// </summary>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <param name="field">A reference to the field to be read. If the field is not null, its value will be returned first.</param>
  /// <param name="callerName">The name of the calling member. Absolutely needed to get ModelPropertyInfo.</param>
  /// <returns>The converted model value, or null if the OpenXml value is null.</returns>
  protected ModelType? GetProperty<ModelType>(ref ModelType? field, [CallerMemberName] string callerName = "")
  {
    if (field != null)
      return field;
    object? result = null;

    var openXmlElement = GetBackstageObject(false) as DX.OpenXmlElement;
    if (openXmlElement == null)
      return (ModelType?)result;

    var thisType = this.GetType();
    var modelPropertyInfo = thisType.GetModelPropertyInfo(callerName);
    if (modelPropertyInfo == null)
      throw new InvalidOperationException($"Model property info for '{callerName}' not found in type '{thisType.FullName}'.");

    //if (OpenXmlModelConverter.LoadProperty(this, modelPropertyInfo, openXmlElement))
    //  return (ModelType?)field;

    //if (modelPropertyInfo.LoadMethod!=null)
    //  return (ModelType?)modelPropertyInfo.LoadMethod.Invoke(this, [openXmlElement]);
    var openXmlPropertyName = modelPropertyInfo.OpenXmlPropertyName;
    if (openXmlPropertyName == null)
    {
      var openXmlElementTypes = modelPropertyInfo.OpenXmlElementTypes;
      if (openXmlElementTypes != null)
      {
        return GetElement(ref field, openXmlElement, modelPropertyInfo.OpenXmlDefaultValue, openXmlElementTypes);
      }
      var openXmlAttributeName = modelPropertyInfo.OpenXmlAttributeName;
      if (openXmlAttributeName != null)
        return GetAttribute(ref field, openXmlElement, openXmlAttributeName, modelPropertyInfo.OpenXmlDefaultValue);

    }
    if (openXmlPropertyName!=null)
    {
      var openXmlType = openXmlElement.GetType();

      var valProperty = openXmlType.GetProperty(openXmlPropertyName);
      if (valProperty != null)
      {

        var valValue = valProperty.GetValue(openXmlElement);
        if (valValue != null)
        {
          field = GetValue(ref field, valValue);
          return field;
        }
      }
    }
    //var loadPropertyMethod = modelPropertyInfo.LoadMethod;
    //if (loadPropertyMethod != null)
    //{
    //  var loadResult = loadPropertyMethod.Invoke(this, [openXmlElement]);
    //  if (loadResult is ModelType modelValue)
    //  {
    //    field = modelValue;
    //    return modelValue;
    //  }
    //}
    return (ModelType?)result;
  }


  /// <summary>
  /// Gets a property value of the specified name from the specified Xml attribute and converts it to ModelType.
  /// If the field is already set, its value is returned directly. If the OpenXmlElement is null or the property is not found, null is returned. Otherwise, the property value is converted to the specified ModelType and stored in the field.
  /// </summary>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <param name="field">A reference to the field to be updated. The field will be set to the converted value if the OpenXml value is not null.</param>
  /// <param name="openXmlElement">The OpenXmlElement from which to get the attribute value.</param>
  /// <param name="openXmlAttributeName">The name of the OpenXml attribute to get the value from.</param>
  /// <param name="defaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>The converted model value, or null if the OpenXml value is null.</returns>
  private ModelType? GetAttribute<ModelType>(ref ModelType? field, DX.OpenXmlElement openXmlElement, 
    string openXmlAttributeName, string? defaultValue)
  {
    if (field != null)
      return field;
    var ss = openXmlAttributeName.Split(':');
    var ns = OpenXmlNamespaces.Namespaces[ss[0]];
    var attributes = openXmlElement.GetAttributes();

    var openXmlAttribute = attributes.FirstOrDefault(attr => attr.LocalName == ss[1] && attr.NamespaceUri == ns);
    var openXmlAttributeValue = openXmlAttribute.Value;
    if (!string.IsNullOrEmpty(openXmlAttributeValue))
    {
      var modelValue = SimpleValueConverter.ConvertFrom(openXmlAttributeValue, typeof(ModelType), defaultValue);
      field = (ModelType?)modelValue;
      return (ModelType?)modelValue;
    }
    object? result = null;
    return (ModelType?)result;
  }

  /// <summary>
  /// Gets a property value from an OpenXml value, converting it if necessary. If the field is already set, its value is returned directly. If the OpenXml value is null, null is returned. Otherwise, the OpenXml value is converted to the specified ModelType and stored in the field.
  /// </summary>
  /// <param name="field">A reference to the field to be updated. The field will be set to the converted value if the OpenXml value is not null.</param>
  /// <param name="openXmlValue">The OpenXml value to convert.</param>
  /// <typeparam name="ModelType">Type of the output model value</typeparam>
  /// <returns>The converted model value, or null if the OpenXml value is null.</returns>
  protected ModelType? GetValue<ModelType>(ref ModelType? field, object? openXmlValue)
  {
    if (field != null)
      return field;

    if (openXmlValue == null)
    {
      object? result = null;
      return (ModelType?)result;
    }
    var modelValue = OpenXmlModelConverter.ConvertFrom(openXmlValue, typeof(ModelType));
    if (modelValue is ModelElement modelElement)
      modelElement.Parent = this;
    if (modelValue is IUpdatableElement updatable)
      updatable.SetBackstageObject(openXmlValue);
    field = (ModelType?)modelValue;
    return (ModelType?)modelValue;
  }

  /// <summary>
  /// Updates the specified field with a new value and raises a property change notification if the value has changed.
  /// If the model element is not currently loading, the method also attempts to update the corresponding property in the underlying OpenXml element, if available.
  /// </summary>
  /// <remarks>This method is typically used in property setters to implement the INotifyPropertyChanged
  /// pattern. The property change notification is only raised if the field value actually changes.</remarks>
  /// <param name = "field">A reference to the field to be updated. The field will be set to <paramref name = "value"/> if its current value
  /// is not equal to <paramref name = "value"/>.</param>
  /// <param name = "value">The new value to assign to the field. If the value differs from the current field value, the field is updated and
  /// a property change notification is triggered.</param>
  /// <param name = "propertyName">The name of the property associated with the field. Used to identify which property has changed when raising the
  /// notification.</param>
  protected void SetProperty<FieldType>(ref FieldType? field, FieldType? value, [CallerMemberName] string propertyName = "")
  {
    object? newValue = value;
    if (newValue is string stringValue && stringValue.Length == 0)
      newValue = (string?)null;
    //if (!Equals(field, newValue))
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
      if (field is ModelElement newChild && newChild.Parent == null)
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
        if (this is DMD.ColorType)
          Debug.Assert(true);
        if (this is DMD.SchemeColorDef)
          Debug.Assert(true);
        var backstageObject = GetBackstageObject(false,"SetProperty");
        if (backstageObject != null)
        {
          var propertyInfo = this.GetType().GetProperty(propertyName);
          if (propertyInfo != null)
          {
            var modelPropertyInfo = this.GetType().GetModelPropertyInfo(propertyInfo.Name);
            if (modelPropertyInfo == null)
              return;
            //DiagnosticTools.CountDirectCall(typeof(ModelElement), "TryUpdateModelProperty", $"Updating {propertyName}");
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
  protected void SetProperty(ref string? fieldValue, string? newValue, [CallerMemberName] string propertyName = "")
  {
    if (propertyName == "AttachedSchemas")
      Debug.Assert(true);
    //if (newValue is string stringValue && stringValue.Length == 0)
    //  newValue = null;
    if (!Equals(fieldValue, newValue))
    {
      var oldValue = fieldValue;

      fieldValue = newValue;
      if (IsNotificationEnabled)
        NotifyPropertyChanged(propertyName, oldValue, newValue);
      var backstageObject = GetBackstageObject(false,"SetProperty");
      if (backstageObject != null)
      {
        var propertyInfo = this.GetType().GetProperty(propertyName);
        if (propertyInfo != null)
        {
          var modelPropertyInfo = this.GetType().GetModelPropertyInfo(propertyInfo.Name);
          if (modelPropertyInfo == null)
            return;
          //DiagnosticTools.CountDirectCall(typeof(ModelElement), "TryUpdateModelProperty", $"Updating {propertyName}");
          OpenXmlModelConverter.TryUpdateModelProperty(this, modelPropertyInfo, backstageObject,
            backstageObject.GetType(), newValue);
        }
      }
    }
  }

  /// <summary>
  /// Loads data into the current model element from an external source. This method is intended to be overridden in derived classes to implement specific data loading logic. The base implementation throws a NotImplementedException, indicating that derived classes must provide their own implementation.
  /// </summary>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  /// <exception cref="NotImplementedException"></exception>
  public virtual bool LoadBackstageData(object? context)
  {
    var updatedObject = ((IUpdatableElement)this).GetBackstageObject(true);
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
    SetIsLoaded(false);
    SetBackstageObject(openXmlObject);
    OpenXmlModelConverter.LoadData(this, openXmlObject);
    SetIsLoading(false);
    SetIsLoaded(true);
    return true;
  }

  /// <summary>
  /// Specifies whether the element is updated now
  /// </summary>
  public bool IsUpdating { get; private set; }

  /// <summary>
  /// Sets IsUpdating value;
  /// </summary>
  public void SetIsUpdating(bool value) => IsUpdating = value;


  /// <summary>
  /// Specifies whether the element has been updated now
  /// </summary>
  public bool IsUpdated { get; private set; }

  /// <summary>
  /// Sets IsUpdated value;
  /// </summary>
  public void SetIsUpdated(bool value) => IsUpdated = value;

  /// <summary>
  /// Updates the current model element's data in an external source. This method is intended to be overridden in derived classes to implement specific data updating logic. The base implementation throws a NotImplementedException, indicating that derived classes must provide their own implementation.
  /// </summary>
  /// <returns>True if the data was successfully updated; otherwise, false.</returns>
  public virtual bool UpdateBackstageObject(object? context=null)
  {
    var updatedObject = ((IUpdatableElement)this).GetBackstageObject(true);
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
    if (IsUpdating)
      return false;
    SetIsUpdating(true);
    SetIsUpdated(false);
    var openXmlType = openXmlObject.GetType();
    var result = OpenXmlModelConverter.UpdateData(this, openXmlObject, openXmlType);
    SetIsUpdating(false);
    SetIsUpdated(true);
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
    var updatableObject = ((IUpdatableElement)this).GetBackstageObject(true);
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
    //Console.WriteLine($"Detaching {this}");
    WordprocessingDocument = null;
    SetBackstageObject(null, "Detach");
  }

}