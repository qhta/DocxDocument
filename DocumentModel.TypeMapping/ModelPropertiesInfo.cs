namespace DocumentModel;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

/// <summary>
/// Represents a split of properties into attribute properties, element properties, and an optional content property for XML serialization.
/// </summary>
public record ModelPropertiesInfo: IEnumerable<ModelPropertyInfo>
{
  /// <summary>
  /// Gets the properties that should be serialized.
  /// </summary>
  public ModelPropertyInfo[] Properties
  {
    get => PropertiesByName.Values.ToArray(); 
    set 
    {
      foreach (var property in value)
      {
        PropertiesByName[property.PropertyInfo.Name] = property;
      }
    }
  }

  /// <summary>
  /// Gets a dictionary of properties by name for quick lookup.
  /// </summary>
  public Dictionary<string, ModelPropertyInfo> PropertiesByName { get; set; } 
    = new Dictionary<string, ModelPropertyInfo>(StringComparer.Ordinal);

  /// <summary>
  /// Gets the properties that should be serialized, filtered to only include those marked as serializable.
  /// </summary>
  public IEnumerable<ModelPropertyInfo> SerializableProperties => Properties.Where(p => p.IsSerializable);

  /// <summary>
  /// Gets the properties that should be serialized as XML attributes.
  /// </summary>
  public IEnumerable<ModelPropertyInfo> AttributeProperties => Properties.Where(p => p.IsXmlAttribute);

  /// <summary>
  /// Gets the properties that should be serialized as XML elements.
  /// </summary>
  public IEnumerable<ModelPropertyInfo> ElementProperties => Properties.Where(p => p.IsXmlElement);

  /// <summary>
  /// Gets the property that should be serialized as the content of the XML element, if any.
  /// </summary>
  public ModelPropertyInfo? ContentProperty => PropertiesByName.Values.FirstOrDefault(p => p.IsContentProperty);

  /// <summary>
  /// Enumerates all model properties.
  /// </summary>
  /// <returns>An enumerator that can be used to iterate through the properties.</returns>
  public IEnumerator<ModelPropertyInfo> GetEnumerator()
  {
    foreach (var property in Properties)
      yield return property;
  }

  IEnumerator IEnumerable.GetEnumerator()
  {
    return GetEnumerator();
  }
}