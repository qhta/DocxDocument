using System.Runtime.Serialization;
using System.Collections.Concurrent;

namespace DocumentModel.OpenXml;

/// <summary>
/// Provides conversion methods for complex types between model objects and Open XML types.
/// </summary>
public static partial class OpenXmlModelConverter
{
  /// <summary>
  /// Initializes the OpenXmlModelConverter by setting up necessary mappings and delegates for type conversions.
  /// </summary>
  public static void Init()
  {
    SimpleValueConverter.Init();
  }

  /// <summary>
  /// Represents a collection of delegates to convert a type pair from openXmlType to ModelType.
  /// </summary>
  public static readonly Dictionary<(Type modelType, Type openXmlType), ConvertFromOpenXmlDelegate> ConvertFromOpenXmlDelegates = new();

  /// <summary>
  /// Represents a collection of delegates to convert a type pair from ModelType to openXmlType.
  /// </summary>
  public static readonly Dictionary<(Type modelType, Type openXmlType), ConvertToOpenXmlDelegate> ConvertToOpenXmlDelegates = new();

  /// <summary>
  /// Generic version of ConvertTo that converts a model object to an Open XML element of the specified type.
  /// </summary>
  /// <typeparam name="ModelElementType">Type of the model element to convert</typeparam>
  /// <typeparam name="OpenXmlElementType">Target openXml element type</typeparam>
  /// <param name="modelObject"></param>
  /// <returns>The created OpenXml element or value, or null if the input is null.</returns>
  public static OpenXmlElementType? ConvertTo<ModelElementType, OpenXmlElementType>(ModelElementType? modelObject)
  {
    if (modelObject == null)
      return default;

    var modelType = typeof(ModelElementType).GetNotNullableType();
    var openXmlType = typeof(OpenXmlElementType).GetNotNullableType();

    if (ConvertToOpenXmlDelegates.TryGetValue((modelType, openXmlType), out var convertToOpenXml) ||
        ConvertToOpenXmlDelegates.TryGetValue((modelType, openXmlType), out convertToOpenXml))
      return (OpenXmlElementType?)convertToOpenXml(modelObject, openXmlType);

    if (SimpleValueConverter.TryConvertTo(modelObject, openXmlType, out var result))
      return (OpenXmlElementType?)result;

    var openXmlElement = Activator.CreateInstance(openXmlType)!;
    UpdateData(modelObject, openXmlElement, openXmlType);
    return (OpenXmlElementType?)openXmlElement;
  }

  /// <summary>
  /// Converts a model object to an Open XML element of the specified type.
  /// </summary>
  /// <param name="modelObject">The model object to convert.</param>
  /// <param name="openXmlPropertyType">The target Open XML property type.</param>
  /// <remarks>This method creates a new instance of the specified Open XML type and populates it with data from the model object.</remarks>
  /// <returns>The created Open XML element or value, or null if the input is null.</returns>
  public static object? ConvertTo(object? modelObject, Type openXmlPropertyType)
  {
    if (modelObject == null)
      return null;

    var modelType = modelObject.GetType().GetNotNullableType();
    openXmlPropertyType = openXmlPropertyType.GetNotNullableType();
    if (modelType == openXmlPropertyType)
      return modelObject;

    if (ConvertToOpenXmlDelegates.TryGetValue((modelType, openXmlPropertyType), out var convertToOpenXml) ||
        ConvertToOpenXmlDelegates.TryGetValue((modelType, openXmlPropertyType), out convertToOpenXml))
      return convertToOpenXml(modelObject, openXmlPropertyType);

    if (openXmlPropertyType.IsEqualOrSubclassOf(typeof(DX.OpenXmlElement)))
      return OpenXmlElementConverter.ConvertTo(modelObject, openXmlPropertyType);

    if (SimpleValueConverter.TryConvertTo(modelObject, openXmlPropertyType, out var result))
      return result;

    var openXmlElement = Activator.CreateInstance(openXmlPropertyType)!;
    UpdateData(modelObject, openXmlElement, openXmlPropertyType);
    return openXmlElement;
  }

  /// <summary>
  /// Converts an OpenXML element to an instance of the specified model type.
  /// </summary>
  /// <remarks>The returned object is created using the default constructor of the specified model type. Ensure
  /// that <paramref name="modelType"/> has a public parameterless constructor and is compatible with the data in
  /// <paramref name="openXmlObject"/>.</remarks>
  /// <param name="openXmlObject">The OpenXML element to convert. Can be null.</param>
  /// <param name="modelType">The type of the model object to create and populate from the OpenXML element. Must not be null.</param>
  /// <returns>The created model object, or null if <paramref name="openXmlObject"/> is null.</returns>
  public static object? ConvertFrom(object? openXmlObject, Type modelType)
  {
    if (openXmlObject == null)
      return null;

    modelType = modelType.GetNotNullableType();

    var openXmlType = openXmlObject.GetType().GetNotNullableType();
    if (modelType == openXmlType)
      return openXmlObject;

    if (modelType.IsAssignableFrom(openXmlObject.GetType()!))
      return openXmlObject;

    if (ConvertFromOpenXmlDelegates.TryGetValue((modelType, openXmlType), out var convertFromOpenXml) ||
        ConvertFromOpenXmlDelegates.TryGetValue((modelType, openXmlType), out convertFromOpenXml))
      return convertFromOpenXml(openXmlObject, modelType);

    if (SimpleValueConverter.TryConvertFrom(openXmlObject, modelType, out var result))
      return result;

    Type? currentModelType = modelType;
    if (modelType.IsAbstract)
      currentModelType = OpenXmlElementMapper.GetModelElementType(openXmlType);
    if (currentModelType == null)
      throw new InvalidOperationException("currentModelType should not be null");
    if (currentModelType == null)
      throw new InvalidOperationException($"Cannot find a concrete model type for {modelType} and OpenXml type {openXmlType}");

    object modelObject = Activator.CreateInstance(currentModelType)!;

    if (modelObject is ILoadable loadable)
    {
      if (loadable.HasDirectAccess || loadable.IsLazyLoadEnabled)
        loadable.SetBackstageObject(openXmlObject);
      else
        loadable.LoadData(openXmlObject, null);
    }
    return modelObject;
  }

  /// <summary>
  /// Generic version of ConvertFrom that converts an OpenXML element to an instance of the specified model type.
  /// </summary>
  /// <typeparam name="ModelElementType"></typeparam>
  /// <typeparam name="OpenXmlElementType"></typeparam>
  /// <param name="openXmlObject"></param>
  /// <returns>The created model object, or null if <paramref name="openXmlObject"/> is null.</returns>
  public static ModelElementType? ConvertFrom<ModelElementType, OpenXmlElementType>(OpenXmlElementType? openXmlObject)
    where OpenXmlElementType : DX.OpenXmlElement
  {
    if (openXmlObject == null)
      return default;
    return ConvertFrom<ModelElementType>(openXmlObject);
  }

