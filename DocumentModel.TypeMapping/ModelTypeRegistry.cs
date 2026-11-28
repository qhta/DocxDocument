using DocumentFormat.OpenXml.EMMA;

namespace DocumentModel;

/// <summary>
/// Contains precomputed serializable property names for a model type.
/// </summary>
public class PrecomputedModelTypeInfo
{
  /// <summary>
  /// Initializes a new instance without precomputed collection item metadata.
  /// </summary>
  public PrecomputedModelTypeInfo(
    ModelPropertyInfo[] modelProperties, string? xmlRootName, string? xmlRootNamespace,
    string? loadMethodName, string? updateMethodName, bool hasDirectAccess, bool isLazyLoad,
    bool hasProperties, Type[] knownTypes, int openXmlItemAttributeCount, Type? openXmlItemType, Type? openXmlType)
    : this(modelProperties, xmlRootName, xmlRootNamespace, loadMethodName, updateMethodName,
      hasDirectAccess, isLazyLoad, hasProperties, knownTypes, openXmlItemAttributeCount,
      openXmlItemType, openXmlType, null, false)
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="PrecomputedModelTypeInfo"/> class.
  /// </summary>
  public PrecomputedModelTypeInfo(
    ModelPropertyInfo[] modelProperties,
    string? xmlRootName,
    string? xmlRootNamespace,
    string? loadMethodName,
    string? updateMethodName,
    bool hasDirectAccess,
    bool isLazyLoad,
    bool hasProperties,
    Type[] knownTypes,
    int openXmlItemAttributeCount,
    Type? openXmlItemType,
    Type? openXmlType,
    Type? modelItemType,
    bool modelItemTypeInitialized)
    : this(modelProperties, xmlRootName, xmlRootNamespace, loadMethodName, updateMethodName,
      hasDirectAccess, isLazyLoad, hasProperties, knownTypes, openXmlItemAttributeCount,
      openXmlItemType, openXmlType, modelItemType, modelItemTypeInitialized, null)
  {
  }

  /// <summary>
  /// Initializes precomputed metadata including the DataContract flag, when available.
  /// </summary>
  public PrecomputedModelTypeInfo(
    ModelPropertyInfo[] modelProperties, string? xmlRootName, string? xmlRootNamespace,
    string? loadMethodName, string? updateMethodName, bool hasDirectAccess, bool isLazyLoad,
    bool hasProperties, Type[] knownTypes, int openXmlItemAttributeCount, Type? openXmlItemType,
    Type? openXmlType, Type? modelItemType, bool modelItemTypeInitialized, bool? isDataContract)
  {
    ModelProperties = modelProperties;
    XmlRootName = xmlRootName;
    XmlRootNamespace = xmlRootNamespace;
    LoadMethodName = loadMethodName;
    UpdateMethodName = updateMethodName;
    HasDirectAccess = hasDirectAccess;
    IsLazyLoad = isLazyLoad;
    HasProperties = hasProperties;
    KnownTypes = knownTypes;
    OpenXmlItemAttributeCount = openXmlItemAttributeCount;
    OpenXmlItemType = openXmlItemType;
    OpenXmlType = openXmlType;
    ModelItemType = modelItemType;
    ModelItemTypeInitialized = modelItemTypeInitialized;
    IsDataContract = isDataContract;
  }

  /// <summary>
  /// Gets property names considered serializable.
  /// </summary>
  public ModelPropertyInfo[] ModelProperties { get; }

  /// <summary>
  /// Gets the XML root element name from <see cref="System.Xml.Serialization.XmlRootAttribute"/>, if any.
  /// </summary>
  public string? XmlRootName { get; }

  /// <summary>
  /// Gets the XML root namespace from <see cref="System.Xml.Serialization.XmlRootAttribute"/>, if any.
  /// </summary>
  public string? XmlRootNamespace { get; }

  /// <summary>
  /// Gets the model-level load method name from <see cref="OpenXmlLoadDataAttribute"/>, if any.
  /// </summary>
  public string? LoadMethodName { get; }

  /// <summary>
  /// Gets the model-level update method name from <see cref="OpenXmlUpdateDataAttribute"/>, if any.
  /// </summary>
  public string? UpdateMethodName { get; }

  /// <summary>
  /// Gets a value indicating whether the model type has DirectAccess enabled.
  /// </summary>
  public bool HasDirectAccess { get; }

  /// <summary>
  /// Gets a value indicating whether the model type has LazyLoad enabled.
  /// </summary>
  public bool IsLazyLoad { get; }

  /// <summary>
  /// Gets a value indicating whether the model type exposes any mapped model properties.
  /// </summary>
  public bool HasProperties { get; }

  /// <summary>
  /// Gets derived model types declared via <see cref="System.Runtime.Serialization.KnownTypeAttribute"/>.
  /// </summary>
  public Type[] KnownTypes { get; }

  /// <summary>
  /// Gets the number of <see cref="OpenXmlItemAttribute"/> instances on the model type.
  /// </summary>
  public int OpenXmlItemAttributeCount { get; }

  /// <summary>
  /// Gets the mapped OpenXml item type from <see cref="OpenXmlItemAttribute"/>, if any.
  /// </summary>
  public Type? OpenXmlItemType { get; }

