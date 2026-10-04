namespace DocumentModel.Attributes;

/// <summary>
/// Specifies the default value for a property in an OpenXml model class.
/// This attribute can be used to indicate the value that is implicitly assumed.
/// </summary>
/// <param name="value">Any value compatible with the property type.</param>
[AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
public class OpenXmlDefaultValueAttribute(string value) : Attribute
{
  /// <summary>
  /// Gets the default value specified for the property.
  /// </summary>
  public String Value { get; } = value;
}