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
    ModelPropertyInfo[] modelProperties)
  {
    ModelProperties = modelProperties;
  }

  /// <summary>
  /// Gets property names considered serializable.
  /// </summary>
  public ModelPropertyInfo[] ModelProperties { get; }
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
  public static void Register(
    Type type,
    ModelPropertyInfo[] modelProperties)
  {
    PropertiesMap[type] = new PrecomputedModelTypeInfo(modelProperties);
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
