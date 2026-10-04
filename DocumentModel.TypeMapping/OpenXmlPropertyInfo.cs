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

  /// <summary>
  /// Gets the name of the model property.
  /// </summary>
  public string Name { get; } = propertyInfo.Name;

  /// <summary>
  /// Checks if the property can be written to. This is determined by checking if the property has a setter method.
  /// </summary>
  public bool CanWrite { get; } = propertyInfo.CanWrite() == true;

  /// <summary>
  /// Gets the type of the model property. This is determined by checking the property type and getting its underlying type if it's nullable.
  /// </summary>
  public Type PropertyType { get; } = propertyInfo.PropertyType.GetNotNullableType();

  /// <summary>
  /// Gets the default value of the OpenXml property, if specified. This is determined by checking for the <see cref="OpenXmlDefaultValueAttribute"/> on the property.
  /// </summary>
  public string? OpenXmlDefaultValue { get; set; }

  /// <summary>
  /// Gets the value of the OpenXml property from the given OpenXml object.
  /// </summary>
  /// <param name="openXmlObject">The instance of the OpenXml object from which to get the property value.</param>
  /// <param name="callerName">The name of the method or property that called this method.</param>
  /// <returns>The value of the OpenXml property.</returns>
  public object? GetValue(object openXmlObject, [CallerMemberName] string callerName = "")
  {
    return PropertyInfo.GetValueDiag(openXmlObject, callerName);
  }

  /// <summary>
  /// Sets the value of the OpenXml property on the given OpenXml object.
  /// </summary>
  /// <param name="openXmlObject">The instance of the OpenXml object on which to set the property value.</param>
  /// <param name="value">The value to set for the property.</param>
  /// <param name="callerName"></param>
  /// <exception cref="InvalidOperationException">Thrown if the property is read-only and cannot be set.</exception>
  public void SetValue(object openXmlObject, object? value, [CallerMemberName] string callerName = "")
  {
    if (!CanWrite)
      throw new InvalidOperationException($"Property {Name} is read-only and cannot be set.");
    PropertyInfo.SetValueDiag(openXmlObject, value, callerName);
  }

  /// <inheritdoc />
  public override string ToString() => Name;
}