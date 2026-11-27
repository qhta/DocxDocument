namespace DocumentModel.OpenXml;

/// <summary>
/// Provides conversion methods for complex types between model objects and Open XML types.
/// </summary>
public static partial class OpenXmlModelConverter
{
  /// <summary>
  /// Loads data to model object from OpenXml object. This method will try to find a load method for the specified types and invoke it if available.
  /// </summary>
  /// <param name="modelObject">The target model object that will receive the loaded data.</param>
  /// <param name="openXmlObject">The Open XML object containing the data to be loaded into the model object.</param>
  public static bool TryLoadData(object modelObject, object openXmlObject)
  {
    (modelObject as ILoadable)?.SetBackstageObject(openXmlObject);
    (modelObject as ILoadable)?.SetIsLoading(true);
    var modelType = modelObject.GetType();
    var modelTypeInfo = modelType.GetModelTypeInfo();
    if (TryLoadUsingTypeLoadDataMethod(modelObject, modelTypeInfo, openXmlObject))
      return true;

    bool ok = false;
    if (TryLoadModelProperties(modelObject, modelTypeInfo, openXmlObject)) ok = true;
    if (TryLoadUsingOpenItemAttribute(modelObject, modelTypeInfo, openXmlObject))
      ok = true;
    if (TryLoadUsingContentProperty(modelObject, modelTypeInfo, openXmlObject))
      ok = true;
    (modelObject as ILoadable)?.SetIsLoading(false);
    return ok;
  }

  /// <summary>
  /// Attempts to load data into the specified model object by invoking a corresponding load method for the given Open
  /// XML type.
  /// </summary>
  /// <remarks>This method uses reflection to locate and invoke a load method on the model object that matches
  /// the provided Open XML type. The load method must accept exactly one parameter of the Open XML object's type. If no
  /// suitable method is found, the operation returns false.</remarks>
  /// <param name="modelObject">The target model object that will receive the loaded data. This object must define a load method compatible with
  /// the specified Open XML type.</param>
  /// <param name="modelTypeInfo">The type information of the model object, used to assist in locating the appropriate load method.</param>
  /// <param name="openXmlObject">The Open XML object containing the data to be loaded into the model object.</param>
  /// <returns>true if the data was successfully loaded into the model object; otherwise, false.</returns>
  private static bool TryLoadUsingTypeLoadDataMethod
    (object modelObject, ModelTypeInfo modelTypeInfo, object openXmlObject)
  {
    var loadTypeMethod = modelTypeInfo.LoadMethod;
    if (loadTypeMethod != null)
    {
      loadTypeMethod.InvokeDiag(modelObject, [openXmlObject]);
      return true;
    }
    return false;
  }

  /// <summary>
  /// Attempts to load data from an Open XML element into a model object if the model type is decorated with the
  /// OpenXmlItemAttribute.
  /// </summary>
  /// <remarks>This method performs the loading operation only if the provided Open XML object is a
  /// DX.OpenXmlElement and the model type is decorated with the OpenXmlItemAttribute. No action is taken if these
  /// conditions are not met.</remarks>
  /// <param name="modelObject">The model object that receives data loaded from the Open XML element.</param>
  /// <param name="modelTypeInfo">The type information of the model object, used to assist in locating the appropriate load method.</param>
  /// <param name="openXmlObject">The Open XML object to be loaded into the model object. Must be of type DX.OpenXmlElement.</param>
  private static bool TryLoadUsingOpenItemAttribute
  (object modelObject, ModelTypeInfo modelTypeInfo, object openXmlObject)
  {
    if (openXmlObject is DX.OpenXmlCompositeElement openXmlElement &&
        modelTypeInfo.OpenXmlItemType != null)
    {
      return TryLoadElementCollection(modelObject, modelTypeInfo, openXmlElement);
    }
    return false;
  }

