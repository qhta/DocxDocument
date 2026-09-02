namespace DocumentModel;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

/// <summary>
/// Represents a split of properties into attribute properties, element properties, and an optional content property for XML serialization.
/// </summary>
public record SerializablePropertiesInfo: IEnumerable<PropertyInfo>
{
  /// <summary>
  /// Gets the properties that should be serialized.
  /// </summary>
  public PropertyInfo[] SerializableProperties { get; set; } = [];

  /// <summary>
  /// Gets the properties that should be serialized as XML attributes.
  /// </summary>
  public PropertyInfo[] AttributeProperties { get; set; } = [];

  /// <summary>
  /// Gets the properties that should be serialized as XML elements.
  /// </summary>
  public PropertyInfo[] ElementProperties { get; set; } = [];

  /// <summary>
  /// Gets the property that should be serialized as the content of the XML element, if any.
  /// </summary>
  public PropertyInfo? ContentProperty { get; set; }

  /// <summary>
  /// Enumerates all properties in the order of attribute properties, element properties, and then the content property (if present).
  /// </summary>
  /// <returns>An enumerator that can be used to iterate through the properties.</returns>
  public IEnumerator<PropertyInfo> GetEnumerator()
  {
    foreach (var property in AttributeProperties)
      yield return property;
    foreach (var property in ElementProperties)
      yield return property;
    if (ContentProperty != null)
      yield return ContentProperty;
  }

  IEnumerator IEnumerable.GetEnumerator()
  {
    return GetEnumerator();
  }
}