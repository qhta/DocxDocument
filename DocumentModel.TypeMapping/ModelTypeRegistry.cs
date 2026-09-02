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
    string? updateMethodName)
  {
    ModelProperties = modelProperties;
    UpdateMethodName = updateMethodName;
  }

  /// <summary>
  /// Gets property names considered serializable.
  /// </summary>
  public ModelPropertyInfo[] ModelProperties { get; }

  /// <summary>
  /// Gets the model-level update method name from <see cref="OpenXmlUpdateDataAttribute"/>, if any.
  /// </summary>
  public string? UpdateMethodName { get; }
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
  public static void Register(
    Type type,
    ModelPropertyInfo[] modelProperties,
    string? updateMethodName)
  {
    PropertiesMap[type] = new PrecomputedModelTypeInfo(modelProperties, updateMethodName);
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
