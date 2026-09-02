namespace DocumentModel;

/// <summary>
/// Property information for a model type, including the associated update method for OpenXml types.
/// </summary>
/// <param name="propertyInfo"></param>
public class ModelPropertyInfo(PropertyInfo propertyInfo)
{
  /// <summary>
  /// Gets the <see cref="PropertyInfo"/> of the model property.
  /// </summary>
  public PropertyInfo PropertyInfo { get; } = propertyInfo;
  
  /// <summary>
  /// Gets or sets the <see cref="OpenXmlPropertyInfo"/> associated with the model property.
  /// </summary>  
  public OpenXmlPropertyInfo? OpenXmlPropertyInfo { get; set; }

  /// <summary>
  /// Gets or sets the <see cref="MethodInfo"/> for the update method associated with the model property.
  /// </summary>
  public MethodInfo? UpdateMethod { get; set; }
}