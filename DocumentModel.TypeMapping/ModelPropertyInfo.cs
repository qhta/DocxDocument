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
  /// Returns the name of the model property.
  /// </summary>
  public string Name => PropertyInfo.Name;

  /// <summary>
  /// Gets the type of the model property.
  /// </summary>
  public Type PropertyType { get; } = propertyInfo.PropertyType.GetNotNullableType();

  /// <summary>
  /// Gets a value indicating whether the model property can be written to.
  /// </summary>    
  public bool CanWrite { get; } = propertyInfo.CanWrite;

  /// <summary>
  /// Specifies if the property is serializable.
  /// </summary>
  public bool IsSerializable { get; set; }

  /// <summary>
  /// Specifies if the property has XmlAttribute custom attribute.
  /// </summary>
  public bool IsXmlAttribute { get; set; }

  /// <summary>
  /// Specifies if the property has XmlElement custom attribute.
  /// </summary>
  public bool IsXmlElement { get; set; }

  /// <summary>
  /// Specifies if the property has XmlIgnore custom attribute.
  /// </summary>
  public bool IsXmlIgnore { get; set; }

  /// <summary>
  /// Specifies if the property has XmlArray custom attribute.
  /// </summary>
  public bool IsXmlArray { get; set; }

  /// <summary>
  /// Specifies the XML name for the property, if any, as specified in the XmlAttribute, XmlElement, or XmlArray custom attribute.
  /// </summary>
  public string? XmlName { get; set; }

  /// <summary>
  /// Specifies if the property name is specified in the ContentProperty custom attribute of the type.
  /// </summary>
  public bool IsContentProperty { get; set; }

  /// <summary>
  /// Gets or sets the measure unit associated with the model property, if any.
  /// </summary>
  public MeasureUnit? MeasureUnit { get; set; }

  /// <summary>
  /// Gets or sets the <see cref="MethodInfo"/> for the update method associated with the model property.
  /// </summary>
  public MethodInfo? UpdateMethod { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether the property is not mapped to any XML representation.
  /// </summary>
  public bool IsNotMapped { get; set; }

  /// <summary>
  /// Gets or sets the <see cref="Type"/> of the OpenXmlElement associated with the model property, if any.
  /// </summary>
  public Type? OpenXmlElementType { get; set; }

  /// <summary>
  /// Gets the value of the model property from the given model instance.
  /// </summary>
  /// <param name="modelInstance">The instance of the model from which to get the property value.</param>
  /// <returns>The value of the model property.</returns>
  public object? GetValue(object modelInstance)
  {
    return PropertyInfo.GetValue(modelInstance);
  }

  /// <summary>
  /// Sets the value of the model property on the given model instance.
  /// </summary>
  /// <param name="modelInstance">The instance of the model on which to set the property value.</param>
  /// <param name="value">The value to set for the property.</param>
  /// <exception cref="InvalidOperationException">Thrown if the property is read-only and cannot be set.</exception>
  public void SetValue(object modelInstance, object? value)
  {
    if (!CanWrite)
      throw new InvalidOperationException($"Property {Name} is read-only and cannot be set.");
    PropertyInfo.SetValue(modelInstance, value);
  }

  /// <summary>
  /// Gets or sets the <see cref="OpenXmlPropertyInfo"/> associated with the model property.
  /// </summary>  
  public OpenXmlPropertyInfo? OpenXmlPropertyInfo { get; set; }


}