  /// <summary>
  /// Attempts to load data from an Open XML element into a model object if the model type is decorated with the
  /// OpenXmlItemAttribute.
  /// </summary>
  /// <remarks>This method performs the loading operation only if the provided Open XML object is a
  /// DX.OpenXmlElement and the model type is decorated with the OpenXmlItemAttribute. No action is taken if these
  /// conditions are not met.</remarks>
  /// <param name="modelObject">The model object that receives data loaded from the Open XML element.</param>
  /// <param name="modelTypeInfo">The type information of the model object, used to assist in locating the appropriate load method.</param>
  /// <param name="openXmlObject">The Open XML object to be loaded into the model object. Must be of type DX.OpenXmlElement.</param>
  private static bool TryLoadUsingContentProperty
  (object modelObject, ModelTypeInfo modelTypeInfo, object openXmlObject)
  {
    var contentProperty = modelTypeInfo.ModelPropertiesInfo?.ContentProperty;
    if (contentProperty != null && openXmlObject is DX.OpenXmlCompositeElement openXmlElement)
    {
      var contentPropertyValue = contentProperty.GetValue(modelObject);
      if (contentPropertyValue != null)
        return TryLoadElementCollection(contentPropertyValue, contentProperty.PropertyType.GetModelTypeInfo(), openXmlElement);
    }
    return false;
  }

  /// <summary>
  /// Attempts to load writable properties from the specified Open XML object into the provided model object, based on
  /// the given model type info.
  /// </summary>
  /// <remarks>Only properties that are writable and not marked with the NotMapped attribute are considered for
  /// loading. This method iterates through the model's properties and attempts to assign values from the Open XML
  /// object where applicable.</remarks>
  /// <param name="modelObject">The target model object whose properties will be populated.</param>
  /// <param name="modelTypeInfo">The type information of the model object, used to identify which properties can be set.</param>
  /// <param name="openXmlObject">The Open XML object containing the data to be loaded into the model properties.</param>
  /// <returns>true if at least one property was successfully loaded; otherwise, false.</returns>
  public static bool TryLoadModelProperties
  (object modelObject, ModelTypeInfo modelTypeInfo, object openXmlObject)
  {
    bool loaded = false;
    foreach (var modelPropertyInfo in modelTypeInfo.ModelPropertiesInfo!.Properties)
    {
      if (TryLoadProperty(modelObject, modelPropertyInfo, openXmlObject)) loaded = true;
    }
    return loaded;
  }

  /// <summary>
  /// Loads data from an Open XML element into a model object's property.
  /// </summary>
  /// <param name="modelObject">The target model object.</param>
  /// <param name="modelPropertyInfo">The property to set on the model object.</param>
  /// <param name="openXmlObject">The source Open XML element or other object.</param>
  /// <returns>true if the property was successfully loaded; otherwise, false.</returns>
  public static bool TryLoadProperty
    (object modelObject, ModelPropertyInfo modelPropertyInfo, object openXmlObject)
  {
    if (modelPropertyInfo.IsNotMapped || modelPropertyInfo.IsOpenXmlNotMapped) return false;
    if (TryLoadUsingPropertyLoadDataMethod(modelObject, modelPropertyInfo, openXmlObject))
      return true;
    if (TryLoadUsingElementAttribute(modelObject, modelPropertyInfo, openXmlObject)) return true;
    if (TryLoadUsingElementCollectionAttribute(modelObject, modelPropertyInfo, openXmlObject))
      return true;
    if (TryLoadUsingPropertyMapping(modelObject, modelPropertyInfo, openXmlObject)) return true;

    return false;
  }