  /// <summary>
  /// Gets the mapped OpenXml type from <see cref="OpenXmlTypeAttribute"/>, if any.
  /// </summary>
  public Type? OpenXmlType { get; }

  /// <summary>
  /// Gets the model collection item type, if any.
  /// </summary>
  public Type? ModelItemType { get; }

  /// <summary>
  /// Gets whether the model collection item type was determined at generation time.
  /// </summary>
  public bool ModelItemTypeInitialized { get; }

  /// <summary>
  /// Gets the generated DataContract flag, or null for older registrations.
  /// </summary>
  public bool? IsDataContract { get; }
}

/// <summary>
/// Registry for precomputed serializable metadata generated at build time.
/// </summary>
public static class ModelTypeRegistry
{
  private static readonly Dictionary<Type, PrecomputedModelTypeInfo> PropertiesMap = new Dictionary<Type, PrecomputedModelTypeInfo>();

  private static bool InferHasPropertiesFromDataMembers(ModelPropertyInfo[] modelProperties)
  {
    foreach (var modelProperty in modelProperties)
      if (modelProperty.IsDataMember)
        return true;
    return false;
  }

  /// <summary>
  /// Registers metadata from a registrar without collection item metadata.
  /// </summary>
  public static void Register(
    Type type, ModelPropertyInfo[] modelProperties, string? xmlRootName, string? xmlRootNamespace,
    string? loadMethodName, string? updateMethodName, bool hasDirectAccess, bool isLazyLoad,
    bool hasProperties, Type[]? knownTypes, int openXmlItemAttributeCount, Type? openXmlItemType, Type? openXmlType)
  {
    Register(type, modelProperties, xmlRootName, xmlRootNamespace, loadMethodName, updateMethodName,
      hasDirectAccess, isLazyLoad, hasProperties, knownTypes, openXmlItemAttributeCount,
      openXmlItemType, openXmlType, null, false);
  }

  /// <summary>
  /// Registers precomputed serializable metadata for a model type.
  /// </summary>
  public static void Register(
    Type type,
    ModelPropertyInfo[] modelProperties,
    string? xmlRootName,
    string? xmlRootNamespace,
    string? loadMethodName,
    string? updateMethodName,
    bool hasDirectAccess,
    bool isLazyLoad,
    bool hasProperties,
    Type[]? knownTypes,
    int openXmlItemAttributeCount,
    Type? openXmlItemType,
    Type? openXmlType,
    Type? modelItemType,
    bool modelItemTypeInitialized)
  {
    Register(type, modelProperties, xmlRootName, xmlRootNamespace, loadMethodName, updateMethodName,
      hasDirectAccess, isLazyLoad, hasProperties, knownTypes, openXmlItemAttributeCount,
      openXmlItemType, openXmlType, modelItemType, modelItemTypeInitialized, null);
  }

  /// <summary>
  /// Registers precomputed metadata including the DataContract flag.
  /// </summary>
  public static void Register(
    Type type, ModelPropertyInfo[] modelProperties, string? xmlRootName, string? xmlRootNamespace,
    string? loadMethodName, string? updateMethodName, bool hasDirectAccess, bool isLazyLoad,
    bool hasProperties, Type[]? knownTypes, int openXmlItemAttributeCount, Type? openXmlItemType,
    Type? openXmlType, Type? modelItemType, bool modelItemTypeInitialized, bool? isDataContract)
  {
    knownTypes ??= Array.Empty<Type>();
    PropertiesMap[type] = new PrecomputedModelTypeInfo(modelProperties, xmlRootName, xmlRootNamespace,
      loadMethodName, updateMethodName,
      hasDirectAccess, isLazyLoad, hasProperties, knownTypes,
      openXmlItemAttributeCount, openXmlItemType, openXmlType, modelItemType, modelItemTypeInitialized, isDataContract);
  }

  /// <summary>
  /// Backward-compatible registration overload used by older generated registrars.
  /// </summary>
  public static void Register(
    Type type,
    ModelPropertyInfo[] modelProperties,
    string? xmlRootName,
    string? xmlRootNamespace,
    string? loadMethodName,
    string? updateMethodName,
    bool hasDirectAccess,
    bool isLazyLoad,
    int openXmlItemAttributeCount,
    Type? openXmlItemType,
    Type? openXmlType)
  {
    Register(type, modelProperties, xmlRootName, xmlRootNamespace, loadMethodName, updateMethodName,
      hasDirectAccess, isLazyLoad, InferHasPropertiesFromDataMembers(modelProperties), Array.Empty<Type>(),
      openXmlItemAttributeCount, openXmlItemType, openXmlType);
  }

  /// <summary>
  /// Attempts to get precomputed serializable metadata for a model type.
  /// </summary>
  /// <param name="type">The model type to look up.</param>
  /// <param name="info">The precomputed metadata, when found.</param>
  /// <returns><see langword="true"/> when metadata is found; otherwise <see langword="false"/>.</returns>
  public static bool TryGet(Type type, out PrecomputedModelTypeInfo info)
  {
    return PropertiesMap.TryGetValue(type, out info!);
  }
}