  /// <summary>
  /// Converts an OpenXML element to an instance of the specified model type.
  /// </summary>
  /// <typeparam name="ModelElementType"></typeparam>
  /// <param name="openXmlObject"></param>
  /// <returns>The created model object, or null if <paramref name="openXmlObject"/> is null.</returns>
  public static ModelElementType? ConvertFrom<ModelElementType>(DX.OpenXmlElement? openXmlObject)
  {
    if (openXmlObject == null)
      return default;
    var modelType = typeof(ModelElementType).GetNotNullableType();
    var openXmlType = openXmlObject.GetType().GetNotNullableType();

    if (ConvertFromOpenXmlDelegates.TryGetValue((modelType, openXmlType), out var convertFromOpenXml))
      return (ModelElementType?)convertFromOpenXml(openXmlObject, modelType);

    if (SimpleValueConverter.TryConvertFrom<ModelElementType, DX.OpenXmlElement>(openXmlObject, out var result))
      return result;

    object? modelObject = Activator.CreateInstance(modelType)!;

    LoadData(modelObject, openXmlObject);
    return (ModelElementType?)modelObject;
  }

  /// <summary>
  /// Generic version of ConvertFrom that converts a collection of OpenXML elements to an instance of the specified model type.
  /// </summary>
  /// <typeparam name="ModelElementType">Type of the output model value</typeparam>
  /// <typeparam name="OpenXmlElementType">Type of the OpenXml element to find.</typeparam>
  /// <param name="openXmlObject">The collection of OpenXML elements to convert. Can be null.</param>
  /// <returns>The created model object, or null if <paramref name="openXmlObject"/> is null.</returns>
  public static ModelElementType? ConvertFrom<ModelElementType, OpenXmlElementType>(IEnumerable<OpenXmlElementType>? openXmlObject)
  {
    var modelType = typeof(ModelElementType).GetNotNullableType();
    var openXmlType = typeof(OpenXmlElementType).GetNotNullableType();


    if (ConvertFromOpenXmlDelegates.TryGetValue((modelType, openXmlType), out var convertFromOpenXml))
      return (ModelElementType?)convertFromOpenXml(openXmlObject, modelType);

    //if (SimpleValueConverter.TryConvertFrom<ModelElementType, OpenXmlElementTypes>(openXmlObject, out var result))
    //  return result;

    object? modelObject = Activator.CreateInstance(modelType)!;

    if (openXmlObject != null)
      LoadData(modelObject, openXmlObject);
    return (ModelElementType?)modelObject;
  }