  /// <summary>
  /// Attempts to load a value from an Open XML object into a specified property of a model object using property mapping.
  /// </summary>
  /// <remarks>This method supports both simple and complex property types, converting or instantiating values
  /// as necessary to match the model property's type. The conversion process ensures compatibility between Open XML
  /// values and the model's expected types.</remarks>
  /// <param name="modelObject">The target object whose property will be set with the value retrieved from the Open XML object.</param>
  /// <param name="modelPropertyInfo">The property information of the model object that is to be assigned a value from the Open XML object.</param>
  /// <param name="openXmlObject">The Open XML object from which the value is extracted for mapping to the model property.</param>
  /// <returns>true if the value was successfully loaded and assigned to the model property; otherwise, false.</returns>
  private static bool TryLoadUsingPropertyMapping
    (object modelObject, ModelPropertyInfo modelPropertyInfo, object openXmlObject)
  {
    if (modelPropertyInfo.OpenXmlPropertyDirectAccess == true)
      return false;

    var openXmlType = openXmlObject.GetType();
    var openXmlProperty =
      modelPropertyInfo.GetOpenXmlPropertyInfo(modelObject.GetType(), openXmlType);
    if (openXmlProperty is not null)
    {
      var openXmlValue = openXmlProperty.GetValue(openXmlObject);
      if (openXmlValue != null)
      {
        var modelPropertyType = modelPropertyInfo.PropertyType.GetNotNullableType();
        if (modelPropertyType.IsSimpleValueType())
        {
          var modelValue = ConvertFrom(openXmlValue, modelPropertyType);
          modelPropertyInfo.SetValue(modelObject, modelValue);
          return true;
        }
        else
        {
          var modelValue = Activator.CreateInstance(modelPropertyInfo.PropertyType)!;
          (modelValue as ILoadable)?.LoadData(openXmlValue, null);
          modelPropertyInfo.SetValue(modelObject, modelValue);
          return true;
        }
      }
    }
    return false;
  }

  /// <summary>
  /// Attempts to load a child element from the specified Open XML object into the given model property using the
  /// property's OpenXmlElementAttribute mapping.
  /// </summary>
  /// <remarks>This method only attempts to load the child element if the model property is decorated with
  /// OpenXmlElementAttribute and the Open XML object is a composite element. No changes are made if these conditions
  /// are not met.</remarks>
  /// <param name="modelObject">The model object containing the property to be populated with data from the Open XML element.</param>
  /// <param name="modelPropertyInfo">The property of the model object that is decorated with the OpenXmlElementAttribute, indicating the mapping to the
  /// Open XML element.</param>
  /// <param name="openXmlObject">The Open XML object from which the child element is loaded. Must be an instance of DX.OpenXmlCompositeElement to
  /// succeed.</param>
  /// <returns>true if the child element was successfully loaded into the model property; otherwise, false.</returns>
  private static bool TryLoadUsingElementAttribute
    (object modelObject, ModelPropertyInfo modelPropertyInfo, object openXmlObject)
  {
    if (modelPropertyInfo?.OpenXmlElementTypes != null &&
        openXmlObject is DX.OpenXmlCompositeElement compositeElement)
    {
      TryLoadChildElement(modelObject, modelPropertyInfo, compositeElement,
        modelPropertyInfo.OpenXmlElementTypes.First());
      return true;
    }
    return false;
  }

