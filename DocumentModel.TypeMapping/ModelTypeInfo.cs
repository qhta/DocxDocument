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
  public ModelPropertiesInfo? ModelPropertiesInfo { get; set; }

  /// <summary>
  /// Gets or sets the <see cref="MethodInfo"/> for the update method associated with the model type.
  /// </summary>
  public MethodInfo? UpdateMethod { get; set; }

}