  /// <summary>
  /// Updates the properties of the specified model object by synchronizing their values with the corresponding Open XML
  /// element properties.
  /// </summary>
  /// <remarks>This method iterates through all public instance properties of the model object and updates each
  /// property using the provided Open XML element and type. All properties are processed individually. Ensure that the
  /// model object and Open XML element are compatible for synchronization.</remarks>
  /// <param name="modelObject">The model object whose properties will be updated based on the Open XML element. Cannot be null.</param>
  /// <param name="openXmlObject">The Open XML element or other object containing the data to synchronize with the model object. Cannot be null.</param>
  /// <param name="openXmlType">The type of the Open XML element used to determine property mapping.
  /// If null then type of <paramref name="openXmlObject"/> will be used.</param>
  /// <returns>true if the <paramref name="openXmlObject"/> was successfully updated; otherwise, false.</returns>
  public static bool UpdateData(object modelObject, object openXmlObject, Type? openXmlType = null)
  {
    if (openXmlType == null)
      openXmlType = openXmlObject.GetType();
    var modelType = modelObject.GetType();
    if (TryUpdateUsingTypeUpdateDataMethod(modelObject, openXmlObject, openXmlType, modelType)) return true;

    bool done = false;
    if (TryUpdateModelProperties(modelObject, openXmlObject, openXmlType, modelType)) done = true;
    if (TryUpdateUsingItemAttribute(modelObject, openXmlObject, modelType)) { done = true; }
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
  public static bool TryUpdateUsingItemAttribute(object modelObject, object openXmlObject, Type modelType)
  {
    if (openXmlObject is DX.OpenXmlCompositeElement openXmlElement &&
        ModelTypeMapping.HasOpenXmlItemAttribute(modelType))
    {
      return UpdateElementCollection(modelObject, openXmlElement);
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
  public static bool TryUpdateModelProperties(object modelObject, object openXmlObject, Type openXmlType, Type modelType)
  {
    bool updated = false;
    foreach (var modelProperty in modelType.GetModelPropertiesInfo())
    {
      if (TryUpdateModelProperty(modelObject, modelProperty, openXmlObject, openXmlType)) updated = true;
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
  public static bool TryUpdateUsingTypeUpdateDataMethod(object modelObject, object openXmlObject, Type openXmlType, Type modelType)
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
  /// Updates the value of a property on an Open XML element to match the value of a corresponding property on a model
  /// object.
  /// </summary>
  /// <param name="modelObject">The source object containing the property value to copy. Cannot be null.</param>
  /// <param name="modelProperty">The property on the model object whose value will be read and applied to the Open XML element. Cannot be null.</param>
  /// <param name="openXmlObject">The Open XML element or other object whose property will be updated. Cannot be null.</param>
  /// <param name="openXmlProperty">The property on the Open XML element to update. Cannot be null.</param>
  /// <returns>True if the <paramref name="openXmlProperty"/> of the <paramref name="openXmlObject"/> was successfully updated; otherwise, false.</returns>
  public static bool TryUpdateOpenXmlProperty
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, PropertyInfo openXmlProperty)
  {
    var openXmlType = openXmlObject.GetType();
    return TryUpdateModelProperty(modelObject, modelProperty, openXmlObject, openXmlType);
  }

  /// <summary>
  /// Updates an Open XML element's property with the value from a model object's property.
  /// </summary>
  /// <param name="modelObject">The source model object.</param>
  /// <param name="modelProperty">The property from the model object.</param>
  /// <param name="openXmlObject">The target Open XML element or other object.</param>
  /// <param name="openXmlType">The type of the Open XML element.</param>
  /// <returns>True if the property was successfully updated; otherwise, false.</returns>
  public static bool TryUpdateModelProperty(object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType)
  {
    if (modelProperty.IsNotMapped == true)
      return false;

    var modelValue = modelProperty.GetValue(modelObject);
    return TryUpdateModelProperty(modelObject, modelProperty, openXmlObject, openXmlType, modelValue);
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
  public static bool TryUpdateModelProperty(object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType, object? modelValue)
  {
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
    else if (modelValue != null)
    {
      //Debug.WriteLine($"{modelObject.GetType().Name}.{modelProperty.Name}:{modelValue.GetType().Name}");
    }

    if (TryUpdateUsingPropertyUpdateDataMethod(modelObject, modelProperty, openXmlObject, openXmlType, modelValue)) return true;
    //if (TryUpdateUsingTypeUpdateDataMethod(modelObject, modelProperty, openXmlObject, openXmlType, modelValue)) return true;
    if (TryUpdateUsingElementAttribute(modelObject, modelProperty, openXmlObject, openXmlType, modelValue)) return true;
    if (TryUpdateUsingElementCollectionAttribute(modelObject, modelProperty, openXmlObject, openXmlType, modelValue)) return true;
    if (TryUpdateUsingPropertyMapping(modelObject, modelProperty, openXmlObject, openXmlType, modelValue)) return true;
    if (TryUpdateUsingOpenXmlAttribute(modelObject, modelProperty, openXmlObject, openXmlType, modelValue)) return true;
    //if (TryUpdateUsingValueConversion(modelObject, modelProperty, openXmlObject, openXmlType, modelValue)) return true;
    return false;
  }

  //public static bool TryUpdateUsingValueConversion
  //  (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType, object? modelValue)
  //{
  //  PropertyInfo[] openXmlProps;
  //  do
  //  {
  //    openXmlProps = openXmlType.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
  //    if (openXmlProps.Length > 1)
  //      return false;

  //    if (openXmlProps.Length == 1)
  //      break;

  //    if (openXmlType.BaseType != null && openXmlType.BaseType != typeof(object))
  //      openXmlType = openXmlType.BaseType;
  //    else
  //      return false;

  //  } while (true);

  //  if (openXmlProps.Length == 1)
  //  {
  //    var valProperty = openXmlProps[0];
  //    if (valProperty.CanWrite)
  //    {
  //      if (SimpleValueConverter.TryConvertTo(modelValue, valProperty.PropertyType, out var openXmlValue))
  //      {
  //        valProperty.SetValue(openXmlObject, openXmlValue);
  //        return true;
  //      }
  //    }
  //  }
  //  return false;
  //}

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
  public static bool TryUpdateUsingOpenXmlAttribute
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType, object? modelValue)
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
    return false;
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
  public static bool TryUpdateUsingPropertyMapping
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType, object? modelValue)
  {
    var openXmlProperty = modelProperty.GetOpenXmlPropertyInfo(modelObject.GetType(), openXmlType);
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
      if (openXmlValue == null && modelValue == null
          && modelObject is ILoadable loadableModel
          && loadableModel.HasDirectAccess
          && openXmlProperty.PropertyType.IsEqualOrSubclassOf(typeof(DX.OpenXmlElement))
          && currentOpenXmlValue is DX.OpenXmlElement)
      {
        return false;
      }

      if (openXmlValue != currentOpenXmlValue)
      {
        if (openXmlValue == null || openXmlProperty.PropertyType.IsInstanceOfType(openXmlValue))
        {
          //if (modelProperty.OpenXmlDefaultValue != null)
          //{
          //  if (openXmlValue is DX.OpenXmlElement openXmlElement)
          //  {
          //var defaultValue = modelProperty.OpenXmlDefaultValue.ToString();
          //if (!string.IsNullOrEmpty(defaultValue))
          //{
          //  var attributesToRemove = openXmlElement.GetAttributes()
          //    .Where(a => string.Equals(a.Value, defaultValue, StringComparison.OrdinalIgnoreCase))
          //    .ToArray();
          //  foreach (var attribute in attributesToRemove)
          //    openXmlElement.RemoveAttribute(attribute.LocalName, attribute.NamespaceUri);
          //}
          //  }
          //}
          if ((openXmlValue is DX.OpenXmlElement openXmlElement2) && openXmlElement2.Parent != null)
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
  public static bool TryUpdateUsingElementCollectionAttribute
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType, object? modelValue)
  {
    var modelPropertyInfo = modelObject.GetType().GetModelPropertyInfo(modelProperty.Name);
    if (modelPropertyInfo?.OpenXmlElementCollectionType != null)
    {
      UpdateChildElementCollection(modelObject, modelProperty, (DX.OpenXmlCompositeElement)openXmlObject, openXmlType, modelValue);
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
  public static bool TryUpdateUsingElementAttribute
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType, object? modelValue)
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
          Debug.Assert(modelValueTypeInfo != null, $"Model value type info not found for property {modelValueType}");
          openXmlChildType = modelValueTypeInfo!.OpenXmlType;
        }
      }
      UpdateChildElement(modelObject, modelProperty, (DX.OpenXmlCompositeElement)openXmlObject, openXmlType, openXmlChildType, modelValue);
      return true;
    }
    return false;
  }

  ///// <summary>
  ///// Attempts to update the specified property of a model object using data from the provided Open XML object and type.
  ///// Returns a value indicating whether the update was successful.
  ///// </summary>
  ///// <remarks>This method locates and invokes an update method based on the property type and the Open XML
  ///// type. The update method must accept a single parameter corresponding to the Open XML object.</remarks>
  ///// <param name="modelObject">The instance of the model object whose property is to be updated.</param>
  ///// <param name="modelProperty">The property of the model object to update. Must be a valid PropertyInfo representing a writable property.</param>
  ///// <param name="openXmlObject">The Open XML object containing the data to use for the update operation.</param>
  ///// <param name="openXmlType">The type of the Open XML object, used to determine the appropriate update method.</param>
  ///// <param name="modelValue">The value of the model property to be used for the update.</param>
  ///// <returns>true if the property was successfully updated using the corresponding update method; otherwise, false.</returns>
  ///// <exception cref="InvalidOperationException">Thrown if the update method for the specified property does not accept exactly one parameter.</exception>
  //public static bool TryUpdateUsingTypeUpdateDataMethod
  //  (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType, object? modelValue)
  //{
  //  var updateTypeMethod = ModelTypeMapping.GetUpdateDataMethod(modelProperty.PropertyType);
  //  if (updateTypeMethod != null)
  //  {
  //    var targetParameters = updateTypeMethod.GetParameters();
  //    if (targetParameters.Length == 1)
  //    {
  //      var propertyValue = modelProperty.GetValue(modelObject);
  //      if (propertyValue == null)
  //        return false;

  //      updateTypeMethod.InvokeDiag(propertyValue, [openXmlObject]);
  //      return true;
  //    }
  //    throw new InvalidOperationException(
  //      $"Invalid number of parameters in method {modelProperty.PropertyType}.{updateTypeMethod.Name}");
  //  }
  //  return false;
  //}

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
  public static bool TryUpdateUsingPropertyUpdateDataMethod
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject, Type openXmlType, object? modelValue)
  {
    var updatePropertyMethod = modelProperty.UpdateMethod;
    if (updatePropertyMethod != null)
    {
      updatePropertyMethod.InvokeDiag(modelObject, [openXmlObject]);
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
  public static bool UpdateChildElement
  (object modelObject, ModelPropertyInfo modelProperty, DX.OpenXmlCompositeElement openXmlElement, Type openXmlType,
    Type? openXmlChildType, object? modelValue)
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
        var existingChild = openXmlElement.ChildElements.FirstOrDefault(item => item.GetType() == openXmlChildType);
        if (existingChild != null)
          return false;
        openXmlChildElement = Activator.CreateInstance(openXmlChildType) as DX.OpenXmlElement ??
                              throw new InvalidOperationException(
                                $"Failed to create instance of Open XML child element " +
                                $"of type {openXmlChildType} for model property {modelProperty.Name}");
        AddChildUsingSchemaOrder(openXmlElement, openXmlChildElement, modelProperty.OpenXmlElementOrder);
      }
      else
      { // false or null
        var existingChild = openXmlElement.ChildElements.FirstOrDefault(item => item.GetType() == openXmlChildType);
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
      throw new InvalidOperationException($"Failed to create instance of Open XML child element " +
                                          $"of type {openXmlChildType} for model property {modelProperty.Name}");
    //if (openXmlChildElement is not DX.OpenXmlElement o)
    //  throw new InvalidOperationException($"Converted Open XML child element " +
    //                                      $"is not of type DX.OpenXmlElement for model property {modelProperty.Name}");

    var children = openXmlElement.ChildElements.Where(item => item.GetType() == openXmlChildType).ToArray();
    if (children.Length > 1)
      throw new InvalidOperationException($"Multiple child elements of type {openXmlChildType} " +
                                          $"found in Open XML element {openXmlType} for model property {modelProperty.Name}");
    if (children.Length == 1)
    {
      var child = children[0];
      if (String.Compare(child.OuterXml, openXmlChildElement.OuterXml, StringComparison.Ordinal) == 0)
        return false;
      openXmlElement.RemoveChild(child);
    }
    AddChildUsingSchemaOrder(openXmlElement, openXmlChildElement, modelProperty.OpenXmlElementOrder);
    return UpdateData(modelValue, openXmlChildElement);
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
  public static bool UpdateChildElementCollection
    (object modelObject, ModelPropertyInfo modelProperty, DX.OpenXmlCompositeElement openXmlElement, Type openXmlType, object? modelValue)
  {
    if (modelValue == null)
      return true;

    var modelPropertyType = modelProperty.PropertyType.GetNotNullableType();
    var collectionInterface = modelPropertyType.GetInterfaces()
      .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
    if (collectionInterface == null)
      throw new InvalidOperationException($"Model property {modelProperty.Name} must be a collection of known type.");

    var modelItemType = collectionInterface.GetGenericArguments().FirstOrDefault();
    if (modelItemType == null)
      throw new InvalidOperationException($"No item type declared in {modelPropertyType}.");

    var openXmlChildType = ModelTypeMapping.GetOpenXmlTypeForModelType(modelItemType) ??
                           modelProperty.OpenXmlElementCollectionType ??
                           ModelTypeMapping.GetOpenXmlItemType(modelPropertyType);
    if (openXmlChildType == null)
      throw new InvalidOperationException($"No Open XML type mapping found for type {modelItemType}");

    return DoUpdateElementCollection((IEnumerable)modelProperty.GetValue(modelObject)!, openXmlElement, openXmlChildType);
  }

  /// <summary>
  /// This method to updates a collection of child elements in an Open XML element
  /// based on the model object items. 
  /// </summary>
  /// <param name="modelObject">The source model object.</param>
  /// <param name="openXmlElement">The target Open XML element.</param>
  /// <exception cref="InvalidOperationException">Thrown if the update fails.</exception>
  public static bool UpdateElementCollection(object modelObject, DX.OpenXmlCompositeElement openXmlElement)
  {
    var modelType = modelObject.GetType();
    var collectionInterface = modelType.GetInterfaces()
      .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
    if (collectionInterface == null)
      throw new InvalidOperationException($"{modelType} must be a collection of known type.");

    var modelItemType = collectionInterface.GetGenericArguments().FirstOrDefault();
    if (modelItemType == null)
      throw new InvalidOperationException($"No item type declared in {modelType}.");

    var openXmlChildType = ModelTypeMapping.GetOpenXmlTypeForModelType(modelItemType) ??
                           ModelTypeMapping.GetOpenXmlItemType(modelType);
    if (openXmlChildType == null)
      throw new InvalidOperationException($"No Open XML type mapping found for type {modelItemType}");

    return DoUpdateElementCollection((IEnumerable)modelObject, openXmlElement, openXmlChildType);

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
    var concreteOpenXmlChildTypes = modelElementsCollection
      .Select(modelElement =>
        ModelTypeMapping.GetOpenXmlTypeForModelType(modelElement.GetType().GetNotNullableType()) ?? openXmlChildType)
      .Distinct()
      .ToArray();

    // For broadly-typed collections (e.g. IEnumerable<ModelElement>), openXmlChildType can be DX.OpenXmlElement.
    // In such cases, removing all assignable children would also remove non-item children like w:rPr from w:r.
    // Limit matching/removal to concrete child types inferred from actual model items.
    bool broadChildType = openXmlChildType == typeof(DX.OpenXmlElement)
                          || openXmlChildType == typeof(DX.OpenXmlCompositeElement)
                          || openXmlChildType == typeof(object);

    bool IsCollectionChild(DX.OpenXmlElement child)
    {
      if (broadChildType)
      {
        if (concreteOpenXmlChildTypes.Length == 0)
          return false;
        return concreteOpenXmlChildTypes.Any(t => t.IsAssignableFrom(child.GetType()));
      }
      return openXmlChildType.IsAssignableFrom(child.GetType());
    }

    var children = openXmlElement.ChildElements.Where(IsCollectionChild).ToArray();
    if (modelElementsCollection.Count() != children.Count())
    {
      foreach (var child in children)
        openXmlElement.RemoveChild(child);
      foreach (var modelElement in modelElementsCollection)
      {
        var concreteOpenXmlChildType =
          ModelTypeMapping.GetOpenXmlTypeForModelType(modelElement.GetType().GetNotNullableType()) ?? openXmlChildType;
        var child = ConvertTo(modelElement, concreteOpenXmlChildType);
        if (child is not DX.OpenXmlElement childElement)
          throw new InvalidOperationException($"Converted Open XML child element is not of a DX.OpenXmlElement");

        AddChildElementUsingSchema(openXmlElement, childElement, openXmlChildType);
      }
    }
    return true;
  }

  /// <summary>
  /// Adds a child OpenXmlElement using schema order.
  /// </summary>
  /// <remarks>
  /// This method uses parent AddChild method which fails if a child element of the specified type already exists.
  /// In this case, the method will insert the child element after the last existing child of the specified type.
  /// </remarks>
  /// <param name="parentElement">The openXml parent element to add child element to</param>
  /// <param name="childElement">The child element to add</param>
  /// <param name="openXmlChildType">The child element type used when more elements can be added</param>
  /// <returns>True if the child element was added; false when the child element is already a child of the parent element.</returns>
  public static bool AddChildElementUsingSchema
    (this DX.OpenXmlCompositeElement parentElement, DX.OpenXmlElement childElement, Type openXmlChildType)
  {
    if (childElement.Parent == parentElement)
      return false;

    if (childElement.Parent != null)
      childElement.Remove();

    var lastReference =
      parentElement.ChildElements.LastOrDefault(item => item.GetType().IsEqualOrSubclassOf(openXmlChildType));

    if (lastReference != null)
      parentElement.InsertAfter(childElement, lastReference);
    else
      parentElement.AddChild(childElement);
    return true;
  }

  /// <summary>
  /// Adds a child element to the specified parent element using model metadata order from <see cref="OpenXmlElementAttribute"/>.
  /// </summary>
  /// <param name="parentElement">The parent Open XML composite element.</param>
  /// <param name="childElement">The child element to add.</param>
  /// <param name="childOrder">Optional explicit order value to use for insertion.</param>
  /// <returns><see langword="true"/> when the child element is added.</returns>
  public static bool AddChildUsingSchemaOrder(this DX.OpenXmlCompositeElement parentElement, DX.OpenXmlElement childElement, int? childOrder = null)
  {
    if (childElement.Parent == parentElement)
      return false;

    //if (childOrder == null)
    //  childOrder = GetOpenXmlElementOrder(parentElement.GetType(), childElement.GetType());
    if (childOrder == null)
    {
      if (childElement.Parent != null && childElement.Parent != parentElement)
        childElement.Remove();
      if (childElement.GetType().Name == "ConditionalFormatStyle")
        parentElement.AddChild(childElement);
      else
        parentElement.AddChild(childElement);
      return true;
    }

    DX.OpenXmlElement? insertAfter = null;
    foreach (DX.OpenXmlElement existing in parentElement.ChildElements)
    {
      var existingOrder = GetOpenXmlElementOrder(parentElement.GetType(), existing.GetType());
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

  private static readonly ConcurrentDictionary<Type, Dictionary<Type, int>> OpenXmlChildOrderByParentType = new();

  private static int? GetOpenXmlElementOrder(Type parentOpenXmlType, Type childOpenXmlType)
  {
    var orderMap = OpenXmlChildOrderByParentType.GetOrAdd(parentOpenXmlType, BuildOpenXmlChildOrderMap);
    if (orderMap.TryGetValue(childOpenXmlType, out var directOrder))
      return directOrder;

    foreach (var entry in orderMap)
    {
      if (entry.Key.IsAssignableFrom(childOpenXmlType))
        return entry.Value;
    }

    return null;
  }

  private static Dictionary<Type, int> BuildOpenXmlChildOrderMap(Type parentOpenXmlType)
  {
    var result = new Dictionary<Type, int>();

    Type? parentModelType;
    try
    {
      parentModelType = OpenXmlElementMapper.GetModelElementType(parentOpenXmlType, false);
    }
    catch
    {
      parentModelType = null;
    }

    if (parentModelType == null)
      return result;

    foreach (var modelProperty in parentModelType.GetModelPropertiesInfo())
    {
      var elementTypes = modelProperty.OpenXmlElementTypes;
      var elementOrder = modelProperty.OpenXmlElementOrder;
      if (elementTypes == null || elementOrder == null)
        continue;

      var normalizedOrder = NormalizeOpenXmlElementOrder(elementOrder);

      if (normalizedOrder == null)
        continue;

      foreach (var elementType in elementTypes)
      {
        if (!result.TryGetValue(elementType, out var existingOrder) || normalizedOrder.Value < existingOrder)
          result[elementType] = normalizedOrder.Value;
      }
    }

    return result;
  }

  private static int? NormalizeOpenXmlElementOrder(int? order)
  {
    if (!order.HasValue || order.Value < 0)
      return null;
    return order.Value;
  }

  /// <summary>
  /// Loads data to model object from OpenXml object. This method will try to find a load method for the specified types and invoke it if available.
  /// </summary>
  /// <param name="modelObject">The target model object that will receive the loaded data.</param>
  /// <param name="openXmlObject">The Open XML object containing the data to be loaded into the model object.</param>
  public static bool LoadData(object modelObject, object openXmlObject)
  {
    (modelObject as ILoadable)?.SetBackstageObject(openXmlObject);
    (modelObject as ILoadable)?.SetIsLoading(true);
    var modelType = modelObject.GetType();
    var openXmlType = openXmlObject.GetType();
    var modelTypeInfo = modelType.GetModelTypeInfo();
    if (TryLoadUsingTypeLoadDataMethod(modelObject, modelTypeInfo, openXmlObject, openXmlType)) return true;
    bool ok = false;
    if (TryLoadModelProperties(modelObject, modelTypeInfo, openXmlObject, modelType, openXmlType)) ok = true;
    if (TryLoadUsingItemAttribute(modelObject, modelTypeInfo, openXmlObject, modelType)) ok = true;
    if (TryLoadUsingContentProperty(modelObject, modelTypeInfo, openXmlObject, modelType)) ok = true;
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
  /// <param name="openXmlType">The type of the Open XML object, used to identify the appropriate load method on the model object.</param>
  /// <returns>true if the data was successfully loaded into the model object; otherwise, false.</returns>
  public static bool TryLoadUsingTypeLoadDataMethod
    (object modelObject, ModelTypeInfo modelTypeInfo, object openXmlObject, Type openXmlType)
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
  /// <param name="openXmlItemType">The type of the model object, used to determine if the OpenXmlItemAttribute is present.</param>
  public static bool TryLoadUsingItemAttribute(object modelObject, ModelTypeInfo modelTypeInfo, object openXmlObject, Type openXmlItemType)
  {
    if (openXmlObject is DX.OpenXmlCompositeElement openXmlElement &&
        modelTypeInfo.OpenXmlItemType != null)
    {
      return TryLoadCollectionChildren(modelObject, openXmlElement, openXmlItemType);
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
  /// <param name="openXmlItemType">The type of the model object, used to determine if the OpenXmlItemAttribute is present.</param>
  public static bool TryLoadUsingContentProperty(object modelObject, ModelTypeInfo modelTypeInfo, object openXmlObject, Type openXmlItemType)
  {
    if (openXmlObject is DX.OpenXmlCompositeElement openXmlElement &&
        modelTypeInfo.ModelPropertiesInfo?.ContentProperty != null)
    {
      var contentPropertyValue = modelTypeInfo.ModelPropertiesInfo.ContentProperty.GetValue(modelObject);
      if (contentPropertyValue != null)
        return TryLoadCollectionChildren(contentPropertyValue, openXmlElement, openXmlItemType);
    }
    return false;
  }

  /// <summary>
  /// Attempts to load writable properties from the specified Open XML object into the provided model object, based on
  /// the given types.
  /// </summary>
  /// <remarks>Only properties that are writable and not marked with the NotMapped attribute are considered for
  /// loading. This method iterates through the model's properties and attempts to assign values from the Open XML
  /// object where applicable.</remarks>
  /// <param name="modelObject">The target model object whose properties will be populated.</param>
  /// <param name="openXmlObject">The Open XML object containing the data to be loaded into the model properties.</param>
  /// <param name="modelType">The type of the model object, used to identify which properties can be set.</param>
  /// <param name="openXmlType">The type of the Open XML object, used to determine how to extract data for the model properties.</param>
  /// <returns>true if at least one property was successfully loaded; otherwise, false.</returns>
  public static bool TryLoadModelProperties(object modelObject, object openXmlObject, Type modelType, Type openXmlType)
  => TryLoadModelProperties(modelObject, modelType.GetModelTypeInfo(), openXmlObject, modelType, openXmlType);

  /// <summary>
  /// Attempts to load writable properties from the specified Open XML object into the provided model object, based on
  /// the given types.
  /// </summary>
  /// <remarks>Only properties that are writable and not marked with the NotMapped attribute are considered for
  /// loading. This method iterates through the model's properties and attempts to assign values from the Open XML
  /// object where applicable.</remarks>
  /// <param name="modelObject">The target model object whose properties will be populated.</param>
  /// <param name="modelTypeInfo">The type information of the model object, used to identify which properties can be set.</param>
  /// <param name="openXmlObject">The Open XML object containing the data to be loaded into the model properties.</param>
  /// <param name="modelType">The type of the model object, used to identify which properties can be set.</param>
  /// <param name="openXmlType">The type of the Open XML object, used to determine how to extract data for the model properties.</param>
  /// <returns>true if at least one property was successfully loaded; otherwise, false.</returns>
  public static bool TryLoadModelProperties(object modelObject, ModelTypeInfo modelTypeInfo, object openXmlObject, Type modelType, Type openXmlType)
  {
    bool loaded = false;
    foreach (var modelPropertyInfo in modelTypeInfo.ModelPropertiesInfo!.Properties)
    {
      if (!modelPropertyInfo.IsNotMapped)
      {
        if (LoadProperty(modelObject, modelPropertyInfo, openXmlObject)) loaded = true;
      }
    }
    return loaded;
  }

  /// <summary>
  /// Loads data from an Open XML element into a model object's property.
  /// </summary>
  /// <param name="modelObject">The target model object.</param>
  /// <param name="modelProperty">The property to set on the model object.</param>
  /// <param name="openXmlObject">The source Open XML element or other object.</param>
  /// <returns>true if the property was successfully loaded; otherwise, false.</returns>
  public static bool LoadProperty(object modelObject, ModelPropertyInfo modelProperty, object openXmlObject)
  {
    if (TryLoadUsingPropertyLoadDataMethod(modelObject, modelProperty, openXmlObject)) return true;
    if (TryLoadUsingTypeLoadDataMethod(modelObject, modelProperty, openXmlObject)) return true;
    if (TryLoadUsingElementAttribute(modelObject, modelProperty, openXmlObject)) return true;
    if (TryLoadUsingElementCollectionAttribute(modelObject, modelProperty, openXmlObject)) return true;
    if (TryLoadUsingPropertyMapping(modelObject, modelProperty, openXmlObject)) return true;

    return false;
  }

  /// <summary>
  /// Attempts to load a value from an Open XML object into a specified property of a model object using property mapping.
  /// </summary>
  /// <remarks>This method supports both simple and complex property types, converting or instantiating values
  /// as necessary to match the model property's type. The conversion process ensures compatibility between Open XML
  /// values and the model's expected types.</remarks>
  /// <param name="modelObject">The target object whose property will be set with the value retrieved from the Open XML object.</param>
  /// <param name="modelProperty">The property information of the model object that is to be assigned a value from the Open XML object.</param>
  /// <param name="openXmlObject">The Open XML object from which the value is extracted for mapping to the model property.</param>
  /// <returns>true if the value was successfully loaded and assigned to the model property; otherwise, false.</returns>
  public static bool TryLoadUsingPropertyMapping(object modelObject, ModelPropertyInfo modelProperty, object openXmlObject)
  {
    if (modelProperty.OpenXmlPropertyDirectAccess == true)
      return false;
    var openXmlType = openXmlObject.GetType();
    var openXmlProperty = modelProperty.GetOpenXmlPropertyInfo(modelObject.GetType(), openXmlType);
    if (openXmlProperty is not null)
    {
      var openXmlValue = openXmlProperty.GetValue(openXmlObject);
      if (openXmlValue != null)
      {
        var modelPropertyType = modelProperty.PropertyType.GetNotNullableType();

        if (modelPropertyType.IsSimpleValueType())
        {
          var modelValue = ConvertFrom(openXmlValue, modelPropertyType);
          //if (modelValue == null && modelProperty.OpenXmlDefaultValue != null)
          //{
          //  openXmlValue = GetOpenXmlDefaultValue(openXmlProperty);
          //  modelValue = ConvertFrom(openXmlValue, modelPropertyType);
          //}
          //if (modelValue != null && !modelPropertyType.IsInstanceOfType(modelValue))
          //{
          //  modelValue = SimpleValueConverter.ConvertFrom(modelValue, modelPropertyType);
          //}
          //modelValue = ConvertValue(modelValue, modelPropertyType);
          modelProperty.SetValue(modelObject, modelValue);
          return true;
        }
        else
        {
          var modelValue = Activator.CreateInstance(modelProperty.PropertyType)!;
          (modelValue as ILoadable)?.LoadData(openXmlValue, null);
          modelProperty.SetValue(modelObject, modelValue);
          return true;
        }
      }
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
  /// <param name="modelProperty">The property of the model object that is expected to be decorated with the OpenXmlElementCollectionAttribute.</param>
  /// <param name="openXmlObject">The OpenXmlCompositeElement instance containing the child elements to be loaded.</param>
  /// <returns>true if the child elements were successfully loaded into the model object's property; otherwise, false.</returns>
  public static bool TryLoadUsingElementCollectionAttribute
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject)
  {
    if (modelProperty?.OpenXmlElementCollectionType != null &&
        openXmlObject is DX.OpenXmlCompositeElement compositeElementCollection)
    {
      TryLoadChildElementCollection(modelObject, modelProperty, compositeElementCollection, modelProperty.OpenXmlElementCollectionType);
      return true;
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
  /// <param name="modelProperty">The property of the model object that is decorated with the OpenXmlElementAttribute, indicating the mapping to the
  /// Open XML element.</param>
  /// <param name="openXmlObject">The Open XML object from which the child element is loaded. Must be an instance of DX.OpenXmlCompositeElement to
  /// succeed.</param>
  /// <returns>true if the child element was successfully loaded into the model property; otherwise, false.</returns>
  public static bool TryLoadUsingElementAttribute
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject)
  {
    if (modelProperty?.OpenXmlElementTypes != null && openXmlObject is DX.OpenXmlCompositeElement compositeElement)
    {
      LoadChildElement(modelObject, modelProperty, compositeElement, modelProperty.OpenXmlElementTypes.First());
      return true;
    }
    return false;
  }

  /// <summary>
  /// Attempts to populate a property of a model object with data from an Open XML object using a model type loading method.
  /// </summary>
  /// <remarks>This method locates and invokes a loading method based on the property type and Open XML type.
  /// The loading method must accept exactly one parameter, which is enforced by an assertion.</remarks>
  /// <param name="modelObject">The instance of the model object containing the property to be populated.</param>
  /// <param name="modelProperty">The property information for the model property that will receive the loaded data.</param>
  /// <param name="openXmlObject">The Open XML object that provides the data to be loaded into the model property.</param>
  /// <returns>true if the data was successfully loaded into the model property; otherwise, false.</returns>
  public static bool TryLoadUsingTypeLoadDataMethod
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject)
  {
    Type openXmlType = openXmlObject.GetType();
    var loadTypeMethod = modelProperty.LoadMethod;
    if (loadTypeMethod != null)
    {
      Debug.Assert(loadTypeMethod.GetParameters().Length == 1,
        $"Load method {loadTypeMethod} should have exactly one parameter");
      var propertyValue = modelProperty.GetValue(modelObject);
      if (propertyValue == null)
      {
        propertyValue = Activator.CreateInstance(modelProperty.PropertyType!)!;
        loadTypeMethod.InvokeDiag(propertyValue, [openXmlObject]);
        modelProperty.SetValue(modelObject, propertyValue);
        return true;
      }
    }
    return false;
  }

  /// <summary>
  /// Attempts to load data into a model object's property using a custom load method defined for the model property.
  /// </summary>
  /// <param name="modelObject">The model object to load data into.</param>
  /// <param name="modelProperty">The property of the model object to set.</param>
  /// <param name="openXmlObject">The Open XML object containing the data.</param>
  /// <returns>True if the data was successfully loaded using a custom load method; otherwise, false.</returns>
  public static bool TryLoadUsingPropertyLoadDataMethod
    (object modelObject, ModelPropertyInfo modelProperty, object openXmlObject)
  {
    Type openXmlType = openXmlObject.GetType();
    var loadPropertyMethod = modelProperty.LoadMethod;
    if (loadPropertyMethod != null)
    {

      object? propertyValue = null;
      if (loadPropertyMethod.GetParameters().Length == 1)
      {
        propertyValue = loadPropertyMethod.InvokeDiag(modelObject, [openXmlObject]);
      }
      else if (loadPropertyMethod.GetParameters().Length == 2)
      {
        propertyValue = loadPropertyMethod.InvokeDiag(modelObject, [modelProperty.PropertyInfo, openXmlObject]);
      }
      else
        throw new InvalidOperationException($"Load method {loadPropertyMethod} has an unsupported number of parameters");

      if (loadPropertyMethod.ReturnType != typeof(void) && propertyValue != null)
      {
        if (!modelProperty.PropertyType.IsInstanceOfType(propertyValue))
          propertyValue = ConvertValue(propertyValue, modelProperty.PropertyType);
        modelProperty.SetValue(modelObject, propertyValue);
      }
      return true;
    }
    return false;
  }

  /// <summary>
  /// Loads a child element from an Open XML element into a model object's property, based on the specified Open XML type and child type.
  /// </summary>
  /// <param name="modelObject">The model object to load the child element into.</param>
  /// <param name="modelProperty">The model property to set the value of.</param>
  /// <param name="openXmlElement">The Open XML element to load the child element from.</param>
  /// <param name="openXmlChildType">The Open XML child type of the element.</param>
  /// <exception cref="InvalidOperationException"></exception>
  public static void LoadChildElement(object modelObject, ModelPropertyInfo modelProperty, DX.OpenXmlCompositeElement openXmlElement,
    Type? openXmlChildType)
  {
    var modelPropertyType = modelProperty.PropertyType;
    var openXmlType = openXmlElement.GetType();
    if (openXmlChildType == null)
    {
      // If no specific openXmlChildType is provided, use the model property's type to determine the Open XML type.
      openXmlChildType = ModelTypeMapping.GetOpenXmlTypeForModelType(modelPropertyType);
      if (openXmlChildType == null)
        throw new InvalidOperationException($"No Open XML type mapping found " +
                                            $"for model property {modelProperty.Name} of type {modelPropertyType}");
    }

    var children = openXmlElement.ElementsOfType(openXmlChildType)
      .Select(child => ResolveTypedChildElement(child, openXmlChildType)).Where(child => child != null)
      .Cast<DX.OpenXmlElement>().ToArray();
    if (children.Length > 1)
      throw new InvalidOperationException($"Multiple child elements of type {openXmlChildType} " +
                                          $"found in Open XML element {openXmlType} for model property {modelProperty.Name}");

    foreach (var childElement in children)
    {
      var modelValue = ConvertFrom(childElement, modelPropertyType);
      if (modelValue != null && !modelPropertyType.IsInstanceOfType(modelValue))
        throw new InvalidOperationException(
          $"Converted value {modelValue} is not of type {modelPropertyType} for model property {modelProperty.Name}");

      modelProperty.SetValue(modelObject, modelValue);
      return;
    }
  }

  /// <summary>
  /// Loads a collection of child elements from an Open XML element into a model object's property, based on the specified Open XML type.
  /// </summary>
  /// <param name="modelObject">The model object to load the child elements into.</param>
  /// <param name="modelProperty">The model property to set the value of.</param>
  /// <param name="openXmlElement">The Open XML element to load the child elements from.</param>
  /// <param name="openXmlItemType"></param>
  /// <exception cref="InvalidOperationException"></exception>
  public static void TryLoadChildElementCollection
  (object modelObject, ModelPropertyInfo modelProperty, DX.OpenXmlCompositeElement openXmlElement,
    Type openXmlItemType)
  {
    var modelPropertyType = modelProperty.PropertyType;

    object? modelValue = modelProperty.GetValue(modelObject);
    if (modelValue == null)
    {
      modelValue = Activator.CreateInstance(modelPropertyType)!;
      TryLoadCollectionChildren(modelValue, openXmlElement, openXmlItemType);
      modelProperty.SetValue(modelObject, modelValue);
    }
    else
      TryLoadCollectionChildren(modelValue, openXmlElement, openXmlItemType);
  }

  /// <summary>
  /// Helper method to load child elements from an Open XML element into a model object's collection property.
  /// </summary>
  /// <param name="modelCollection">The model collection to load the child elements into.</param>
  /// <param name="openXmlElement">The Open XML element to load the child elements from.</param>
  /// <param name="openXmlItemType"></param>
  /// <exception cref="InvalidOperationException"></exception>
  public static bool TryLoadCollectionChildren(object modelCollection, DX.OpenXmlCompositeElement openXmlElement, Type openXmlItemType)
  {
    var modelPropertyType = modelCollection.GetType();
    if (!TryGetCollectionLoadMetadata(modelPropertyType, out var modelItemType, out var openXmlChildType))
      return false;

    var collectionType = modelCollection.GetType();
    var modelAddMethod = collectionType.GetMethod("Add", [modelItemType]);
    if (modelAddMethod == null)
      throw new InvalidOperationException($"No Add method found in collection type {collectionType}");

    var modelClearMethod = collectionType.GetMethod("Clear", []);
    if (modelClearMethod == null)
      throw new InvalidOperationException($"No Clear method found in collection type {collectionType}");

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
        throw new InvalidOperationException($"Converted model Item is not compatible to {modelItemType}");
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
  public static bool TryGetCollectionLoadMetadata(Type collectionType, out Type modelItemType, out Type openXmlChildType)
  {
    modelItemType = null!;
    openXmlChildType = null!;
    var collectionInterface = collectionType.GetInterfaces()
      .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICollection<>));
    if (collectionInterface == null)
      return false;

    var itemType = collectionInterface.GetGenericArguments().FirstOrDefault();
    if (itemType == null)
      return false;

    modelItemType = itemType;

    openXmlChildType = ModelTypeMapping.GetOpenXmlTypeForModelType(modelItemType) ?? typeof(DX.OpenXmlElement);

    return true;
  }

  /// <summary>
  /// Helper method to get resolved child elements of a specific Open XML type from a parent Open XML element.
  /// </summary>
  /// <param name="openXmlElement">The parent Open XML element.</param>
  /// <param name="openXmlChildType">The expected type of the child Open XML elements.</param>
  /// <returns>An array of resolved child elements of the specified type.</returns>
  public static DX.OpenXmlElement[] GetResolvedChildElements(DX.OpenXmlElement openXmlElement, Type openXmlChildType)
  {
    return openXmlElement.ChildElements
      .Select(child => ResolveTypedChildElement(child, openXmlChildType))
      .Where(child => child != null)
      .Cast<DX.OpenXmlElement>()
      .ToArray();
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
  public static DX.OpenXmlElement? ResolveTypedChildElement(DX.OpenXmlElement childElement, Type openXmlChildType)
  {
    var childType = childElement.GetType();
    if (openXmlChildType.IsAssignableFrom(childType) && childElement is not DX.OpenXmlUnknownElement)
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

    //prototype.Load(childElement.OuterXml);
    //var outerXmlCtor = typeof(DX.OpenXmlElement).GetConstructor([typeof(string)]);
    //if (outerXmlCtor == null)
    //  return null;
    try
    {
      var outerXmlSetter = typeof(DX.OpenXmlElement)
        .GetProperty("OuterXml", BindingFlags.Public | BindingFlags.Instance)?.GetSetMethod(true);
      if (outerXmlSetter != null)
      {
        outerXmlSetter.InvokeDiag(prototype, [childElement.OuterXml]);
        var parseMethod = openXmlChildType.GetMethod("ParseXml", BindingFlags.NonPublic | BindingFlags.Instance);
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
  public static object? ConvertValue(object? value, Type targetType)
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

  /// <param name="modelType">The model type to search for properties</param>
  extension(Type modelType)
  {


    /// <summary>
    /// Gets the writable OpenXML properties of the specified OpenXML type.
    /// </summary>
    /// <returns>Array of writable OpenXML properties</returns>
    /// <remarks>Properties declared in DX.OpenXmlElement are ignored</remarks>
    public PropertyInfo[] GetOpenXmlProperties()
    {
      return modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(prop =>
          prop.GetIndexParameters().Length == 0 && prop.CanWrite && prop.DeclaringType != typeof(DX.OpenXmlElement))
        .ToArray();
    }
  }

  /// <summary>
  /// Tries to registers a lazy load for a model collection from openXmlObject.
  /// </summary>
  /// <param name="modelCollection">The target model object collection.</param>
  /// <param name="openXmlObject">The source Open XML element or other object.</param>
  /// <returns>true if the lazy load was successfully registered; otherwise, false.</returns>
  public static bool TryRegisterLazyLoad(object modelCollection, DX.OpenXmlCompositeElement openXmlObject)
  {
    var modelType = modelCollection.GetType();
    if (ModelTypeMapping.IsLazyLoad(modelType))
    {
      if (modelCollection is not ILoadable lazyLoadable)
        throw new InvalidOperationException($"Model collection of type {modelType} is marked as lazy loadable but does not implement ILazyLoadable.");
      lazyLoadable.SetBackstageObject(openXmlObject);
      return true;
    }
    return false;
  }

}

