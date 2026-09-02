namespace DocumentModel;

/// <summary>
/// Information about a model type, including its serializable properties for XML serialization.
/// </summary>
public class ModelTypeInfo(TypeInfo typeInfo)
{
  /// <summary>
  /// Gets the <see cref="TypeInfo"/> of the model type.
  /// </summary>
  public TypeInfo TypeInfo { get; } = typeInfo;


  /// <summary>
  /// Information about the serializable properties of the model type, used for XML serialization.
  /// </summary>
  public SerializablePropertiesInfo? SerializablePropertiesInfo { get; set; }

  /// <summary>
  /// Gets the dictionary of model properties, keyed by property name.
  /// </summary>
  public Dictionary<string, ModelPropertyInfo> Properties { get; } = new Dictionary<string, ModelPropertyInfo>();
}