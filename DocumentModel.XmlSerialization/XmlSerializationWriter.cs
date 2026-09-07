using System.Collections;
using System.Globalization;
using System.Xml;

namespace DocumentModel.XmlSerialization;

/// <summary>
/// Runtime XML writer for DocumentModel object graph.
/// Uses DocumentModel.TypeMapping metadata when available.
/// </summary>
public class XmlSerializationWriter
{
  /// <summary>
  /// The underlying XML writer used to produce serialized output.
  /// </summary>
  private readonly XmlWriter _writer;

  /// <summary>
  /// Initializes a new instance of the <see cref="XmlSerializationWriter"/> class.
  /// </summary>
  /// <param name="writer">The writer that receives the serialized XML document.</param>
  public XmlSerializationWriter(XmlWriter writer)
  {
    _writer = writer ?? throw new ArgumentNullException(nameof(writer));
  }

  /// <summary>
  /// Writes a complete XML document for the provided root object.
  /// </summary>
  /// <param name="root">The root model object to serialize.</param>
  public void Write(object root)
  {
    if (root == null) throw new ArgumentNullException(nameof(root));
    _writer.WriteStartDocument();
    Writeobject(root, null);
    _writer.WriteEndDocument();
  }

  /// <summary>
  /// Writes an object instance as an XML element.
  /// </summary>
  /// <param name="instance">The object instance to serialize.</param>
  /// <param name="elementNameOverride">An optional element name override for the current node.</param>
  private void Writeobject(object instance, string? elementNameOverride)
  {
    var type = instance.GetType();
    var typeInfo = type.GetModelTypeInfo();
    var elementName = elementNameOverride ?? typeInfo.XmlRootName ?? type.Name;

    _writer.WriteStartElement(elementName);

    var propertiesInfo = type.GetDataMemberProperties();

    foreach (var property in propertiesInfo.AttributeProperties)
    {
      if (!ShouldSerialize(property))
        continue;

      var value = property.GetValue(instance);
      if (value == null)
        continue;

      var attributeName = GetXmlName(property);
      _writer.WriteAttributeString(attributeName, ToStringValue(value));
    }

    var contentProperty = propertiesInfo.ContentProperty;
    if (contentProperty is not null && ShouldSerialize(contentProperty))
    {
      var contentValue = contentProperty.GetValue(instance);
      if (contentValue is not null)
        _writer.WriteString(ToStringValue(contentValue));
    }

    foreach (var property in propertiesInfo.ElementProperties)
    {
      if (!ShouldSerialize(property))
        continue;

      var value = property.GetValue(instance);
      if (value == null)
        continue;

      elementName = GetXmlName(property);
      if (property.IsXmlArray || IsNonStringEnumerable(value))
      {
        WriteCollection(property, elementName, value);
        continue;
      }

      WriteValueElement(elementName, value);
    }

    _writer.WriteEndElement();
  }

  /// <summary>
  /// Writes a collection property as a container element with item child elements.
  /// </summary>
  /// <param name="property">The collection property metadata.</param>
  /// <param name="containerElementName">The XML element name for the collection container.</param>
  /// <param name="value">The collection value instance.</param>
  private void WriteCollection(ModelPropertyInfo property, string containerElementName, object value)
  {
    _writer.WriteStartElement(containerElementName);

    if (value is IEnumerable enumerable)
    {
      foreach (var item in enumerable)
      {
        if (item == null)
          continue;

        if (item is object elementItem)
        {
          Writeobject(elementItem, null);
        }
        else
        {
          var itemName = GetCollectionItemElementName(property, item.GetType());
          WriteValueElement(itemName, item);
        }
      }
    }

    _writer.WriteEndElement();
  }

  /// <summary>
  /// Writes a simple value as a named XML element.
  /// </summary>
  /// <param name="elementName">The element name to write.</param>
  /// <param name="value">The value to serialize as text content.</param>
  private void WriteValueElement(string elementName, object value)
  {
    _writer.WriteStartElement(elementName);
    _writer.WriteString(ToStringValue(value));
    _writer.WriteEndElement();
  }

  /// <summary>
  /// Determines whether the specified property participates in XML serialization.
  /// </summary>
  /// <param name="property">The property metadata to evaluate.</param>
  /// <returns><see langword="true"/> when the property should be serialized; otherwise, <see langword="false"/>.</returns>
  private static bool ShouldSerialize(ModelPropertyInfo property)
    => property.IsSerializable && !property.IsXmlIgnore && !property.IsNotMapped;

  /// <summary>
  /// Gets the XML name used for the specified property.
  /// </summary>
  /// <param name="property">The property metadata.</param>
  /// <returns>The explicit XML name when configured; otherwise, the property name.</returns>
  private static string GetXmlName(ModelPropertyInfo property)
    => string.IsNullOrWhiteSpace(property.XmlName) ? property.Name : property.XmlName!;

  /// <summary>
  /// Determines whether the value is an enumerable that is not a string.
  /// </summary>
  /// <param name="value">The value to evaluate.</param>
  /// <returns><see langword="true"/> when the value is a non-string enumerable; otherwise, <see langword="false"/>.</returns>
  private static bool IsNonStringEnumerable(object value)
    => value is IEnumerable && value is not string;

  /// <summary>
  /// Resolves the element name used for collection items.
  /// </summary>
  /// <param name="property">The owning collection property metadata.</param>
  /// <param name="itemType">The runtime type of the item.</param>
  /// <returns>The XML element name for each collection item.</returns>
  private static string GetCollectionItemElementName(ModelPropertyInfo property, Type itemType)
  {
    var modelTypeInfo = itemType.GetModelTypeInfo();
    return modelTypeInfo.XmlRootName
      ?? (property.XmlName is { Length: > 0 } xmlName ? xmlName + "Item" : itemType.Name);
  }

  /// <summary>
  /// Converts a CLR value to its XML text representation.
  /// </summary>
  /// <param name="value">The value to convert.</param>
  /// <returns>A culture-invariant string representation suitable for XML content.</returns>
  private static string ToStringValue(object value)
  {
    if (value is DateTime dt)
      return XmlConvert.ToString(dt, XmlDateTimeSerializationMode.RoundtripKind);
    if (value is DateTimeOffset dto)
      return XmlConvert.ToString(dto);
    if (value is TimeSpan ts)
      return XmlConvert.ToString(ts);
    if (value is bool b)
      return XmlConvert.ToString(b);
    if (value is Guid guid)
      return guid.ToString("D", CultureInfo.InvariantCulture);
    if (value is Enum e)
      return e.ToString();

    return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
  }
}
