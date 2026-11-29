
// ReSharper disable ConvertToExtensionBlock
// ReSharper disable InvokeAsExtensionMember

using System.Collections.Concurrent;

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
  /// <summary>
  /// Initializes the model type mapping by scanning the specified assembly for OpenXml type mappings. This method should be called once during application startup to ensure that all model types are properly mapped to their corresponding OpenXml types.
  /// </summary>
  /// <param name="assembly">The assembly to scan for OpenXml type mappings.</param>
  public static void Initialize(Assembly assembly)
  {
    OpenXmlElementMapper.InitializeOpenXmlTypeMappings(assembly);
  }

  private static readonly Dictionary<Type, ModelTypeInfo> _modelTypeInfoCache = new Dictionary<Type, ModelTypeInfo>();
  private static readonly ConcurrentDictionary<Type, bool> DataContractFlags = new();
  private static readonly ConcurrentDictionary<Type, string> ContentPropertyNames = new();

  /// <summary>
  /// Gets whether the type has a DataContract attribute, using generated metadata when available.
  /// </summary>
  public static bool IsDataContract(this Type type)
  {
    if (ModelTypeRegistry.TryGet(type, out var precomputed) && precomputed.IsDataContract.HasValue)
      return precomputed.IsDataContract.Value;
    return DataContractFlags.GetOrAdd(type, t =>
      Attribute.IsDefined(t, typeof(System.Runtime.Serialization.DataContractAttribute), inherit: true));
  }

  private const string OpenXmlItemAttributeTypeName = "DocumentModel.OpenXmlItemAttribute";
  private const string OpenXmlTypeAttributeTypeName = "DocumentModel.OpenXmlTypeAttribute";
  private const string OpenXmlPropertyAttributeTypeName = "DocumentModel.OpenXmlPropertyAttribute";
  private const string OpenXmlAttributeAttributeTypeName = "DocumentModel.OpenXmlAttributeAttribute";
  private const string OpenXmlDefaultValueAttributeTypeName = "DocumentModel.Attributes.OpenXmlDefaultValueAttribute";
  private const string OpenXmlDefaultValueAttributeTypeNameLegacy = "DocumentModel.OpenXmlDefaultValueAttribute";
  private const string OpenXmlElementCollectionAttributeTypeName = "DocumentModel.OpenXmlElementCollectionAttribute";
  private const string DirectAccessAttributeTypeName = "DocumentModel.DirectAccessAttribute";
  private const string LazyLoadAttributeTypeName = "DocumentModel.LazyLoadAttribute";

  /// <summary>
  /// Gets the cached <see cref="ModelTypeInfo"/> for the specified model type. If not present, it creates a new instance and caches it.
  /// </summary>
  /// <param name="aType">The model type for which to get the cached <see cref="ModelTypeInfo"/>.</param>
  /// <returns>The cached <see cref="ModelTypeInfo"/> for the specified model type.</returns>
  public static ModelTypeInfo GetModelTypeInfo(this Type aType)
  {
    var modelTypeInfo = GetOrCreateModelTypeInfo(aType);
    return modelTypeInfo;
  }

  /// <summary>
  /// Gets the serializable properties of the given and split them into two groups: those that are marked with the <see cref="XmlAttributeAttribute"/> and those that are not.
  /// Properties that are value types, strings, or have a static "Parse" method are also considered attribute properties.
  /// Content property is identified by the <see cref="ContentPropertyAttribute"/> and is included in the result if present. The result is cached for future calls.
  /// </summary>
  /// <param name="aType">The type whose properties are to be split.</param>
  /// <returns>A <see cref="ModelPropertiesInfo"/> object containing the attribute properties, element properties, and an optional content property.</returns>

  public static ModelPropertiesInfo GetDataMemberProperties(this Type aType)
  {
    var modelTypeInfo = GetOrCreateModelTypeInfo(aType);
    if (modelTypeInfo.ModelPropertiesInfo == null)
    {
      modelTypeInfo.ModelPropertiesInfo =
        TryGetGeneratedModelPropertiesInfo(aType, out var generatedInfo)
          ? generatedInfo
          : InternalGetModelPropertiesInfo(aType);
    }
    //EnsureContentPropertyInfo(aType, modelTypeInfo.ModelPropertiesInfo);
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

    var modelTypeInfo = GetOrCreateModelTypeInfo(aType);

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
    var modelTypeInfo = GetOrCreateModelTypeInfo(aType);
    if (modelTypeInfo.ModelPropertiesInfo == null)
    {
      modelTypeInfo.ModelPropertiesInfo =
        TryGetGeneratedModelPropertiesInfo(aType, out var generatedInfo)
          ? generatedInfo
          : InternalGetModelPropertiesInfo(aType);
    }
    EnsureContentPropertyInfo(aType, modelTypeInfo.ModelPropertiesInfo);
    return modelTypeInfo.ModelPropertiesInfo;
  }

  private static void EnsureContentPropertyInfo(Type modelType, ModelPropertiesInfo modelPropertiesInfo)
  {
    if (modelPropertiesInfo.ContentProperty != null)
      return;

    var contentPropertyName = ContentPropertyNames.GetOrAdd(modelType,
      type => type.GetCustomAttribute<ContentPropertyAttribute>(inherit: true)?.PropertyName ?? string.Empty);
    if (string.IsNullOrEmpty(contentPropertyName))
      return;

    if (!modelPropertiesInfo.PropertiesByName.TryGetValue(contentPropertyName, out var contentProperty))
      contentProperty = modelPropertiesInfo.Properties
        .FirstOrDefault(p => p.Name.Equals(contentPropertyName, StringComparison.OrdinalIgnoreCase));

    if (contentProperty == null)
      return;

    contentProperty.IsContentProperty = true;
    contentProperty.IsSerializable = true;
  }

  /// <summary>
  /// Gets the array of ModelPropertyInfo for the given type with an option to sort them by SortOrder.
  /// </summary>
  /// <returns>Array of writable model properties</returns>
  public static ModelPropertyInfo[] GetModelProperties(this Type aType, bool sorted = false)
  {
    var result = aType.GetModelPropertiesInfo().Where(property=>property.CanWrite).ToArray();
    if (sorted)
    {
      Array.Sort(result, (x, y) =>
      {
        var xOrder = x.SortOrder ?? -1;
        var yOrder = y.SortOrder ?? -1;
        return xOrder.CompareTo(yOrder);
      });
    }
    return result;
  }

  /// <summary>
  /// Gets a value indicating whether the specified model type has OpenXml item mapping metadata.
  /// </summary>
  /// <param name="modelType">Model type to inspect.</param>
  /// <returns>True if OpenXmlItem metadata exists; otherwise false.</returns>
  public static bool HasOpenXmlItemAttribute(Type modelType)
  {
    var info = GetOrCreateModelTypeInfo(modelType);
    EnsureOpenXmlItemInfo(modelType, info);
    return info.OpenXmlItemAttributeCount > 0;
  }

  /// <summary>
  /// Gets the mapped OpenXml item type for the specified model type.
  /// </summary>
  /// <param name="modelType">Model type to inspect.</param>
  /// <returns>The mapped OpenXml item type, if any.</returns>
  public static Type? GetOpenXmlItemType(Type modelType)
  {
    var info = GetOrCreateModelTypeInfo(modelType);
    EnsureOpenXmlItemInfo(modelType, info);
    return info.OpenXmlItemType;
  }

  /// <summary>
  /// Tries to get the precomputed model properties info for the given type from the <see cref="ModelTypeRegistry"/>.
  /// </summary>
  /// <param name="aType">The type whose precomputed model properties info is to be retrieved.</param>
  /// <param name="modelPropertiesInfo">When this method returns, contains the precomputed model properties info if available; otherwise, null.</param>
  /// <returns>true if the precomputed model properties info was found; otherwise, false.</returns>
  private static bool TryGetGeneratedModelPropertiesInfo(Type aType, out ModelPropertiesInfo modelPropertiesInfo)
  {
    modelPropertiesInfo = null!;
    if (!ModelTypeRegistry.TryGet(aType, out var precomputed))
      return false;

    //var allProperties = aType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
    //var propertiesByName = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
    //foreach (var propertyInfo in allProperties)
    //{
    //  // ReSharper disable once CanSimplifyDictionaryLookupWithTryAdd
    //  if (!propertiesByName.ContainsKey(propertyInfo.Name))
    //    propertiesByName.Add(propertyInfo.Name, propertyInfo);
    //}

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
       .Where(item => !item.IsIndexer())
       .Select(item => new ModelPropertyInfo(item)).ToArray();

    var contentPropertyName = aType.GetCustomAttributeDiag<ContentPropertyAttribute>()?.PropertyName;

    foreach (var modelPropertyInfo in modelProperties)
    {
      var property = modelPropertyInfo.PropertyInfo;
      modelPropertyInfo.IsDataMember = property.CustomAttributes
        .Any(attribute => attribute.AttributeType.FullName == "System.Runtime.Serialization.DataMemberAttribute");
      modelPropertyInfo.IsXmlIgnore = property.GetCustomAttributeDiag<XmlIgnoreAttribute>() != null;

      modelPropertyInfo.IsNotMapped = Attribute.GetCustomAttributes(property, true)
        .Any(attribute => attribute.GetType().FullName == "System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute");
      modelPropertyInfo.IsOpenXmlNotMapped = Attribute.IsDefined(property, typeof(OpenXmlNotMappedAttribute), true);
      modelPropertyInfo.IsSerializable = IsSerializableProperty(property, modelPropertyInfo.IsXmlIgnore, modelPropertyInfo.IsDataMember);
      var loadMethodName = GetPropertyMethodName(property, "DocumentModel.OpenXmlLoadDataAttribute");
      if (!string.IsNullOrEmpty(loadMethodName))
        modelPropertyInfo.LoadMethod = aType.GetMethod(loadMethodName,
          BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      var updateMethodName = GetPropertyMethodName(property, "DocumentModel.OpenXmlUpdateDataAttribute");
      if (!string.IsNullOrEmpty(updateMethodName))
        modelPropertyInfo.UpdateMethod = aType.GetMethod(updateMethodName,
          BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      var (openXmlPropertyName, openXmlPropertyDirectAccess) = GetOpenXmlPropertyInfo(property);
      modelPropertyInfo.OpenXmlPropertyName = openXmlPropertyName;
      modelPropertyInfo.OpenXmlPropertyDirectAccess = openXmlPropertyDirectAccess;
      var (openXmlAttributeName, openXmlAttributeDirectAccess, openXmlAttributeType) = GetOpenXmlAttributeInfo(property);
      modelPropertyInfo.OpenXmlAttributeName = openXmlAttributeName;
      modelPropertyInfo.OpenXmlAttributeDirectAccess = openXmlAttributeDirectAccess;
      modelPropertyInfo.OpenXmlAttributeType = openXmlAttributeType;
      modelPropertyInfo.DefaultValue = property.GetCustomAttributeDiag<System.ComponentModel.DefaultValueAttribute>()?.Value;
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
          {
            modelPropertyInfo.OpenXmlElementTypes = [openXmlElementAttribute.OpenXmlType];
            modelPropertyInfo.OpenXmlElementOrder = openXmlElementAttribute.Order;
          }
          else
          {
            var openXmlElementsAttribute = property.GetCustomAttribute<OpenXmlElementsAttribute>();
            if (openXmlElementsAttribute != null)
            {
              modelPropertyInfo.OpenXmlElementTypes = openXmlElementsAttribute.OpenXmlTypes;
              modelPropertyInfo.OpenXmlElementOrder = openXmlElementsAttribute.Order;
            }
            else
            {
              var openXmlElementCollectionAttribute = property.GetCustomAttributeDiag<OpenXmlElementCollectionAttribute>();
              if (openXmlElementCollectionAttribute != null)
              {
                modelPropertyInfo.OpenXmlElementCollectionType = openXmlElementCollectionAttribute.OpenXmlType;
                modelPropertyInfo.OpenXmlElementOrder = openXmlElementCollectionAttribute.Order;
              }
            }
          }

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


  private static bool IsSerializableProperty(PropertyInfo property, bool isXmlIgnore, bool isDataMember)
  {
    return
      (property.CanRead && (property.CanWrite || property.PropertyType.IsEnumerable()) && !property.IsIndexer()) &&
      !isXmlIgnore &&
      isDataMember;

  }


  /// <summary>
  /// Retrieves the corresponding OpenXML types for the specified model element type.
  /// </summary>
  /// <param name="modelType">The type of the model element for which to obtain the mapped OpenXML type. Cannot be null.</param>
  /// <remarks>Corresponding OpenXML types are determined by the OpenXmlTypeAttribute applied to model element types.</remarks>
  /// <returns>The OpenXML type array that is mapped to the specified model element type, or null if not found.</returns>
  public static Type? GetOpenXmlTypeForModelType(Type modelType)
  {
    var typeCandidates = GetOpenXmlTypesForModelType(modelType);
    if (typeCandidates.Length>1)
      throw new InvalidOperationException($"Multiple OpenXml types found for model type {modelType.FullName}: {string.Join(", ", typeCandidates.Select(t => t.FullName))}");
    return typeCandidates?.FirstOrDefault();
  }

  /// <summary>
  /// Retrieves the corresponding OpenXML types for the specified model element type.
  /// </summary>
  /// <param name="modelType">The type of the model element for which to obtain the mapped OpenXML type. Cannot be null.</param>
  /// <remarks>Corresponding OpenXML types are determined by the OpenXmlTypeAttribute applied to model element types.</remarks>
  /// <returns>The OpenXML type array that is mapped to the specified model element type, or empty array if not found.</returns>
  public static Type[] GetOpenXmlTypesForModelType(Type modelType)
  {
    if (modelType.IsAbstract)
    {
      var abstractTypeCandidates = OpenXmlElementMapper.GetOpenXmlElementTypes(modelType);
      if (abstractTypeCandidates.Length > 0)
        return abstractTypeCandidates;
      var modelTypeInfo = GetOrCreateModelTypeInfo(modelType);
      if (modelTypeInfo.KnownTypes.Length>0)
        return modelTypeInfo.KnownTypes.SelectMany(GetOpenXmlTypesForModelType).ToArray();
      return Array.Empty<Type>();
    }
    var typeCandidates = OpenXmlElementMapper.GetOpenXmlElementTypes(modelType);

    return typeCandidates;
  }

  /// <summary>
  /// Retrieves the corresponding model type for the specified OpenXML type.
  /// </summary>
  /// <param name="openXmlType">The OpenXML type for which to obtain the mapped model type. Cannot be null.</param>
  /// <returns>The model type that is mapped to the specified OpenXML type, or null if not found.</returns>
  public static Type? GetModelTypeForOpenXmlType(Type openXmlType)
  {
    if (openXmlType.IsAbstract)
    {
      return null;
    }
    return  OpenXmlElementMapper.GetModelElementType(openXmlType);
  }

  /// <summary>
  /// Retrieves the update data method information for the model type.
  /// This method is used to update the OpenXml element with the model property value.
  /// </summary>
  /// <param name="modelType">The type of the model element for which to find the appropriate method.</param>
  /// <returns>A method info is found; otherwise, null.</returns>
  public static MethodInfo? GetUpdateDataMethod(Type modelType)
  {
    var modelTypeInfo = GetOrCreateModelTypeInfo(modelType);
    return modelTypeInfo.UpdateMethod;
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
    var modelTypeInfo = GetOrCreateModelTypeInfo(modelType);
    return modelTypeInfo.LoadMethod;
  }

  /// <summary>
  /// Gets or creates a ModelTypeInfo for the specified model type. If the ModelTypeInfo is already cached, it returns the cached instance; otherwise, it creates a new instance, populates it with metadata, and caches it for future use.
  /// </summary>
  /// <param name="modelType">The model type for which to get or create the ModelTypeInfo.</param>
  /// <returns>The cached or newly created ModelTypeInfo for the specified model type.</returns>
  private static ModelTypeInfo GetOrCreateModelTypeInfo(Type modelType)
  {
    if (!_modelTypeInfoCache.TryGetValue(modelType, out var modelTypeInfo))
    {
      modelTypeInfo = new ModelTypeInfo(modelType.GetTypeInfo())
      {
        IsDataContract = modelType.IsDataContract()
      };
      if (ModelTypeRegistry.TryGet(modelType, out var precomputed))
      {
        modelTypeInfo.ModelItemType = precomputed.ModelItemTypeInitialized
          ? precomputed.ModelItemType
          : GetCollectionItemType(modelType);
        modelTypeInfo.XmlRootName = precomputed.XmlRootName;
        modelTypeInfo.XmlRootNamespace = precomputed.XmlRootNamespace;
        modelTypeInfo.HasDirectAccess = precomputed.HasDirectAccess;
        modelTypeInfo.IsLazyLoad = precomputed.IsLazyLoad;
        modelTypeInfo.HasProperties = precomputed.HasProperties;
        modelTypeInfo.LoadMethod = !string.IsNullOrEmpty(precomputed.LoadMethodName)
          ? modelType.GetMethod(precomputed.LoadMethodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
          : null;
        modelTypeInfo.UpdateMethod = !string.IsNullOrEmpty(precomputed.UpdateMethodName)
          ? modelType.GetMethod(precomputed.UpdateMethodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
          : null;
        modelTypeInfo.OpenXmlType = precomputed.OpenXmlType;
        modelTypeInfo.KnownTypes = precomputed.KnownTypes;
        modelTypeInfo.ModelPropertiesInfo = new ModelPropertiesInfo { Properties = precomputed.ModelProperties };
      }
      else
      {
        modelTypeInfo.ModelItemType = GetCollectionItemType(modelType);
        var (xmlRootName, xmlRootNamespace) = GetXmlRootInfo(modelType);
        modelTypeInfo.XmlRootName = xmlRootName;
        modelTypeInfo.XmlRootNamespace = xmlRootNamespace;
        modelTypeInfo.HasDirectAccess = IsEnabledAttribute(modelType, DirectAccessAttributeTypeName);
        modelTypeInfo.IsLazyLoad = IsEnabledAttribute(modelType, LazyLoadAttributeTypeName);
        var methodName = GetTypeMethodName(modelType, "DocumentModel.OpenXmlLoadDataAttribute");
        if (methodName != null)
        {
          modelTypeInfo.LoadMethod = modelType.GetMethod(methodName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        }
        methodName = GetTypeMethodName(modelType, "DocumentModel.OpenXmlUpdateDataAttribute");
        if (methodName != null)
        {
          modelTypeInfo.UpdateMethod = modelType.GetMethod(methodName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        }
        modelTypeInfo.OpenXmlType = GetTypeOpenXmlType(modelType);
        modelTypeInfo.KnownTypes = modelType
          .GetCustomAttributes<System.Runtime.Serialization.KnownTypeAttribute>()
          .Select(attribute => attribute.Type)
          .Where(knownType => knownType != null)
          .Distinct()
          .Cast<Type>()
          .ToArray();
        modelTypeInfo.ModelPropertiesInfo = InternalGetModelPropertiesInfo(modelType);
        modelTypeInfo.HasProperties = modelTypeInfo.ModelPropertiesInfo.Properties.Any(p => p.IsDataMember);

      }
      _modelTypeInfoCache[modelType] = modelTypeInfo;
    }

    return modelTypeInfo;
  }

  private static Type? GetCollectionItemType(Type modelType)
  {
    return modelType.GetInterfaces()
      .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICollection<>))
      ?.GetGenericArguments().FirstOrDefault();
  }

  /// <summary>
  /// Ensures that the OpenXml item mapping metadata for the specified model type is initialized in the provided ModelTypeInfo instance.
  /// </summary>
  /// <param name="modelType">The model type for which to ensure OpenXml item mapping metadata is initialized.</param>
  /// <param name="modelTypeInfo">The ModelTypeInfo instance to populate with OpenXml item mapping metadata.</param>
  private static void EnsureOpenXmlItemInfo(Type modelType, ModelTypeInfo modelTypeInfo)
  {
    if (modelTypeInfo.OpenXmlItemInfoInitialized)
      return;

    if (ModelTypeRegistry.TryGet(modelType, out var precomputed))
    {
      modelTypeInfo.OpenXmlItemAttributeCount = precomputed.OpenXmlItemAttributeCount;
      modelTypeInfo.OpenXmlItemType = precomputed.OpenXmlItemType;
      modelTypeInfo.OpenXmlItemInfoInitialized = true;
      return;
    }

    var attrs = modelType.CustomAttributes
      .Where(a => a.AttributeType.FullName == OpenXmlItemAttributeTypeName)
      .ToArray();

    modelTypeInfo.OpenXmlItemAttributeCount = attrs.Length;
    if (attrs.Length > 0)
    {
      var arg = attrs[0].ConstructorArguments.FirstOrDefault();
      if (arg.ArgumentType == typeof(Type) && arg.Value is Type openXmlItemType)
        modelTypeInfo.OpenXmlItemType = openXmlItemType;
    }

    modelTypeInfo.OpenXmlItemInfoInitialized = true;
  }

  /// <summary>
  /// Gets a value indicating whether DirectAccess is enabled for the specified model type.
  /// </summary>
  /// <param name="modelType">Model type to inspect.</param>
  /// <returns>true when DirectAccess is enabled; otherwise false.</returns>
  public static bool HasDirectAccess(Type modelType)
  {
    var info = GetOrCreateModelTypeInfo(modelType);
    return info.HasDirectAccess;
  }

  /// <summary>
  /// Gets a value indicating whether LazyLoad is enabled for the specified model type.
  /// </summary>
  /// <param name="modelType">Model type to inspect.</param>
  /// <returns>true when LazyLoad is enabled; otherwise false.</returns>
  public static bool IsLazyLoad(Type modelType)
  {
    var info = GetOrCreateModelTypeInfo(modelType);
    return info.IsLazyLoad;
  }

  /// <summary>
  /// Gets a value indicating whether a model type has DataMember properties
  /// </summary>
  /// <param name="modelType"></param>
  /// <returns></returns>
  public static bool HasProperties(Type modelType)
  {
    var info = GetOrCreateModelTypeInfo(modelType);
    return info.HasProperties;
  }

  /// <summary>
  /// Gets XML root metadata for the specified model type.
  /// </summary>
  /// <param name="modelType">Type to inspect.</param>
  /// <returns>Tuple containing XML root element name and namespace.</returns>
  public static (string? XmlRootName, string? XmlRootNamespace) GetXmlRoot(Type modelType)
  {
    var info = GetOrCreateModelTypeInfo(modelType);
    return (info.XmlRootName, info.XmlRootNamespace);
  }

  /// <summary>
  /// Retrieves the XML root element name and namespace for the specified model type by inspecting its custom attributes.
  /// </summary>
  /// <param name="modelType">The model type to inspect.</param>
  /// <returns>Tuple containing the XML root element name and namespace.</returns>
  private static (string? XmlRootName, string? XmlRootNamespace) GetXmlRootInfo(Type modelType)
  {
    for (var current = modelType; current != null; current = current.BaseType)
    {
      var attr = current.CustomAttributes
        .FirstOrDefault(a => a.AttributeType.FullName == "System.Xml.Serialization.XmlRootAttribute");
      if (attr is null)
        continue;

      string? xmlRootName = null;
      string? xmlRootNamespace = null;

      if (attr.ConstructorArguments.Count > 0 &&
          attr.ConstructorArguments[0].ArgumentType == typeof(string) &&
          attr.ConstructorArguments[0].Value is string constructorName &&
          !string.IsNullOrEmpty(constructorName))
      {
        xmlRootName = constructorName;
      }

      foreach (var namedArgument in attr.NamedArguments)
      {
        if (namedArgument.MemberName == "ElementName" &&
            namedArgument.TypedValue.Value is string elementName &&
            !string.IsNullOrEmpty(elementName))
        {
          xmlRootName = elementName;
        }
        else if (namedArgument.MemberName == "Namespace" &&
                 namedArgument.TypedValue.Value is string elementNamespace &&
                 !string.IsNullOrEmpty(elementNamespace))
        {
          xmlRootNamespace = elementNamespace;
        }
      }

      return (xmlRootName, xmlRootNamespace);
    }

    return (null, null);
  }

  /// <summary>
  /// Determines whether the specified model type has an enabled attribute of the given type.
  /// </summary>
  /// <param name="modelType">The model type to inspect.</param>
  /// <param name="attributeTypeFullName">The full name of the attribute type to check.</param>
  /// <returns>true if the attribute is enabled; otherwise, false.</returns>
  private static bool IsEnabledAttribute(Type modelType, string attributeTypeFullName)
  {
    var attr = modelType.CustomAttributes.FirstOrDefault(a => a.AttributeType.FullName == attributeTypeFullName);
    if (attr is null)
      return false;

    if (attr.ConstructorArguments.Count > 0 && attr.ConstructorArguments[0].ArgumentType == typeof(bool)
        && attr.ConstructorArguments[0].Value is bool enabled)
      return enabled;

    return true;
  }

  /// <summary>
  /// Retrieves the method name specified in the attribute of the given type for the specified model type.  
  /// </summary>
  /// <param name="modelType"></param>
  /// <param name="attributeTypeFullName"></param>
  /// <returns></returns>
  private static string? GetTypeMethodName(Type modelType, string attributeTypeFullName)
  {
    for (var current = modelType; current != null; current = current.BaseType)
    {
      var attr = current.CustomAttributes.FirstOrDefault(a => a.AttributeType.FullName == attributeTypeFullName);
      if (attr is null)
        continue;

      if (attr.ConstructorArguments.Count > 0 && attr.ConstructorArguments[0].ArgumentType == typeof(string)
          && attr.ConstructorArguments[0].Value is string constructorName && !string.IsNullOrEmpty(constructorName))
        return constructorName;

      foreach (var namedArgument in attr.NamedArguments)
      {
        if (namedArgument.MemberName == "MethodName" && namedArgument.TypedValue.Value is string namedName
            && !string.IsNullOrEmpty(namedName))
          return namedName;
      }
    }

    return null;
  }

  private static Type? GetTypeOpenXmlType(Type modelType)
  {
    for (var current = modelType; current != null; current = current.BaseType)
    {
      var attr = current.CustomAttributes.FirstOrDefault(a => a.AttributeType.FullName == OpenXmlTypeAttributeTypeName);
      if (attr is null)
        continue;

      if (attr.ConstructorArguments.Count > 0 &&
          attr.ConstructorArguments[0].ArgumentType == typeof(Type) &&
          attr.ConstructorArguments[0].Value is Type openXmlType)
        return openXmlType;
    }

    return null;
  }


  private static (string? PropertyName, bool DirectAccess) GetOpenXmlPropertyInfo(PropertyInfo property)
  {
    var attr = property.CustomAttributes.FirstOrDefault(a => a.AttributeType.FullName == OpenXmlPropertyAttributeTypeName);
    if (attr is null)
      return (null, false);

    string? propertyName = null;
    var constructorArguments = attr.ConstructorArguments;
    if (constructorArguments.Count == 1 && constructorArguments[0].ArgumentType == typeof(string))
      propertyName = constructorArguments[0].Value as string;
    else if (constructorArguments.Count >= 2 && constructorArguments[1].ArgumentType == typeof(string))
      propertyName = constructorArguments[1].Value as string;

    bool directAccess = false;
    foreach (var namedArgument in attr.NamedArguments)
    {
      if (namedArgument.MemberName == nameof(OpenXmlPropertyAttribute.DirectAccess) &&
          namedArgument.TypedValue.Value is bool b)
      {
        directAccess = b;
        break;
      }
    }

    return (propertyName, directAccess);
  }

  private static (string? AttributeName, bool DirectAccess, Type? OpenXmlType) GetOpenXmlAttributeInfo(PropertyInfo property)
  {
    var attr = property.CustomAttributes.FirstOrDefault(a => a.AttributeType.FullName == OpenXmlAttributeAttributeTypeName);
    if (attr is null)
      return (null, false, null);

    string? attributeName = null;
    Type? openXmlType = null;
    var constructorArguments = attr.ConstructorArguments;
    if (constructorArguments.Count == 1 && constructorArguments[0].ArgumentType == typeof(string))
      attributeName = constructorArguments[0].Value as string;
    else if (constructorArguments.Count >= 2)
    {
      if (constructorArguments[0].ArgumentType == typeof(Type))
        openXmlType = constructorArguments[0].Value as Type;
      if (constructorArguments[1].ArgumentType == typeof(string))
        attributeName = constructorArguments[1].Value as string;
    }

    bool directAccess = false;
    foreach (var namedArgument in attr.NamedArguments)
    {
      if (namedArgument.MemberName == nameof(OpenXmlAttributeAttribute.DirectAccess) &&
          namedArgument.TypedValue.Value is bool b)
      {
        directAccess = b;
        break;
      }
    }

    return (attributeName, directAccess, openXmlType);
  }

  private static string? GetOpenXmlDefaultValue(PropertyInfo property)
  {
    var attr = property.CustomAttributes.FirstOrDefault(a =>
      a.AttributeType.FullName == OpenXmlDefaultValueAttributeTypeName ||
      a.AttributeType.FullName == OpenXmlDefaultValueAttributeTypeNameLegacy);
    if (attr is null)
      return null;

    if (attr.ConstructorArguments.Count > 0 &&
        attr.ConstructorArguments[0].ArgumentType == typeof(string) &&
        attr.ConstructorArguments[0].Value is string value)
      return value;

    return null;
  }

  private static string? GetPropertyMethodName(PropertyInfo property, string attributeTypeFullName)
  {
    var attr = property.CustomAttributes.FirstOrDefault(a => a.AttributeType.FullName == attributeTypeFullName);
    if (attr is null)
      return null;

    if (attr.ConstructorArguments.Count > 0 && attr.ConstructorArguments[0].ArgumentType == typeof(string)
        && attr.ConstructorArguments[0].Value is string constructorName && !string.IsNullOrEmpty(constructorName))
      return constructorName;
    if (attr.NamedArguments.Count()!=0)
    {
      foreach (var namedArgument in attr.NamedArguments)
      {
        if (namedArgument.MemberName == "MethodName" && namedArgument.TypedValue.Value is string namedName
            && !string.IsNullOrEmpty(namedName))
          return namedName;
      }
    }

    return null;
  }

  /// <summary>
  /// Gets the OpenXmlPropertyInfo for the specified model property and OpenXml type. If the model property has an OpenXmlPropertyName defined, it retrieves the corresponding property from the OpenXml type and creates an OpenXmlPropertyInfo instance. The result is cached in the model property for future use.
  /// </summary>
  /// <param name="modelProperty">The model property for which to get the OpenXmlPropertyInfo.</param>
  /// <param name="modelElementType">Type of model element in which to search the property</param>
  /// <param name="openXmlType">The OpenXml type from which to retrieve the property.</param>
  /// <returns>The OpenXmlPropertyInfo for the specified model property and OpenXml type, or null if not found.</returns>
  public static OpenXmlPropertyInfo? GetOpenXmlPropertyInfo(this ModelPropertyInfo modelProperty, Type modelElementType, Type openXmlType)
  {
    var modelPropertyInfo = modelElementType.GetModelPropertyInfo(modelProperty.Name);
    var openXmlPropertyName = modelPropertyInfo?.OpenXmlPropertyName ?? modelProperty.Name;
    if (openXmlType.Name == "FilePackageFeature")
#pragma warning disable OOXML0001
      openXmlType = typeof(PackageProperties);
    var openXmlProperty = openXmlType.GetProperty(openXmlPropertyName, BindingFlags.Public | BindingFlags.Instance);
    if (openXmlProperty == null) return null;

    var result = new OpenXmlPropertyInfo(openXmlProperty);
    return result;  
  }

  private static readonly ConcurrentDictionary<Type, Dictionary<Type, int>> OpenXmlChildOrderByParentType = new();

  /// <summary>
  /// Gets child OpenXml element order in parent OpenXml element.
  /// </summary>
  /// <param name="parentOpenXmlType"></param>
  /// <param name="childOpenXmlType"></param>
  /// <returns></returns>
  public static int? GetOpenXmlElementOrder(Type parentOpenXmlType, Type childOpenXmlType)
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

}
