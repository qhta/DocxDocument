namespace DocumentModel;

/// <summary>
/// Property information for a OpenXml type, including the associated update method for OpenXml types.
/// </summary>
/// <param name="propertyInfo"></param>
public class OpenXmlPropertyInfo(PropertyInfo propertyInfo)
{
  /// <summary>
  /// Gets the <see cref="PropertyInfo"/> of the model property.
  /// </summary>
  public PropertyInfo PropertyInfo { get; } = propertyInfo;

}