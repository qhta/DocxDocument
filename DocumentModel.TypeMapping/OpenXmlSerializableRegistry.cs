namespace DocumentModel;

/// <summary>
/// Contains precomputed serializable property names for a model type.
/// </summary>
public class PrecomputedSerializableProperties
{
  /// <summary>
  /// Initializes a new instance of the <see cref="PrecomputedSerializableProperties"/> class.
  /// </summary>
  /// <param name="serializablePropertyNames">Property names considered serializable.</param>
  /// <param name="attributePropertyNames">Property names serialized as XML attributes.</param>
  /// <param name="elementPropertyNames">Property names serialized as XML elements.</param>
  /// <param name="contentPropertyName">Optional property name serialized as XML content.</param>
  public PrecomputedSerializableProperties(
    string[] serializablePropertyNames,
    string[] attributePropertyNames,
    string[] elementPropertyNames,
    string? contentPropertyName)
  {
    SerializablePropertyNames = serializablePropertyNames;
    AttributePropertyNames = attributePropertyNames;
    ElementPropertyNames = elementPropertyNames;
    ContentPropertyName = contentPropertyName;
  }

  /// <summary>
  /// Gets property names considered serializable.
  /// </summary>
  public string[] SerializablePropertyNames { get; }

  /// <summary>
  /// Gets property names serialized as XML attributes.
  /// </summary>
  public string[] AttributePropertyNames { get; }

  /// <summary>
  /// Gets property names serialized as XML elements.
  /// </summary>
  public string[] ElementPropertyNames { get; }

  /// <summary>
  /// Gets optional property name serialized as XML content.
  /// </summary>
  public string? ContentPropertyName { get; }
}

/// <summary>
/// Registry for precomputed serializable metadata generated at build time.
/// </summary>
public static class OpenXmlSerializableRegistry
{
  private static readonly Dictionary<Type, PrecomputedSerializableProperties> PropertiesMap = new Dictionary<Type, PrecomputedSerializableProperties>();

  /// <summary>
  /// Registers precomputed serializable metadata for a model type.
  /// </summary>
  /// <param name="type">The model type.</param>
  /// <param name="serializablePropertyNames">Property names considered serializable.</param>
  /// <param name="attributePropertyNames">Property names serialized as XML attributes.</param>
  /// <param name="elementPropertyNames">Property names serialized as XML elements.</param>
  /// <param name="contentPropertyName">Optional property name serialized as XML content.</param>
  public static void Register(
    Type type,
    string[] serializablePropertyNames,
    string[] attributePropertyNames,
    string[] elementPropertyNames,
    string? contentPropertyName)
  {
    PropertiesMap[type] = new PrecomputedSerializableProperties(
      serializablePropertyNames,
      attributePropertyNames,
      elementPropertyNames,
      contentPropertyName);
  }

  /// <summary>
  /// Attempts to get precomputed serializable metadata for a model type.
  /// </summary>
  /// <param name="type">The model type to look up.</param>
  /// <param name="info">The precomputed metadata, when found.</param>
  /// <returns><see langword="true"/> when metadata is found; otherwise <see langword="false"/>.</returns>
  public static bool TryGet(Type type, out PrecomputedSerializableProperties info)
  {
    return PropertiesMap.TryGetValue(type, out info!);
  }
}
