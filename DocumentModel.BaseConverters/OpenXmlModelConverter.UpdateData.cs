namespace DocumentModel.OpenXml;

/// <summary>
/// Provides conversion methods for complex types between model objects and Open XML types.
/// </summary>
public static partial class OpenXmlModelConverter
{
  /// <summary>
  /// Updates data in the specified Open XML element based on the provided model object. This method synchronizes the properties of the model object with the corresponding properties of the Open XML element.
  /// </summary>
  /// <param name="modelObject">The model object whose properties will be updated based on the Open XML element. Cannot be null.</param>
  /// <param name="openXmlObject">The Open XML element or other object containing the data to synchronize with the model object. Cannot be null.</param>
  /// <param name="openXmlType">The type of the Open XML element used to determine property mapping.
  /// If null then type of <paramref name="openXmlObject"/> will be used.</param>
  /// <returns>true if the <paramref name="openXmlObject"/> was successfully updated; otherwise, false.</returns>
  public static bool TryUpdateData
    (object modelObject, object openXmlObject, Type? openXmlType = null)
  {
    var modelType = modelObject.GetType();
    if (modelType == typeof(string))
      return false;

    if (openXmlType == null)
      openXmlType = openXmlObject.GetType();
    if (TryUpdateUsingTypeUpdateDataMethod(modelObject, openXmlObject, openXmlType, modelType))
      return true;

    bool done = false;
    if (TryUpdateModelProperties(modelObject, openXmlObject, openXmlType, modelType))
      done = true;
    if (TryUpdateUsingOpenXmlItemAttribute(modelObject, openXmlObject, modelType))
    {
      done = true;
    }
    return done;
  }

  /// <summary>
  /// Attempts to update the specified Open XML element using the provided model object if the model type is decorated
  /// with the OpenXmlItemAttribute.
  /// </summary>
  /// <remarks>This method performs the update only if the openXmlObject is of type DX.OpenXmlElement and the
  /// modelType has the OpenXmlItemAttribute applied.</remarks>
  /// <param name="modelObject">The model object that contains the data to update the Open XML element.</param>
  /// <param name="openXmlObject">The Open XML element to be updated based on the model object.</param>
  /// <param name="modelType">The type of the model object, which is checked for the presence of the OpenXmlItemAttribute.</param>
  /// <returns>true if the <paramref name="openXmlObject  "/> was successfully updated; otherwise, false.</returns>
  private static bool TryUpdateUsingOpenXmlItemAttribute
    (object modelObject, object openXmlObject, Type modelType)
  {
    if (openXmlObject is DX.OpenXmlCompositeElement openXmlElement &&
        ModelTypeMapping.HasOpenXmlItemAttribute(modelType))
    {
      return TryUpdateElementCollection(modelObject, openXmlElement);
    }
    return false;
  }

  /// <summary>
  /// Attempts to update the properties of a model object by synchronizing them with the corresponding properties of an Open XML
  /// </summary>
  /// <param name="modelObject">The model object whose properties will be updated based on the Open XML element. Cannot be null.</param>
  /// <param name="openXmlObject">The Open XML element or other object containing the data to synchronize with the model object. Cannot be null.</param>
  /// <param name="openXmlType">The type of the Open XML element used to determine property mapping.
  /// If null then type of <paramref name="openXmlObject"/> will be used.</param>
  /// <param name="modelType">The type of the model object, used to retrieve the corresponding update method.</param>
  /// <returns>true if any properties or the <paramref name="openXmlObject"/> were successfully updated; otherwise, false.</returns>
  public static bool TryUpdateModelProperties
    (object modelObject, object openXmlObject, Type openXmlType, Type modelType)
  {
    bool updated = false;
    foreach (var modelProperty in modelType.GetModelPropertiesInfo())
    {
      if (TryUpdateModelProperty(modelObject, modelProperty, openXmlObject, openXmlType))
        updated = true;
    }
    return updated;
  }

