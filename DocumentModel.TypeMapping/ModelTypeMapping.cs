namespace DocumentModel;

/// <summary>
/// Defines a delegate to convert an object from OpenXml to a model type.
/// </summary>
/// <param name="openXmlValue">OpenXml object to convert from. It can be a simple OpenXml value or OpenXmlElement.</param>
/// <param name="modelType">Model object type to convert to.</param>
/// <returns>Converted model object of the specified type.</returns>
public delegate object? ConvertFromOpenXmlDelegate(object? openXmlValue, Type modelType);

/// <summary>
/// Defines a delegate to convert an object from a model to OpenXml.
/// </summary>
/// <param name="modelValue">Model object to convert from.</param>
/// <param name="openXmlType">OpenXml object to convert to. It can be a simple OpenXml value or OpenXmlElement.</param>
/// <returns>Converted OpenXml object of the specified type.</returns>

public delegate object? ConvertToOpenXmlDelegate(object? modelValue, Type openXmlType);

/// <summary>
/// Provides a mapping between DocumentModel element types and their corresponding OpenXML types.
/// </summary>
public static class ModelTypeMapping
{

  private static readonly Dictionary<Type, ModelTypeInfo> _modelTypeInfoCache = new Dictionary<Type, ModelTypeInfo>();


  /// <summary>
  /// Gets the serializable properties of the given and split them into two groups: those that are marked with the <see cref="XmlAttributeAttribute"/> and those that are not.
  /// Properties that are value types, strings, or have a static "Parse" method are also considered attribute properties.
  /// Content property is identified by the <see cref="ContentPropertyAttribute"/> and is included in the result if present. The result is cached for future calls.
  /// </summary>
  /// <param name="aType">The type whose properties are to be split.</param>
  /// <returns>A <see cref="ModelPropertiesInfo"/> object containing the attribute properties, element properties, and an optional content property.</returns>
  // ReSharper disable ConvertToExtensionBlock
  // ReSharper disable InvokeAsExtensionMember
  public static ModelPropertiesInfo GetDataMemberProperties(this Type aType)
  {
    if (!_modelTypeInfoCache.TryGetValue(aType, out var modelTypeInfo))
    {
      modelTypeInfo = new ModelTypeInfo(aType.GetTypeInfo());
      _modelTypeInfoCache[aType] = modelTypeInfo;
    }
    if (modelTypeInfo.ModelPropertiesInfo == null)
    {
      modelTypeInfo.ModelPropertiesInfo =
        TryGetGeneratedModelPropertiesInfo(aType, out var generatedInfo)
          ? generatedInfo
          : InternalGetModelPropertiesInfo(aType);
    }
    return modelTypeInfo.ModelPropertiesInfo;
  }

  /// <summary>
  /// Gets cached <see cref="ModelPropertyInfo"/> for a known property name.
  /// </summary>
  /// <param name="aType">Model type that owns the property.</param>
  /// <param name="propertyName">Property name to search for.</param>
  /// <returns>Cached property metadata when found; otherwise, null.</returns>
  public static ModelPropertyInfo? GetModelPropertyInfo(this Type aType, string propertyName)
  {
    if (string.IsNullOrEmpty(propertyName))
      return null;

    if (!_modelTypeInfoCache.TryGetValue(aType, out var modelTypeInfo))
    {
      modelTypeInfo = new ModelTypeInfo(aType.GetTypeInfo());
      _modelTypeInfoCache[aType] = modelTypeInfo;
    }

    if (modelTypeInfo.ModelPropertiesInfo == null)
      modelTypeInfo.ModelPropertiesInfo = TryGetGeneratedModelPropertiesInfo(aType, out var generatedInfo)
        ? generatedInfo
        : InternalGetModelPropertiesInfo(aType);

    return modelTypeInfo.ModelPropertiesInfo.PropertiesByName.TryGetValue(propertyName, out var modelPropertyInfo)
      ? modelPropertyInfo
      : null;
  }

  /// <summary>
  /// Gets the content property of the given type, if present. The content property is identified by the <see cref="ContentPropertyAttribute"/> and is included in the result if present. The result is cached for future calls.
  /// </summary>
  /// <param name="aType">The type whose content property is to be retrieved.</param>
  /// <returns>The content property of the given type, or null if no content property is present.</returns>
  public static ModelPropertyInfo? GetContentPropertyInfo(this Type aType)
  {
    var modelPropertiesInfo = GetDataMemberProperties(aType);
    return modelPropertiesInfo.ContentProperty;
  }