  /// <summary>
  /// Attempts to load child elements from an OpenXmlCompositeElement into a model object's property that is decorated
  /// with the OpenXmlElementCollectionAttribute.
  /// </summary>
  /// <remarks>This method checks for the presence of the OpenXmlElementCollectionAttribute on the specified
  /// property and attempts to load child elements only if the attribute is found and the openXmlObject is an
  /// OpenXmlCompositeElement.</remarks>
  /// <param name="modelObject">The target model object that will receive the loaded child elements.</param>
  /// <param name="modelPropertyInfo">The property of the model object that is expected to be decorated with the OpenXmlElementCollectionAttribute.</param>
  /// <param name="openXmlObject">The OpenXmlCompositeElement instance containing the child elements to be loaded.</param>
  /// <returns>true if the child elements were successfully loaded into the model object's property; otherwise, false.</returns>
  private static bool TryLoadUsingElementCollectionAttribute
    (object modelObject, ModelPropertyInfo modelPropertyInfo, object openXmlObject)
  {
    if (modelPropertyInfo?.OpenXmlElementCollectionType != null &&
        openXmlObject is DX.OpenXmlCompositeElement compositeElementCollection)
    {
      TryLoadChildElementCollection(modelObject, modelPropertyInfo, compositeElementCollection);
      return true;
    }
    return false;
  }

  
  /// <summary>
  /// Attempts to load data into a model object's property using a custom load method defined for the model property.
  /// </summary>
  /// <param name="modelObject">The model object to load data into.</param>
  /// <param name="modelPropertyInfo">The property of the model object to set.</param>
  /// <param name="openXmlObject">The Open XML object containing the data.</param>
  /// <returns>True if the data was successfully loaded using a custom load method; otherwise, false.</returns>
  private static bool TryLoadUsingPropertyLoadDataMethod
    (object modelObject, ModelPropertyInfo modelPropertyInfo, object openXmlObject)
  {
    Type openXmlType = openXmlObject.GetType();
    var loadPropertyMethod = modelPropertyInfo.LoadMethod;
    if (loadPropertyMethod != null)
    {
      object? propertyValue = null;
      if (loadPropertyMethod.GetParameters().Length == 1)
      {
        propertyValue = loadPropertyMethod.InvokeDiag(modelObject, [openXmlObject]);
      }
      else if (loadPropertyMethod.GetParameters().Length == 2)
      {
        propertyValue = loadPropertyMethod.InvokeDiag(modelObject,
          [modelPropertyInfo.PropertyInfo, openXmlObject]);
      }
      else
        throw new InvalidOperationException(
          $"Load method {loadPropertyMethod} has an unsupported number of parameters");

      if (loadPropertyMethod.ReturnType != typeof(void) && propertyValue != null)
      {
        if (!modelPropertyInfo.PropertyType.IsInstanceOfType(propertyValue))
          propertyValue = ConvertPropertyValue(propertyValue, modelPropertyInfo.PropertyType);
        modelPropertyInfo.SetValue(modelObject, propertyValue);
      }
      return true;
    }
    return false;
  }

  /// <summary>
  /// Loads a child element from an Open XML element into a model object's property, based on the specified Open XML type and child type.
  /// </summary>
  /// <param name="modelObject">The model object to load the child element into.</param>
  /// <param name="modelPropertyInfo">The model property to set the value of.</param>
  /// <param name="openXmlElement">The Open XML element to load the child element from.</param>
  /// <param name="openXmlChildType">The Open XML child type of the element.
  /// When null, all child elements are considered. Otherwise, only child elements of the specified type are considered.</param>
  /// <exception cref="InvalidOperationException"></exception>
  private static void TryLoadChildElement
  (object modelObject, ModelPropertyInfo modelPropertyInfo,
    DX.OpenXmlCompositeElement openXmlElement, Type? openXmlChildType)
  {
    var modelPropertyType = modelPropertyInfo.PropertyType;
    var openXmlType = openXmlElement.GetType();
    if (openXmlChildType == null)
    {
      // If no specific openXmlChildType is provided, use the model property's type to determine the Open XML type.
      openXmlChildType = ModelTypeMapping.GetOpenXmlTypeForModelType(modelPropertyType);
      if (openXmlChildType == null)
        throw new InvalidOperationException($"No Open XML type mapping found " +
                                            $"for model property {modelPropertyInfo.Name} of type {modelPropertyType}");
    }
    var children = openXmlElement.ElementsOfType(openXmlChildType)
      .Select(child => ResolveTypedChildElement(child, openXmlChildType))
      .Where(child => child != null).Cast<DX.OpenXmlElement>().ToArray();
    if (children.Length > 1)
      throw new InvalidOperationException(
        $"Multiple child elements of type {openXmlChildType} " +
        $"found in Open XML element {openXmlType} for model property {modelPropertyInfo.Name}");

    foreach (var childElement in children)
    {
      var modelValue = ConvertFrom(childElement, modelPropertyType);
      if (modelValue != null && !modelPropertyType.IsInstanceOfType(modelValue))
        throw new InvalidOperationException(
          $"Converted value {modelValue} is not of type {modelPropertyType} for model property {modelPropertyInfo.Name}");

      modelPropertyInfo.SetValue(modelObject, modelValue);
      return;
    }
  }

