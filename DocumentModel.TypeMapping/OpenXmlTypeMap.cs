using System.Runtime.Serialization;
using System.Xml.Serialization;

using DocumentModel.Attributes;

using Qhta.TypeUtils;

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
public static class OpenXmlTypeMap
{

  private static readonly Dictionary<Type, ModelTypeInfo> _modelTypeInfoCache = new Dictionary<Type, ModelTypeInfo>();

  ///// <summary>
  ///// Gets the <see cref="ModelTypeInfo"/> for the specified type. If the information is already cached, it retrieves it from the cache; otherwise, it creates a new instance and caches it for future use.
  ///// </summary>
  ///// <param name="aType">The type for which to get the <see cref="ModelTypeInfo"/>.</param>
  ///// <returns>The <see cref="ModelTypeInfo"/> for the specified type.</returns>
  //// ReSharper disable once ConvertToExtensionBlock
  //public static ModelTypeInfo GetModelTypeInfo(this Type aType)
  //{
  //  if (_modelTypeInfoCache.TryGetValue(aType, out var modelTypeInfo))
  //  {
  //    return modelTypeInfo;
  //  }

  //  modelTypeInfo = new ModelTypeInfo(aType.GetTypeInfo());
  //  _modelTypeInfoCache[aType] = modelTypeInfo;
  //  modelTypeInfo.ModelPropertiesInfo = InternalGetSerializablePropertiesInfo(aType);
  //  return modelTypeInfo;
  //}

  /// <summary>
  /// Gets the serializable properties of the given and split them into two groups: those that are marked with the <see cref="XmlAttributeAttribute"/> and those that are not.
  /// Properties that are value types, strings, or have a static "Parse" method are also considered attribute properties.
  /// Content property is identified by the <see cref="ContentPropertyAttribute"/> and is included in the result if present. The result is cached for future calls.
  /// </summary>
  /// <param name="aType">The type whose properties are to be split.</param>
  /// <returns>A <see cref="ModelPropertiesInfo"/> object containing the attribute properties, element properties, and an optional content property.</returns>
  public static ModelPropertiesInfo GetDataMemberProperties(this Type aType)
  {
    if (!_modelTypeInfoCache.TryGetValue(aType, out var modelTypeInfo))
    {
      modelTypeInfo = new ModelTypeInfo(aType.GetTypeInfo());
      _modelTypeInfoCache[aType] = modelTypeInfo;
    }
    if (modelTypeInfo.SerializablePropertiesInfo == null)
    {
      modelTypeInfo.SerializablePropertiesInfo =
        TryGetGeneratedSerializablePropertiesInfo(aType, out var generatedInfo)
          ? generatedInfo
          : InternalGetSerializablePropertiesInfo(aType);
    }
    return modelTypeInfo.SerializablePropertiesInfo;
  }

  /// <summary>
  /// Gets the serializable properties of the given and split them into two groups: those that are marked with the <see cref="XmlAttributeAttribute"/> and those that are not.
  /// Properties that are value types, strings, or have a static "Parse" method are also considered attribute properties.
  /// Content property is identified by the <see cref="ContentPropertyAttribute"/> and is included in the result if present. The result is cached for future calls.
  /// </summary>
  /// <param name="aType">The type whose properties are to be split.</param>
  /// <returns>A <see cref="ModelPropertiesInfo"/> object containing the attribute properties, element properties, and an optional content property.</returns>
  public static ModelPropertiesInfo GetSerializablePropertiesInfo(this Type aType)
  {
    if (!_modelTypeInfoCache.TryGetValue(aType, out var modelTypeInfo))
    {
      modelTypeInfo = new ModelTypeInfo(aType.GetTypeInfo());
      _modelTypeInfoCache[aType] = modelTypeInfo;
    }
    if (modelTypeInfo.SerializablePropertiesInfo == null)
    {
      modelTypeInfo.SerializablePropertiesInfo =
        TryGetGeneratedSerializablePropertiesInfo(aType, out var generatedInfo)
          ? generatedInfo
          : InternalGetSerializablePropertiesInfo(aType);
    }
    return modelTypeInfo.SerializablePropertiesInfo;
  }