  /// <summary>
  /// Gets the serializable properties of the given and split them into two groups: those that are marked with the <see cref="XmlAttributeAttribute"/> and those that are not.
  /// Properties that are value types, strings, or have a static "Parse" method are also considered attribute properties.
  /// Content property is identified by the <see cref="ContentPropertyAttribute"/> and is included in the result if present. The result is cached for future calls.
  /// </summary>
  /// <param name="aType">The type whose properties are to be split.</param>
  /// <returns>A <see cref="ModelPropertiesInfo"/> object containing the attribute properties, element properties, and an optional content property.</returns>
  public static ModelPropertiesInfo GetModelPropertiesInfo(this Type aType)
  {
    if (!_modelTypeInfoCache.TryGetValue(aType, out var modelTypeInfo))
    {
      modelTypeInfo = new ModelTypeInfo(aType.GetTypeInfo());
      _modelTypeInfoCache[aType] = modelTypeInfo;
    }
    if (modelTypeInfo.ModelPropertiesInfo == null)
    {
      modelTypeInfo.ModelPropertiesInfo =
        TryGetGeneratedModelPropertiesInfo(aType, out var generatedInfo)
          ? generatedInfo
          : InternalGetModelPropertiesInfo(aType);
    }
    return modelTypeInfo.ModelPropertiesInfo;
  }

  private static bool TryGetGeneratedModelPropertiesInfo(Type aType, out ModelPropertiesInfo modelPropertiesInfo)
  {
    modelPropertiesInfo = null!;
    if (!ModelTypeRegistry.TryGet(aType, out var precomputed))
      return false;

    var allProperties = aType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
    var propertiesByName = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
    foreach (var propertyInfo in allProperties)
    {
      // ReSharper disable once CanSimplifyDictionaryLookupWithTryAdd
      if (!propertiesByName.ContainsKey(propertyInfo.Name))
        propertiesByName.Add(propertyInfo.Name, propertyInfo);
    }

    //static ModelPropertyInfo[] ResolveProperties(Dictionary<string, PropertyInfo> source, IEnumerable<ModelPropertyInfo> precomputed)
    //{
    //  var list = new List<ModelPropertyInfo>();
    //  foreach (var precomputedProperty in precomputed)
    //  {
    //    if (source.TryGetValue(precomputedProperty.PropertyInfo.Name, out var propertyInfo))
    //      list.Add(precomputedProperty);
    //  }
    //  return list.ToArray();
    //}

    modelPropertiesInfo = new ModelPropertiesInfo
    {
      Properties = precomputed.ModelProperties
    };

    return true;
  }

  /// <summary>
  /// Gets the model properties of the given type by reflecting on the type and recognize properties attributes.
  /// First, it retrieves all public instance properties of the specified type and creates a <see cref="ModelPropertyInfo"/> object for each property.
  /// Next, it checks if the type has a <see cref="ContentPropertyAttribute"/> and identifies the content property if present.
  /// It recognizes serializable properties by checking if they can be read, can be written to (or are enumerable),
  /// and are not indexers.
  /// It also checks for the presence of the <see cref="XmlIgnoreAttribute"/>
  /// and <see cref="DataMemberAttribute"/> to determine if a property is serializable.
  /// Those properties that are marked with the <see cref="XmlAttributeAttribute"/> are considered attribute properties.
  /// Properties that are value types, strings, or have a static "Parse" method are also considered attribute properties.
  /// Content property is identified by the <see cref="ContentPropertyAttribute"/> and is included in the result if present.
  /// </summary>
  /// <param name="aType">The type whose model properties are to be retrieved.</param>
  /// <returns>A <see cref="ModelPropertiesInfo"/> object containing model property infos.</returns>
  private static ModelPropertiesInfo InternalGetModelPropertiesInfo(Type aType)
  {
    var modelProperties =
   aType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
     .Select(item => new ModelPropertyInfo(item)).ToArray();
    var contentPropertyName = aType.GetCustomAttributeDiag<ContentPropertyAttribute>()?.PropertyName;

    foreach (var modelPropertyInfo in modelProperties)
    {
      var property = modelPropertyInfo.PropertyInfo;

      modelPropertyInfo.IsNotMapped = property.GetCustomAttributes(true)
        .Any(attribute => attribute.GetType().Name == "NotMappedAttribute");
      modelPropertyInfo.IsSerializable = IsSerializableProperty(property);

      modelPropertyInfo.IsXmlIgnore = property.GetCustomAttribute<XmlIgnoreAttribute>() != null;
      if (modelPropertyInfo.IsXmlIgnore)
        continue;
      if (property.Name == contentPropertyName)
      {
        modelPropertyInfo.IsContentProperty = true;
        modelPropertyInfo.IsSerializable = true;
      }
      else
      {
        if (modelPropertyInfo.IsSerializable)
        {
          var openXmlElementAttribute = property.GetCustomAttribute<OpenXmlElementAttribute>();
          if (openXmlElementAttribute != null)
            modelPropertyInfo.OpenXmlElementType = openXmlElementAttribute.OpenXmlType;

          if (property.GetCustomAttributeDiag<XmlAttributeAttribute>() is { } xmlAttributeAttribute)
          {
            modelPropertyInfo.IsXmlAttribute = true;
            var xmlName = xmlAttributeAttribute.AttributeName;
            if (!string.IsNullOrEmpty(xmlName))
              modelPropertyInfo.XmlName = xmlName;
          }
          else if (property.GetCustomAttributeDiag<XmlElementAttribute>() is { } xmlElementAttribute)
          {
            modelPropertyInfo.IsXmlElement = true;
            var xmlName = xmlElementAttribute.ElementName;
            if (!string.IsNullOrEmpty(xmlName))
              modelPropertyInfo.XmlName = xmlName;
          }
          else if (property.GetCustomAttributeDiag<XmlArrayAttribute>() is { } xmlArrayAttribute)
          {
            modelPropertyInfo.IsXmlArray = true;
            var xmlName = xmlArrayAttribute.ElementName;
            if (!string.IsNullOrEmpty(xmlName))
              modelPropertyInfo.XmlName = xmlName;
          }
          else
          {
            var propType = property.PropertyType.GetNotNullableType();
            if (propType.IsValueType || propType == typeof(string) ||
                propType.GetMethod("Parse", BindingFlags.Public | BindingFlags.Static) != null)
              modelPropertyInfo.IsXmlAttribute = true;
            else
              modelPropertyInfo.IsXmlElement = true;
          }
        }
      }
    }
    return new ModelPropertiesInfo
    {
      Properties = modelProperties
    };
  }