  /// <summary>
  /// Loads a collection of child elements from an Open XML element into a model object's property, based on the specified Open XML type.
  /// </summary>
  /// <param name="modelObject">The model object to load the child elements into.</param>
  /// <param name="modelPropertyInfo">The model property to set the value of.</param>
  /// <param name="openXmlElement">The Open XML element to load the child elements from.</param>
  /// <exception cref="InvalidOperationException"></exception>
  private static void TryLoadChildElementCollection
  (object modelObject, ModelPropertyInfo modelPropertyInfo, DX.OpenXmlCompositeElement openXmlElement)
  {
    var modelPropertyType = modelPropertyInfo.PropertyType;
    object? modelValue = modelPropertyInfo.GetValue(modelObject);
    if (modelValue == null)
    {
      modelValue = Activator.CreateInstance(modelPropertyType)!;
      TryLoadElementCollection(modelValue, modelPropertyType.GetModelTypeInfo(), openXmlElement);
      modelPropertyInfo.SetValue(modelObject, modelValue);
    }
    else
      TryLoadElementCollection(modelValue, modelPropertyType.GetModelTypeInfo(), openXmlElement);
  }

  /// <summary>
  /// Helper method to load child elements from an Open XML element into a model object's collection property.
  /// </summary>
  /// <param name="modelCollection">The model collection to load the child elements into.</param>
  /// <param name="modelTypeInfo">The model type information for the collection.</param>
  /// <param name="openXmlElement">The Open XML element to load the child elements from.</param>
  /// <exception cref="InvalidOperationException"></exception>
  private static bool TryLoadElementCollection
    (object modelCollection, ModelTypeInfo modelTypeInfo, DX.OpenXmlCompositeElement openXmlElement)
  {
    var modelPropertyType = modelCollection.GetType();
    if (!TryGetCollectionLoadMetadata(modelPropertyType, out var modelItemType,
          out var openXmlChildType))
      return false;

    var collectionType = modelCollection.GetType();
    var modelAddMethod = collectionType.GetMethod("Add", [modelItemType]);
    if (modelAddMethod == null)
      throw new InvalidOperationException(
        $"No Add method found in collection type {collectionType}");

    var modelClearMethod = collectionType.GetMethod("Clear", []);
    if (modelClearMethod == null)
      throw new InvalidOperationException(
        $"No Clear method found in collection type {collectionType}");

    modelClearMethod.InvokeDiag(modelCollection, []);
    var children = GetResolvedChildElements(openXmlElement, openXmlChildType);
    foreach (var openXmlChildElement in children)
    {
      if (modelCollection is IFilteringCollection filteredCollection)
      {
        if (!filteredCollection.AcceptItem(openXmlChildElement))
          continue;
      }
      var modelItem = ConvertFrom(openXmlChildElement, modelItemType);
      if (modelItem != null && !modelItemType.IsInstanceOfType(modelItem))
        throw new InvalidOperationException(
          $"Converted model Item is not compatible to {modelItemType}");

      modelAddMethod.InvokeDiag(modelCollection, [modelItem]);
    }
    return true;
  }

  /// <summary>
  /// Helper method to retrieve metadata required for loading a collection property from an Open XML element.
  /// </summary>
  /// <param name="collectionType">The type of the collection for which to retrieve metadata.</param>
  /// <param name="modelItemType">The type of the items in the model collection.</param>
  /// <param name="openXmlChildType">The type of the child Open XML elements.</param>
  /// <returns>True if the metadata was successfully retrieved; otherwise, false.</returns>
  private static bool TryGetCollectionLoadMetadata
    (Type collectionType, out Type modelItemType, out Type openXmlChildType)
  {
    modelItemType = null!;
    openXmlChildType = null!;
    var collectionInterface = collectionType.GetInterfaces().FirstOrDefault(i =>
      i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICollection<>));
    if (collectionInterface == null)
      return false;

    var itemType = collectionInterface.GetGenericArguments().FirstOrDefault();
    if (itemType == null)
      return false;