  /// <summary>
  /// Attempts to update the specified model object using data from the provided Open XML object, based on the given
  /// types.
  /// </summary>
  /// <remarks>This method locates an update method for the specified types and invokes it if available. The
  /// update method is expected to accept a single parameter representing the Open XML object.</remarks>
  /// <param name="modelObject">The model object to be updated with data from the Open XML object. Must not be null.</param>
  /// <param name="openXmlObject">The Open XML object containing the data to update the model object. Must not be null.</param>
  /// <param name="openXmlType">The type of the Open XML object, used to determine the appropriate update method.</param>
  /// <param name="modelType">The type of the model object, used to retrieve the corresponding update method.</param>
  /// <returns>true if the <paramref name="openXmlObject"/> was successfully updated using the corresponding update method; otherwise, false.</returns>
  private static bool TryUpdateUsingTypeUpdateDataMethod
    (object modelObject, object openXmlObject, Type openXmlType, Type modelType)
  {
    var updateMethod = ModelTypeMapping.GetUpdateDataMethod(modelType);
    if (updateMethod != null)
    {
      Debug.Assert(updateMethod.GetParameters().Length == 1,
        $"Update method {updateMethod} should have exactly one parameter");
      updateMethod.Invoke(modelObject, [openXmlObject]);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Updates an Open XML element's property with the value from a model object's property.
  /// </summary>
  /// <param name="modelObject">The source model object.</param>
  /// <param name="modelProperty">The property from the model object.</param>
  /// <param name="openXmlObject">The target Open XML element or other object.</param>
  /// <param name="openXmlType">The type of the Open XML element.</param>
  /// <returns>True if the property was successfully updated; otherwise, false.</returns>
  public static bool TryUpdateModelProperty
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType)
  {
    if (modelProperty.IsNotMapped || modelProperty.IsOpenXmlNotMapped ||
        !modelProperty.CanWrite)
      return false;

    var modelValue = modelProperty.GetValue(modelObject);
    return TryUpdateModelProperty(modelObject, modelProperty, openXmlObject, openXmlType,
      modelValue);
  }

  /// <summary>
  /// Updates an Open XML element's property with the modelValue from a model object's property.
  /// </summary>
  /// <param name="modelObject">The source model object.</param>
  /// <param name="modelProperty">The property from the model object.</param>
  /// <param name="openXmlObject">The target Open XML element or other object.</param>
  /// <param name="openXmlType">The type of the Open XML element.</param>
  /// <param name="modelValue">The modelValue to be used for the update.</param>
  /// <returns>True if the property was successfully updated; otherwise, false.</returns>
  public static bool TryUpdateModelProperty
  (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType,
    object? modelValue)
  {
    if (modelProperty.IsNotMapped || modelProperty.IsOpenXmlNotMapped ||
        !modelProperty.CanWrite)
      return false;

    using var timer = new DirectCallTimer(typeof(OpenXmlModelConverter));
    if (modelValue is IUpdatableElement updatableElement)
    {
      if (updatableElement.IsUpdating)
        return false;

      var shouldMaterializeNestedValue = true;

      // Some model values are logical wrappers over a parent OpenXml element and expose
      // an abstract backstage type (for example, FontCollectionType-based wrappers).
      // For those values, eager materialization would attempt to instantiate an abstract type.
      var nestedBackstageObject = updatableElement.GetBackstageObject(false);
      if (nestedBackstageObject == null)
      {
        var backstageTypeProperty = modelValue.GetType().GetProperty("BackstageObjectType");
        var nestedBackstageType = backstageTypeProperty?.GetValue(modelValue) as Type;
        if (nestedBackstageType == null || nestedBackstageType.IsAbstract)
          shouldMaterializeNestedValue = false;
      }

      // Ensure nested model values are fully materialized before wiring them into the parent.
      // Otherwise, a first-time GetBackstageObject(true) later in property mapping can produce
      // an empty child element (without required attributes) on the first update pass.
      if (shouldMaterializeNestedValue)
        updatableElement.UpdateBackstageObject();
    }
    if (TryUpdateUsingPropertyUpdateDataMethod(modelObject, modelProperty, openXmlObject,
          openXmlType, modelValue)) return true;
    if (TryUpdateUsingElementAttribute(modelObject, modelProperty, openXmlObject, openXmlType,
          modelValue)) return true;
    if (TryUpdateUsingElementCollectionAttribute(modelObject, modelProperty, openXmlObject,
          openXmlType, modelValue)) return true;
    if (TryUpdateUsingPropertyMapping(modelObject, modelProperty, openXmlObject, openXmlType,
          modelValue)) return true;
    if (TryUpdateUsingOpenXmlAttribute(modelObject, modelProperty, openXmlObject, openXmlType,
          modelValue)) return true;

    return false;
  }

  /// <summary>
  /// Attempts to update the specified Open XML object by mapping and transferring the value from a property of the
  /// provided model object.
  /// </summary>
  /// <param name="modelObject">The source object containing the property value to be mapped to the Open XML object. Cannot be null.</param>
  /// <param name="modelProperty">The property information from the model object whose value will be used for the update. Must be a valid property
  /// of the model object.</param>
  /// <param name="openXmlObject">The target Open XML object to be updated with the mapped property value. Cannot be null.</param>
  /// <param name="openXmlType">The type of the Open XML object, used to determine the appropriate property mapping.</param>
  /// <param name="modelValue">The value of the model property to be used for the update.</param>
  /// <returns>true if the Open XML object was successfully updated with the mapped property value; otherwise, false.</returns>
  private static bool TryUpdateUsingOpenXmlAttribute
  (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType,
    object? modelValue)
  {
    var openXmlAttributeName = modelProperty.OpenXmlAttributeName;
    if (openXmlAttributeName is not null)
    {
      if (modelValue != null)
      {
        var openXmlAttributeValue = (string?)ConvertTo(modelValue, typeof(string));
        if (openXmlObject is DX.OpenXmlElement openXmlElement)
        {
          var ss = openXmlAttributeName.Split(':');
          var ns = OpenXmlNamespaces.Namespaces[ss[0]];
          var openXmlAttribute = new DX.OpenXmlAttribute(ss[1], ns, openXmlAttributeValue);
          openXmlElement.SetAttribute(openXmlAttribute);
          return true;
        }
      }
    }
    return true;
  }

  /// <summary>
  /// Attempts to update the specified Open XML object by mapping and transferring the value from a property of the
  /// provided model object.
  /// </summary>
  /// <remarks>This method performs type conversion if the model property value is not directly assignable to
  /// the Open XML property type. If the property value implements IUpdatable, additional update logic is applied to
  /// synchronize data. The method returns false if the property mapping is not found or the Open XML property cannot be
  /// written.</remarks>
  /// <param name="modelObject">The source object containing the property value to be mapped to the Open XML object. Cannot be null.</param>
  /// <param name="modelProperty">The property information from the model object whose value will be used for the update. Must be a valid property
  /// of the model object.</param>
  /// <param name="openXmlObject">The target Open XML object to be updated with the mapped property value. Cannot be null.</param>
  /// <param name="openXmlType">The type of the Open XML object, used to determine the appropriate property mapping.</param>
  /// <param name="modelValue">The value of the model property to be used for the update.</param>
  /// <returns>true if the Open XML object was successfully updated with the mapped property value; otherwise, false.</returns>
  private static bool TryUpdateUsingPropertyMapping
  (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType,
    object? modelValue)
  {
    var openXmlProperty =
      modelProperty.GetOpenXmlPropertyInfo(modelObject.GetType(), openXmlType);
    if (openXmlProperty is not null && openXmlProperty.CanWrite)
    {
      object? openXmlValue = null;
      if (modelValue != null)
      {
        if (modelValue is IUpdatableElement updatableValue)
          openXmlValue = updatableValue.GetBackstageObject(true);
        if (openXmlValue == null)
          openXmlValue = ConvertTo(modelValue, openXmlProperty.PropertyType);
      }
      var currentOpenXmlValue = openXmlProperty.GetValue(openXmlObject);

      // For direct-access models, preserve existing complex OpenXml child properties
      // when model value is null and no replacement value was materialized.
      // This prevents unintentional removal of existing nodes like w:rPr.
      if (openXmlValue == null && modelValue == null &&
          modelObject is ILoadable loadableModel && loadableModel.HasDirectAccess &&
          openXmlProperty.PropertyType.IsEqualOrSubclassOf(typeof(DX.OpenXmlElement)) &&
          currentOpenXmlValue is DX.OpenXmlElement)
      {
        return true;
      }
      if (openXmlValue != currentOpenXmlValue)
      {
        if (openXmlValue == null || openXmlProperty.PropertyType.IsInstanceOfType(openXmlValue))
        {
          if ((openXmlValue is DX.OpenXmlElement openXmlElement2) &&
              openXmlElement2.Parent != null)
          {
            openXmlElement2.Remove();
          }
          openXmlProperty.SetValue(openXmlObject, openXmlValue);
        }
      }
      return true;
    }
    return false;
  }

  /// <summary>
  /// Attempts to update the specified model property using the OpenXmlElementCollectionAttribute, if present on the
  /// property.
  /// </summary>
  /// <remarks>This method checks for the OpenXmlElementCollectionAttribute on the specified property and, if
  /// found, updates the child element collection accordingly. Use this method to apply attribute-driven updates to
  /// model properties that represent Open XML element collections.</remarks>
  /// <param name="modelObject">The object containing the property to be updated.</param>
  /// <param name="modelProperty">The property information for the model property that may be updated.</param>
  /// <param name="openXmlObject">The OpenXmlElement representing the current state of the Open XML object.</param>
  /// <param name="openXmlType">The type of the Open XML object being processed.</param>
  /// <param name="modelValue">The value of the model property to be used for the update.</param>
  /// <returns>true if the property was updated using the OpenXmlElementCollectionAttribute; otherwise, false.</returns>
  private static bool TryUpdateUsingElementCollectionAttribute
  (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType,
    object? modelValue)
  {
    var modelPropertyInfo = modelObject.GetType().GetModelPropertyInfo(modelProperty.Name);
    if (modelPropertyInfo?.OpenXmlElementCollectionType != null)
    {
      TryUpdateChildElementCollection(modelObject, modelProperty,
        (DX.OpenXmlCompositeElement)openXmlObject, openXmlType, modelValue);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Attempts to update the specified property of a model object using data from an OpenXml element, if the property is
  /// decorated with an OpenXmlElementAttribute.
  /// </summary>
  /// <remarks>This method checks for the presence of an OpenXmlElementAttribute on the specified property. If
  /// the attribute is found, the property is updated using the corresponding OpenXml element type.</remarks>
  /// <param name="modelObject">The object whose property is to be updated with data from the OpenXml element.</param>
  /// <param name="modelProperty">The property of the model object to update. Must have OpenXmlElementTypes not null to be processed.</param>
  /// <param name="openXmlObject">The OpenXml element containing the data to update the model property.</param>
  /// <param name="openXmlType">The type of the OpenXml element being processed.</param>
  /// <param name="modelValue"></param>
  /// <returns>true if the property was updated using the OpenXml element; otherwise, false.</returns>
  private static bool TryUpdateUsingElementAttribute
  (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType,
    object? modelValue)
  {
    if (modelProperty?.OpenXmlElementTypes != null)
    {
      var openXmlChildType = modelProperty.OpenXmlElementTypes.First();
      if (modelProperty.OpenXmlElementTypes.Count() > 1)
      {
        if (modelValue != null)
        {
          var modelValueType = modelValue.GetType();
          var modelValueTypeInfo = modelValueType.GetModelTypeInfo();
          Debug.Assert(modelValueTypeInfo != null,
            $"Model value type info not found for property {modelValueType}");
          openXmlChildType = modelValueTypeInfo!.OpenXmlType;
        }
      }
      TryUpdateChildElement(modelObject, modelProperty,
        (DX.OpenXmlCompositeElement)openXmlObject, openXmlType, openXmlChildType, modelValue);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Attempts to update a property of the specified model object using the provided Open XML object, if a suitable
  /// update method is available.
  /// </summary>
  /// <remarks>This method relies on the OpenXmlPropertyMap to retrieve the appropriate update method for the
  /// specified property. It is important that the update method accepts exactly one parameter.</remarks>
  /// <param name="modelObject">The object that contains the property to be updated.</param>
  /// <param name="modelProperty">The property information of the model object that is to be updated.</param>
  /// <param name="openXmlObject">The Open XML object that contains the data to update the model property.</param>
  /// <param name="openXmlType">The type of the Open XML object, used to determine the appropriate update method.</param>
  /// <param name="modelValue">The value of the model property to be used for the update.</param>
  /// <returns>true if the property was successfully updated; otherwise, false.</returns>
  /// <exception cref="InvalidOperationException">Thrown if the update method has an invalid number of parameters.</exception>
  private static bool TryUpdateUsingPropertyUpdateDataMethod
  (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType,
    object? modelValue)
  {
    var updatePropertyMethod = modelProperty.UpdateMethod;
    if (updatePropertyMethod != null)
    {
      updatePropertyMethod.InvokeDiag(modelObject, [openXmlObject]);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Updates a child element of an Open XML element based on the value of a model object's property.
  /// </summary>
  /// <remarks>
  ///   If the openXmlChildType is derived from DXW.EmptyType, the method will add or remove the child element based on the boolean value of the model property.
  /// </remarks>
  /// <param name="modelObject">The source model object.</param>
  /// <param name="modelProperty">The property from the model object.</param>
  /// <param name="openXmlElement">The target Open XML element.</param>
  /// <param name="openXmlType">The type of the Open XML` element.</param>
  /// <param name="openXmlChildType">The type of the Open XML child element.</param>
  /// <param name="modelValue"></param>
  /// <exception cref="InvalidOperationException">Thrown if the update fails.</exception>
  /// <returns>true if the <paramref name="openXmlChildType"/> of the <paramref name="openXmlElement"/> was successfully updated; otherwise, false.</returns>
  private static bool TryUpdateChildElement
  (object modelObject, ModelPropertyInfo modelProperty,
    DX.OpenXmlCompositeElement openXmlElement, Type openXmlType, Type? openXmlChildType,
    object? modelValue)
  {
    if (openXmlChildType == null)
    {
      var modelPropertyType = modelProperty.PropertyType.GetNotNullableType();

      // If no specific openXmlChildType is provided, use the model property's type to determine the Open XML type.
      openXmlChildType = ModelTypeMapping.GetOpenXmlTypeForModelType(modelPropertyType);
      if (openXmlChildType == null)
        throw new InvalidOperationException($"No Open XML type mapping found " +
                                            $"for model property {modelProperty.Name} of type {modelPropertyType}");
    }
    DX.OpenXmlElement? openXmlChildElement = null;
    if (openXmlChildType.IsEqualOrSubclassOf(typeof(DXW.EmptyType)))
    {
      if (true.Equals(modelValue))
      {
        var existingChild =
          openXmlElement.ChildElements.FirstOrDefault(item =>
            item.GetType() == openXmlChildType);
        if (existingChild != null)
          return false;

        openXmlChildElement = Activator.CreateInstance(openXmlChildType) as DX.OpenXmlElement ??
                              throw new InvalidOperationException(
                                $"Failed to create instance of Open XML child element " +
                                $"of type {openXmlChildType} for model property {modelProperty.Name}");
        AddChildUsingModelElementOrder(openXmlElement, openXmlChildElement,
          modelProperty.OpenXmlElementOrder);
      }
      else
      {
        // false or null
        var existingChild =
          openXmlElement.ChildElements.FirstOrDefault(item =>
            item.GetType() == openXmlChildType);
        if (existingChild != null)
        {
          openXmlElement.RemoveChild(existingChild);
          return true;
        }
      }
      return false;
    }
    if (modelValue == null)
      return false;

    if (modelValue is IUpdatableElement updatableValue)
      openXmlChildElement = (DX.OpenXmlElement)updatableValue.GetBackstageObject(true)!;
    if (openXmlChildElement == null || openXmlChildElement.GetType() != openXmlChildType)
      openXmlChildElement = (DX.OpenXmlElement)ConvertTo(modelValue, openXmlChildType)!;
    if (openXmlChildElement == null)
      throw new InvalidOperationException(
        $"Failed to create instance of Open XML child element " +
        $"of type {openXmlChildType} for model property {modelProperty.Name}");

    //if (openXmlChildElement is not DX.OpenXmlElement o)
    //  throw new InvalidOperationException($"Converted Open XML child element " +
    //                                      $"is not of type DX.OpenXmlElement for model property {modelProperty.Name}");
    var children = openXmlElement.ChildElements
      .Where(item => item.GetType() == openXmlChildType).ToArray();
    if (children.Length > 1)
      throw new InvalidOperationException(
        $"Multiple child elements of type {openXmlChildType} " +
        $"found in Open XML element {openXmlType} for model property {modelProperty.Name}");

    if (children.Length == 1)
    {
      var child = children[0];
      if (String.Compare(child.OuterXml, openXmlChildElement.OuterXml,
            StringComparison.Ordinal) == 0)
        return false;

      openXmlElement.RemoveChild(child);
    }
    AddChildUsingModelElementOrder(openXmlElement, openXmlChildElement,
      modelProperty.OpenXmlElementOrder);
    return TryUpdateData(modelValue, openXmlChildElement);
  }

  /// <summary>
  /// You can use this method to update a collection of child elements in an Open XML element based on the values of a model object's property.
  /// </summary>
  /// <param name="modelObject">The source model object.</param>
  /// <param name="modelProperty">The property from the model object.</param>
  /// <param name="openXmlElement">The target Open XML element.</param>
  /// <param name="openXmlType">The type of the Open XML element.</param>
  /// <param name="modelValue">The value of the model property to be used for the update.</param>
  /// <returns>true if the child elements were successfully updated; otherwise, false.</returns>
  /// <exception cref="InvalidOperationException">Thrown if the update fails.</exception>
  private static bool TryUpdateChildElementCollection
  (object modelObject, ModelPropertyInfo modelProperty,
    DX.OpenXmlCompositeElement openXmlElement, Type openXmlType, object? modelValue)
  {
    if (modelValue == null)
      return true;

    var modelPropertyType = modelProperty.PropertyType.GetNotNullableType();
    var collectionInterface = modelPropertyType.GetInterfaces().FirstOrDefault(i =>
      i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
    if (collectionInterface == null)
      throw new InvalidOperationException(
        $"Model property {modelProperty.Name} must be a collection of known type.");

    var modelItemType = collectionInterface.GetGenericArguments().FirstOrDefault();
    if (modelItemType == null)
      throw new InvalidOperationException($"No item type declared in {modelPropertyType}.");

    var openXmlChildType = ModelTypeMapping.GetOpenXmlTypeForModelType(modelItemType) ??
                           modelProperty.OpenXmlElementCollectionType ??
                           ModelTypeMapping.GetOpenXmlItemType(modelPropertyType);
    if (openXmlChildType == null)
      throw new InvalidOperationException(
        $"No Open XML type mapping found for type {modelItemType}");

    return DoUpdateElementCollection((IEnumerable)modelProperty.GetValue(modelObject)!,
      openXmlElement, openXmlChildType);
  }

  /// <summary>
  /// This method to updates a collection of child elements in an Open XML element
  /// based on the model object items. 
  /// </summary>
  /// <param name="modelObject">The source model object.</param>
  /// <param name="openXmlElement">The target Open XML element.</param>
  /// <exception cref="InvalidOperationException">Thrown if the update fails.</exception>
  private static bool TryUpdateElementCollection
    (object modelObject, DX.OpenXmlCompositeElement openXmlElement)
  {
    var modelType = modelObject.GetType();
    var collectionInterface = modelType.GetInterfaces().FirstOrDefault(i =>
      i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
    if (collectionInterface == null)
      throw new InvalidOperationException($"{modelType} must be a collection of known type.");

    var modelItemType = collectionInterface.GetGenericArguments().FirstOrDefault();
    if (modelItemType == null)
      throw new InvalidOperationException($"No item type declared in {modelType}.");

    var openXmlChildType = ModelTypeMapping.GetOpenXmlTypeForModelType(modelItemType) ??
                           ModelTypeMapping.GetOpenXmlItemType(modelType);
    if (openXmlChildType == null)
      throw new InvalidOperationException(
        $"No Open XML type mapping found for type {modelItemType}");

    return DoUpdateElementCollection((IEnumerable)modelObject, openXmlElement,
      openXmlChildType);
  }

  /// <summary>
  /// Effective method for update element collection
  /// </summary>
  /// <param name="modelObject">The source model object. Must be IEnumerable&lt;object&gt;</param>
  /// <param name="openXmlElement">The target Open XML element.</param>
  /// <param name="openXmlChildType">The type of the child elements in the Open XML element.</param>
  /// <returns><see langword="true"/> if the element collection was updated successfully; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="InvalidOperationException"></exception>
  private static bool DoUpdateElementCollection
    (IEnumerable modelObject, DX.OpenXmlCompositeElement openXmlElement, Type openXmlChildType)
  {
    List<object> modelElementsCollection = modelObject.Cast<object>().ToList();
    var concreteOpenXmlChildTypes = modelElementsCollection.Select(modelElement =>
      ModelTypeMapping.GetOpenXmlTypeForModelType(modelElement.GetType()
        .GetNotNullableType()) ?? openXmlChildType).Distinct().ToArray();

    // For broadly-typed collections (e.g. IEnumerable<ModelElement>), openXmlChildType can be DX.OpenXmlElement.
    // In such cases, removing all assignable children would also remove non-item children like w:rPr from w:r.
    // Limit matching/removal to concrete child types inferred from actual model items.
    bool broadChildType = openXmlChildType == typeof(DX.OpenXmlElement) ||
                          openXmlChildType == typeof(DX.OpenXmlCompositeElement) ||
                          openXmlChildType == typeof(object);

    bool IsCollectionChild(DX.OpenXmlElement child)
    {
      if (broadChildType)
      {
        if (concreteOpenXmlChildTypes.Length == 0)
          return false;

        return concreteOpenXmlChildTypes.Any(t => t.IsInstanceOfType(child));
      }
      return openXmlChildType.IsInstanceOfType(child);
    }

    var children = openXmlElement.ChildElements.Where(IsCollectionChild).ToArray();
    if (modelElementsCollection.Count() != children.Count())
    {
      foreach (var child in children)
        openXmlElement.RemoveChild(child);
      foreach (var modelElement in modelElementsCollection)
      {
        var concreteOpenXmlChildType =
          ModelTypeMapping.GetOpenXmlTypeForModelType(modelElement.GetType()
            .GetNotNullableType()) ?? openXmlChildType;
        var child = ConvertTo(modelElement, concreteOpenXmlChildType);
        if (child is not DX.OpenXmlElement childElement)
          throw new InvalidOperationException(
            $"Converted Open XML child element is not of a DX.OpenXmlElement");

        AddChildElementOfTheSameType(openXmlElement, childElement, openXmlChildType);
      }
    }
    return true;
  }

  /// <summary>
  /// Adds a child OpenXmlElement in the group of the same type. If a child element of the same type already exists, the new child element will be inserted after the last existing child of that type.
  /// </summary>
  /// <param name="parentElement">The openXml parent element to add child element to</param>
  /// <param name="childElement">The child element to add</param>
  /// <param name="openXmlChildType">The child element type used when more elements can be added</param>
  /// <returns>True if the child element was added; false when the child element is already a child of the parent element.</returns>
  private static bool AddChildElementOfTheSameType
  (this DX.OpenXmlCompositeElement parentElement, DX.OpenXmlElement childElement,
    Type openXmlChildType)
  {
    if (childElement.Parent == parentElement)
      return false;

    if (childElement.Parent != null)
      childElement.Remove();
    var lastReference = parentElement.ChildElements.LastOrDefault(item =>
      item.GetType().IsEqualOrSubclassOf(openXmlChildType));
    if (lastReference != null)
      parentElement.InsertAfter(childElement, lastReference);
    else
      parentElement.AddChild(childElement);
    return true;
  }

  /// <summary>
  /// Adds a child element to the specified parent element using model metadata order from <see cref="OpenXmlElementAttribute"/>.
  /// If the child order is not specified, the child element will be added using the order defined in OpenXml framework.
  /// </summary>
  /// <param name="parentElement">The parent Open XML composite element.</param>
  /// <param name="childElement">The child element to add.</param>
  /// <param name="childOrder">Optional explicit order value to use for insertion.</param>
  /// <returns><see langword="true"/> when the child element is added.</returns>
  public static bool AddChildUsingModelElementOrder
  (this DX.OpenXmlCompositeElement parentElement, DX.OpenXmlElement childElement,
    int? childOrder = null)
  {
    if (childElement.Parent == parentElement)
      return false;

    if (childOrder == null)
    {
      if (childElement.Parent != null && childElement.Parent != parentElement)
        childElement.Remove();

      // AddChild will use the OpenXml order for the child element type as it is defined in the OpenXml framework.
      parentElement.AddChild(childElement);
      return true;
    }
    DX.OpenXmlElement? insertAfter = null;
    foreach (DX.OpenXmlElement existing in parentElement.ChildElements)
    {
      var existingOrder =
        ModelTypeMapping.GetOpenXmlElementOrder(parentElement.GetType(), existing.GetType());
      if (existingOrder == null)
      {
        insertAfter = existing;
        continue;
      }
      if (existingOrder.Value <= childOrder)
      {
        insertAfter = existing;
        continue;
      }
      if (childElement.Parent != null)
        childElement.Remove();
      if (insertAfter != null)
        parentElement.InsertAfter(childElement, insertAfter);
      else
        parentElement.InsertBefore(childElement, existing);
      return true;
    }
    if (childElement.Parent != null)
      childElement.Remove();
    if (insertAfter != null)
      parentElement.InsertAfter(childElement, insertAfter);
    else
      parentElement.Append(childElement);
    return true;
  }
}