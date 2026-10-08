using System.ComponentModel;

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
  public PropertyInfo PropertyInfo { [DebuggerStepThrough] get; } = propertyInfo;

  /// <summary>
  /// Returns the name of the model property.
  /// </summary>
  public string Name => PropertyInfo.Name;

  /// <summary>
  /// Gets the type of the model property.
  /// </summary>
  public Type PropertyType { [DebuggerStepThrough] get; } = propertyInfo.PropertyType.GetNotNullableType();

  /// <summary>
  /// Gets the type that declares the model property.
  /// </summary>
  public Type DeclaringType { [DebuggerStepThrough] get; } = propertyInfo.DeclaringType!;

  /// <summary>
  /// Gets a value indicating whether the model property can be written to.
  /// </summary>    
  public bool CanWrite { [DebuggerStepThrough] get; } = propertyInfo.CanWrite;

  /// <summary>
  /// Specifies if the property has DataMember attribute specified.
  /// </summary>
  public bool IsDataMember { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Specifies if the property is serializable.
  /// </summary>
  public bool IsSerializable { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Specifies if the property has XmlAttribute attribute specified.
  /// </summary>
  public bool IsXmlAttribute { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Specifies if the property has XmlElement attribute specified.
  /// </summary>
  public bool IsXmlElement { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Specifies if the property has XmlIgnore attribute specified.
  /// </summary>
  public bool IsXmlIgnore { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Specifies if the property has XmlArray attribute specified.
  /// </summary>
  public bool IsXmlArray { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Specifies the XML name for the property, if any, as specified in the XmlAttribute, XmlElement, or XmlArray attribute.
  /// </summary>
  public string? XmlName { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Specifies if the property name is specified in the ContentProperty attribute of the type.
  /// </summary>
  public bool IsContentProperty { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the measure unit associated with the model property, if any.
  /// </summary>
  public MeasureUnit? MeasureUnit { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the <see cref="MethodInfo"/> for the load method associated with the model property.
  /// </summary>
  public MethodInfo? LoadMethod { get; set; }

  /// <summary>
  /// Gets or sets the <see cref="MethodInfo"/> for the update method associated with the model property.
  /// </summary>
  public MethodInfo? UpdateMethod { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether the property is not mapped to any XML representation.
  /// </summary>
  public bool IsNotMapped { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the name  of the <see cref="OpenXmlPropertyAttribute"/> associated with the model property, if any.
  /// </summary>
  public string? OpenXmlPropertyName { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether OpenXml property mapping should use direct access.
  /// </summary>
  public bool OpenXmlPropertyDirectAccess { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the name of the <see cref="OpenXmlAttributeAttribute"/> associated with the model property, if any.
  /// </summary>
  public string? OpenXmlAttributeName { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether OpenXml attribute mapping should use direct access.
  /// </summary>
  public bool OpenXmlAttributeDirectAccess { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the <see cref="Type"/> from the <see cref="OpenXmlAttributeAttribute"/> associated with the model property, if any.
  /// </summary>
  public Type? OpenXmlAttributeType { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the Type of the <see cref="OpenXmlElementAttribute"/> associated with the model property, if any.
  /// </summary>
  public Type[]? OpenXmlElementTypes { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the order values corresponding to <see cref="OpenXmlElementTypes"/>.
  /// </summary>
  public int[]? OpenXmlElementOrders { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the Type of the <see cref="OpenXmlElementCollectionAttribute"/> associated with the model property, if any.
  /// </summary>
  public Type? OpenXmlElementCollectionType { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the order value from <see cref="OpenXmlElementCollectionAttribute"/> associated with the model property, if any.
  /// </summary>
  public int? OpenXmlElementCollectionOrder { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the sort order for the model property, if any.
  /// </summary>
  public int? SortOrder { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the Type of the <see cref="OpenXmlItemAttribute"/> associated with the model property, if any.
  /// </summary>
  public Type? OpenXmlItemType { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the value from <see cref="DefaultValueAttribute"/> associated with the model property, if any.
  /// </summary>
  public object? DefaultValue { [DebuggerStepThrough] get; set; }

  /// <summary>
  /// Gets or sets the value from <see cref="OpenXmlDefaultValueAttribute"/> associated with the model property, if any.
  /// </summary>
  public string? OpenXmlDefaultValue { [DebuggerStepThrough] get; set; }

  ///// <summary>
  ///// Gets or sets the <see cref="OpenXmlPropertyInfo"/> associated with the model property, if any.
  ///// </summary>
  //public OpenXmlPropertyInfo? OpenXmlProperty { get; set; }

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
  /// Gets the configured Open XML element order for the provided Open XML child type.
  /// </summary>
  /// <param name="openXmlChildType">The Open XML child type to locate.</param>
  /// <returns>The configured order value when available; otherwise, <see langword="null"/>.</returns>
  public int? GetOpenXmlElementOrder(Type openXmlChildType)
  {
    if (openXmlChildType == null)
      throw new ArgumentNullException(nameof(openXmlChildType));
    if (OpenXmlElementTypes == null || OpenXmlElementOrders == null)
      return null;

    var length = Math.Min(OpenXmlElementTypes.Length, OpenXmlElementOrders.Length);
    for (var i = 0; i < length; i++)
    {
      if (OpenXmlElementTypes[i] == openXmlChildType)
        return OpenXmlElementOrders[i];
    }

    if (OpenXmlElementCollectionType != null && OpenXmlElementCollectionOrder.HasValue)
    {
      if (OpenXmlElementCollectionType == openXmlChildType || OpenXmlElementCollectionType.IsAssignableFrom(openXmlChildType))
        return OpenXmlElementCollectionOrder;
    }

    return null;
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

  /// <inheritdoc />
  public override string ToString() => Name;

}