  private static bool IsSerializableProperty(PropertyInfo property)
  {
    return
      (property.CanRead && (property.CanWrite || property.PropertyType.IsEnumerable()) && !property.IsIndexer()) &&
      property.GetCustomAttributeDiag<XmlIgnoreAttribute>() == null &&
      (property.GetCustomAttributeDiag<DataMemberAttribute>() != null);

  }

  /// <summary>
  /// Retrieves the corresponding OpenXML type for the specified model element type.
  /// </summary>
  /// <param name="modelType">The type of the model element for which to obtain the mapped OpenXML type. Cannot be null.</param>
  /// <remarks>Corresponding OpenXML types are determined by the OpenXmlTypeAttribute applied to model element types.</remarks>
  /// <returns>The OpenXML type that is mapped to the specified model element type, or null if not found.</returns>
  public static Type? GetOpenXmlTypeForModelType(Type modelType)
  {
    if (modelType.GetCustomAttributeDiag<OpenXmlTypeAttribute>() is { } openXmlTypeAttr)
      return openXmlTypeAttr.Type;

    var openXmlItemAttrs = modelType.GetCustomAttributes<OpenXmlItemAttribute>().ToArray();
    if (openXmlItemAttrs.Length > 1)
      throw new InvalidOperationException($"Multiple OpenXML item type mappings for model element type {modelType}");

    var openXmlItemAttr = openXmlItemAttrs.FirstOrDefault();
    if (openXmlItemAttr is not null)
      return openXmlItemAttr.Type;

    var typeCandidates = Assembly.Load(nameof(DocumentFormat.OpenXml)).GetTypes().Where(t => t.Name == modelType.Name).ToList();

    if (typeCandidates.Count > 1)
      throw new InvalidOperationException($"Ambiguous OpenXML type mapping for model element type {modelType}");

    return typeCandidates.FirstOrDefault();
  }

  /// <summary>
  /// Retrieves the update data method information for the model type.
  /// This method is used to update the OpenXml element with the model property value.
  /// </summary>
  /// <param name="modelType">The type of the model element for which to find the appropriate method.</param>
  /// <returns>A method info is found; otherwise, null.</returns>
  public static MethodInfo? GetUpdateDataMethod(Type modelType)
  {
    if (!_modelTypeInfoCache.TryGetValue(modelType, out var modelTypeInfo))
    {
      modelTypeInfo = new ModelTypeInfo(modelType.GetTypeInfo());
      _modelTypeInfoCache[modelType] = modelTypeInfo;
    }

    if (modelTypeInfo.UpdateMethod != null)
      return modelTypeInfo.UpdateMethod;

    if (ModelTypeRegistry.TryGet(modelType, out var precomputed) && !string.IsNullOrEmpty(precomputed.UpdateMethodName))
    {
      if (precomputed.UpdateMethodName != null)
        modelTypeInfo.UpdateMethod = modelType.GetMethod(precomputed.UpdateMethodName,
          BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      if (modelTypeInfo.UpdateMethod != null)
        return modelTypeInfo.UpdateMethod;
    }

    return null;
  }

  /// <summary>
  /// Retrieves the load data method information for the model type.
  /// This method is used to load data from the OpenXml element with to the model type value.
  /// </summary>
  /// <param name="modelType">The type of the model element for which to find the appropriate method.</param>
  /// <param name="openXmlType">The OpenXml type to update data.</param>
  /// <remarks>
  /// Attempts to find a method name specified in the OpenXmlLoadDataAttribute applied to the model type.
  /// </remarks>
  /// <returns>A method info is found; otherwise, null.</returns>
  public static MethodInfo? GetLoadDataMethod(Type modelType, Type openXmlType)
  {

    var methodName = modelType.GetCustomAttributeDiag<OpenXmlLoadDataAttribute>(true)?.MethodName;
    if (methodName != null)
    {
      var methodInfo = modelType.GetMethod(methodName,
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      if (methodInfo != null)
        return methodInfo;
    }

    return null;
  }
}