  private static bool TryGetGeneratedSerializablePropertiesInfo(Type aType, out ModelPropertiesInfo modelPropertiesInfo)
  {
    modelPropertiesInfo = null!;
    if (!OpenXmlSerializableRegistry.TryGet(aType, out var precomputed))
      return false;

    var allProperties = aType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
    var propertiesByName = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
    foreach (var propertyInfo in allProperties)
    {
      if (!propertiesByName.ContainsKey(propertyInfo.Name))
        propertiesByName.Add(propertyInfo.Name, propertyInfo);
    }

    static PropertyInfo[] ResolveProperties(Dictionary<string, PropertyInfo> source, IEnumerable<string> names)
    {
      var list = new List<PropertyInfo>();
      foreach (var name in names)
      {
        if (source.TryGetValue(name, out var propertyInfo))
          list.Add(propertyInfo);
      }
      return list.ToArray();
    }

    modelPropertiesInfo = new ModelPropertiesInfo
    {
      SerializableProperties = ResolveProperties(propertiesByName, precomputed.SerializablePropertyNames),
      AttributeProperties = ResolveProperties(propertiesByName, precomputed.AttributePropertyNames),
      ElementProperties = ResolveProperties(propertiesByName, precomputed.ElementPropertyNames),
      ContentProperty = precomputed.ContentPropertyName != null && propertiesByName.TryGetValue(precomputed.ContentPropertyName, out var contentProperty)
        ? contentProperty
        : null
    };

    return true;
  }

  /// <summary>
  /// Gets the serializable properties of the given and split them into two groups: those that are marked with the <see cref="XmlAttributeAttribute"/> and those that are not.
  /// Properties that are value types, strings, or have a static "Parse" method are also considered attribute properties.
  /// Content property is identified by the <see cref="ContentPropertyAttribute"/> and is included in the result if present.
  /// </summary>
  /// <param name="aType">The type whose properties are to be split.</param>
  /// <returns>A <see cref="ModelPropertiesInfo"/> object containing the attribute properties, element properties, and an optional content property.</returns>
  private static ModelPropertiesInfo InternalGetSerializablePropertiesInfo(Type aType)
  {
    var serializableProperties = InternalGetSerializableProperties(aType);
    var contentPropertyName = aType.GetCustomAttributeDiag<ContentPropertyAttribute>()?.PropertyName;
    PropertyInfo? contentProperty = null;
    var attributePropertiesList = new List<PropertyInfo>();
    var elementPropertiesList = new List<PropertyInfo>();

    foreach (var property in serializableProperties)
    {
      if (property.Name == contentPropertyName)
        contentProperty = property;
      else
        if (property.GetCustomAttributeDiag<XmlAttributeAttribute>() != null)
          attributePropertiesList.Add(property);
        else
          if (property.GetCustomAttributeDiag<XmlElementAttribute>() != null)
            attributePropertiesList.Add(property);
          else
          {
            var propType = property.PropertyType.GetNotNullableType();
            if (propType.IsValueType || propType == typeof(string) ||
                propType.GetMethod("Parse", BindingFlags.Public | BindingFlags.Static) != null)
              attributePropertiesList.Add(property);
            else
              elementPropertiesList.Add(property);
          }
    }
    return new ModelPropertiesInfo
    {
      SerializableProperties = serializableProperties.ToArray(),
      AttributeProperties = attributePropertiesList.ToArray(),
      ElementProperties = elementPropertiesList.ToArray(),
      ContentProperty = contentProperty
    };
  }

  /// <summary>
  /// Static method that retrieves the properties of a given type that should be serialized to XML. It filters out properties that are not readable, not writable, or marked with the <see cref="XmlIgnoreAttribute"/>.
  /// </summary>
  /// <param name="aType">The type whose serializable properties are to be retrieved.</param>
  /// <returns>An array of <see cref="PropertyInfo"/> objects representing the serializable properties of the specified type.</returns>
  private static PropertyInfo[] InternalGetSerializableProperties(Type aType)
  {

    var allProperties = aType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
    var contentPropertyName = aType.GetCustomAttributeDiag<ContentPropertyAttribute>()?.PropertyName;

    var serializablePropertiesList = new List<PropertyInfo>();
    foreach (var property in allProperties)
    {
      if ((property.CanRead && (property.CanWrite || property.PropertyType.IsEnumerable()) && !property.IsIndexer()) &&
          property.GetCustomAttributeDiag<XmlIgnoreAttribute>() == null
          && (property.GetCustomAttributeDiag<DataMemberAttribute>() != null || property.Name == contentPropertyName))
      {
        serializablePropertiesList.Add(property);
      }
    }
    var result = serializablePropertiesList.ToArray();
    return result;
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
  /// <param name="openXmlType">The OpenXml type to update data.</param>
  /// <remarks>
  /// Attempts to find a method name specified in the OpenXmlUpdateDataAttribute applied to the model type.
  /// </remarks>
  /// <returns>A method info is found; otherwise, null.</returns>
  public static MethodInfo? GetUpdateDataMethod(Type modelType, Type openXmlType)
  {
    var methodName = modelType.GetCustomAttributeDiag<OpenXmlUpdateDataAttribute>(true)?.MethodName;
    if (methodName != null)
    {
      var methodInfo = modelType
        .GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      if (methodInfo != null)
        return methodInfo;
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
