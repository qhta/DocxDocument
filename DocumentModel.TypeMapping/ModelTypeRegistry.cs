using DocumentFormat.OpenXml.EMMA;

namespace DocumentModel;

/// <summary>
/// Contains precomputed serializable property names for a model type.
/// </summary>
public class PrecomputedModelTypeInfo
{
  /// <summary>
  /// Initializes a new instance of the <see cref="PrecomputedModelTypeInfo"/> class.
  /// </summary>
  public PrecomputedModelTypeInfo(
    ModelPropertyInfo[] modelProperties,
    string? loadMethodName,
    string? updateMethodName,
    bool hasDirectAccess,
    bool isLazyLoad,
    int openXmlItemAttributeCount,
    Type? openXmlItemType)
  {
    ModelProperties = modelProperties;
    LoadMethodName = loadMethodName;
    UpdateMethodName = updateMethodName;
    HasDirectAccess = hasDirectAccess;
    IsLazyLoad = isLazyLoad;
    OpenXmlItemAttributeCount = openXmlItemAttributeCount;
    OpenXmlItemType = openXmlItemType;
  }

  /// <summary>
  /// Gets property names considered serializable.
  /// </summary>
  public ModelPropertyInfo[] ModelProperties { get; }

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
  /// Gets the number of <see cref="OpenXmlItemAttribute"/> instances on the model type.
  /// </summary>
  public int OpenXmlItemAttributeCount { get; }

  /// <summary>
  /// Gets the mapped OpenXml item type from <see cref="OpenXmlItemAttribute"/>, if any.
  /// </summary>
  public Type? OpenXmlItemType { get; }
}

/// <summary>
/// Registry for precomputed serializable metadata generated at build time.
/// </summary>
public static class ModelTypeRegistry
{
  private static readonly Dictionary<Type, PrecomputedModelTypeInfo> PropertiesMap = new Dictionary<Type, PrecomputedModelTypeInfo>();

  /// <summary>
  /// Registers precomputed serializable metadata for a model type.
  /// </summary>
  /// <param name="type">The model type.</param>
  /// <param name="modelProperties">Property names considered serializable.</param>
  /// <param name="updateMethodName">Model-level update method name.</param>
  /// <param name="openXmlItemAttributeCount">Count of OpenXmlItem attributes on the model type.</param>
  /// <param name="openXmlItemType">Mapped OpenXml item type from OpenXmlItem attribute.</param>
  public static void Register(
    Type type,
    ModelPropertyInfo[] modelProperties,
    string? loadMethodName,
    string? updateMethodName,
    bool hasDirectAccess,
    bool isLazyLoad,
    int openXmlItemAttributeCount,
    Type? openXmlItemType)
  {
    PropertiesMap[type] = new PrecomputedModelTypeInfo(modelProperties, loadMethodName, updateMethodName,
      hasDirectAccess, isLazyLoad,
      openXmlItemAttributeCount, openXmlItemType);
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