    modelItemType = itemType;
    openXmlChildType = ModelTypeMapping.GetOpenXmlTypeForModelType(modelItemType) ??
                       typeof(DX.OpenXmlElement);
    return true;
  }

  /// <summary>
  /// Helper method to get resolved child elements of a specific Open XML type from a parent Open XML element.
  /// </summary>
  /// <param name="openXmlElement">The parent Open XML element.</param>
  /// <param name="openXmlChildType">The expected type of the child Open XML elements.</param>
  /// <returns>An array of resolved child elements of the specified type.</returns>
  private static DX.OpenXmlElement[] GetResolvedChildElements
    (DX.OpenXmlElement openXmlElement, Type openXmlChildType)
  {
    return openXmlElement.ChildElements
      .Select(child => ResolveTypedChildElement(child, openXmlChildType))
      .Where(child => child != null).Cast<DX.OpenXmlElement>().ToArray();
  }

  /// <summary>
  /// Resolves the specified child element to a strongly typed OpenXmlElement if it matches the expected type or can be
  /// converted from an unknown element.
  /// </summary>
  /// <remarks>If the child element is of type DX.OpenXmlUnknownElement, the method attempts to create an
  /// instance of the specified type and populate it with the data from the unknown element. Returns null if the types
  /// do not match, conversion is not possible, or an error occurs during instantiation.</remarks>
  /// <param name="childElement">The child element to resolve. Must be an instance of DX.OpenXmlElement or DX.OpenXmlUnknownElement.</param>
  /// <param name="openXmlChildType">The expected type of the OpenXmlElement to match or convert to.</param>
  /// <returns>An instance of DX.OpenXmlElement of the specified type if the child element matches or can be converted;
  /// otherwise, null.</returns>
  private static DX.OpenXmlElement? ResolveTypedChildElement
    (DX.OpenXmlElement childElement, Type openXmlChildType)
  {
    var childType = childElement.GetType();
    if (openXmlChildType.IsAssignableFrom(childType) &&
        childElement is not DX.OpenXmlUnknownElement)
      return childElement;
    if (childElement is not DX.OpenXmlUnknownElement)
      return null;

    DX.OpenXmlElement? prototype = null;
    try
    {
      prototype = Activator.CreateInstance(openXmlChildType) as DX.OpenXmlElement;
    }
    catch
    {
      return null;
    }
    if (prototype == null || childElement.LocalName != prototype.LocalName ||
        childElement.NamespaceUri != prototype.NamespaceUri)
      return null;

    try
    {
      var outerXmlSetter = typeof(DX.OpenXmlElement)
        .GetProperty("OuterXml", BindingFlags.Public | BindingFlags.Instance)
        ?.GetSetMethod(true);
      if (outerXmlSetter != null)
      {
        outerXmlSetter.InvokeDiag(prototype, [childElement.OuterXml]);
        var parseMethod = openXmlChildType.GetMethod("ParseXml",
          BindingFlags.NonPublic | BindingFlags.Instance);
        parseMethod?.InvokeDiag(prototype, []);
      }
      return prototype;
    }
    catch
    {
      return null;
    }
  }

  /// <summary>
  /// Converts a value to the specified target type, handling special cases such as Guid and string.
  /// </summary>
  /// <param name="value">The value to convert.</param>
  /// <param name="targetType">The target type.</param>
  /// <returns>The converted value, or the original value if already compatible.</returns>
  private static object? ConvertPropertyValue(object? value, Type targetType)
  {
    targetType = targetType.GetNotNullableType();
    if (value != null && !value.GetType().IsAssignableFrom(targetType))
    {
      if (value is string stringValue)
      {
        if (targetType == typeof(Guid))
        {
          if (Guid.TryParse(stringValue, out var guidValue))
          {
            return guidValue;
          }
          else
          {
            throw new FormatException($"Invalid GUID format: {stringValue}");
          }
        }
      }
      if (value is Variant variant && targetType == typeof(DX.OpenXmlElement))
        return VariantConverter.CreateOpenXmlElement(variant);
      if (value is DX.OpenXmlElement openXmlVariant && targetType == typeof(Variant))
        return VariantConverter.CreateVariant(openXmlVariant);
      if (targetType == typeof(Variant))
        return new Variant(value);
      if (value is string uriString && targetType == typeof(Uri))
        return new Uri(uriString);
      if (value is Uri uri && targetType == typeof(string))
        return uri.ToString();

      return Convert.ChangeType(value, targetType);
    }
    return value;
  }
}