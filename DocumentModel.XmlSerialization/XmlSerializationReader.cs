using System.Collections;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace DocumentModel.XmlSerialization;

/// <summary>
/// Runtime XML reader for DocumentModel object graph.
/// Uses DocumentModel.TypeMapping metadata when available.
/// </summary>
public class XmlSerializationReader
{
  /// <summary>
  /// The underlying XML reader that provides the source XML stream.
  /// </summary>
  private readonly XmlReader _reader;

  /// <summary>
  /// Initializes a new instance of the <see cref="XmlSerializationReader"/> class.
  /// </summary>
  /// <param name="reader">The XML reader used to read serialized model data.</param>
  public XmlSerializationReader(XmlReader reader)
  {
    _reader = reader ?? throw new ArgumentNullException(nameof(reader));
  }

  /// <summary>
  /// Reads XML from the configured reader and deserializes it into a model instance.
  /// </summary>
  /// <param name="instanceType">The type of the model instance to create.</param>
  /// <returns>A populated instance of the specified type.</returns>
  public object Read(Type instanceType)
  {
    var document = XDocument.Load(_reader);
    var root = document.Root ?? throw new InvalidOperationException("XML root element not found.");

    var instance = CreateModelInstance(instanceType);
    ReadInto(instance, root);
    return instance;
  }

  /// <summary>
  /// Creates a model instance for the specified type.
  /// </summary>
  /// <param name="type">The runtime type to instantiate.</param>
  /// <returns>A new model instance.</returns>
  private static object CreateModelInstance(Type type)
  {
    var instance = Activator.CreateInstance(type, nonPublic: true);
    if (instance == null)
      throw new InvalidOperationException($"Cannot create model instance of type '{type.FullName}'.");
    return instance;
  }

  /// <summary>
  /// Populates an existing model instance from the specified XML element.
  /// </summary>
  /// <param name="instance">The model instance to populate.</param>
  /// <param name="element">The XML element that contains serialized member values.</param>
  private void ReadInto(object instance, XElement element)
  {
    var type = instance.GetType();
    var propertiesInfo = type.GetDataMemberProperties();

    var attrProps = propertiesInfo.AttributeProperties
      .Where(ShouldSerialize)
      .ToDictionary(GetXmlName, p => p, StringComparer.Ordinal);

    foreach (var attr in element.Attributes())
    {
      if (!attrProps.TryGetValue(attr.Name.LocalName, out var property))
        continue;

      var converted = ConvertFromString(attr.Value, property.PropertyType);
      TrySet(instance, property, converted);
    }

    var contentProperty = propertiesInfo.ContentProperty;
    if (contentProperty is not null && ShouldSerialize(contentProperty))
    {
      var hasChildElements = element.Elements().Any();
      if (!hasChildElements)
      {
        var content = element.Value;
        if (!string.IsNullOrWhiteSpace(content))
        {
          var converted = ConvertFromString(content, contentProperty.PropertyType);
          TrySet(instance, contentProperty, converted);
        }
      }
    }

    var elemProps = propertiesInfo.ElementProperties
      .Where(ShouldSerialize)
      .ToDictionary(GetXmlName, p => p, StringComparer.Ordinal);

    foreach (var child in element.Elements())
    {
      if (!elemProps.TryGetValue(child.Name.LocalName, out var property))
        continue;

      if (property.IsXmlArray || IsCollectionProperty(property.PropertyType))
      {
        ReadCollectionProperty(instance, property, child);
        continue;
      }

      var value = ReadPropertyValue(property.PropertyType, child);
      TrySet(instance, property, value);
    }
  }

  /// <summary>
  /// Reads a collection-valued property from a container XML element.
  /// </summary>
  /// <param name="instance">The target model instance.</param>
  /// <param name="property">The collection property metadata.</param>
  /// <param name="collectionElement">The XML element containing collection item elements.</param>
  private void ReadCollectionProperty(object instance, ModelPropertyInfo property, XElement collectionElement)
  {
    var itemType = GetCollectionItemType(property.PropertyType);
    if (itemType == null)
      return;

    var list = property.GetValue(instance) as IList;
    if (list == null)
    {
      list = CreateList(property.PropertyType, itemType);
      if (list != null)
        TrySet(instance, property, list);
    }

    if (list == null)
      return;

    foreach (var child in collectionElement.Elements())
    {
      var itemValue = ReadPropertyValue(itemType, child);
      if (itemValue != null)
        list.Add(itemValue);
    }
  }

  /// <summary>
  /// Reads a single property value from an XML element.
  /// </summary>
  /// <param name="targetType">The property type to deserialize.</param>
  /// <param name="child">The XML element representing the value.</param>
  /// <returns>The converted value for the target type.</returns>
  private object? ReadPropertyValue(Type targetType, XElement child)
  {
    if (typeof(object).IsAssignableFrom(targetType))
    {
      var model = CreateModelInstance(targetType);
      ReadInto(model, child);
      return model;
    }

    return ConvertFromString(child.Value, targetType);
  }

  /// <summary>
  /// Assigns a value to a property when the property is writable.
  /// </summary>
  /// <param name="instance">The target model instance.</param>
  /// <param name="property">The property metadata.</param>
  /// <param name="value">The value to assign.</param>
  private static void TrySet(object instance, ModelPropertyInfo property, object? value)
  {
    if (!property.CanWrite)
      return;

    property.SetValue(instance, value);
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
  /// Determines whether the specified type represents a non-string enumerable collection.
  /// </summary>
  /// <param name="type">The type to evaluate.</param>
  /// <returns><see langword="true"/> when the type is a collection type; otherwise, <see langword="false"/>.</returns>
  private static bool IsCollectionProperty(Type type)
    => type != typeof(string) && typeof(IEnumerable).IsAssignableFrom(type);

  /// <summary>
  /// Resolves the item type for an array or generic collection type.
  /// </summary>
  /// <param name="collectionType">The collection type.</param>
  /// <returns>The collection item type, or <see langword="null"/> when it cannot be determined.</returns>
  private static Type? GetCollectionItemType(Type collectionType)
  {
    if (collectionType.IsArray)
      return collectionType.GetElementType();

    if (collectionType.IsGenericType)
      return collectionType.GetGenericArguments().FirstOrDefault();

    return typeof(object);
  }

  /// <summary>
  /// Creates a writable list instance compatible with the target collection property.
  /// </summary>
  /// <param name="collectionType">The target collection type.</param>
  /// <param name="itemType">The collection item type.</param>
  /// <returns>An <see cref="IList"/> instance that can be assigned to the property, or <see langword="null"/>.</returns>
  private static IList? CreateList(Type collectionType, Type itemType)
  {
    if (!collectionType.IsInterface && !collectionType.IsAbstract)
    {
      if (Activator.CreateInstance(collectionType) is IList concrete)
        return concrete;
    }

    var genericListType = typeof(List<>).MakeGenericType(itemType);
    if (collectionType.IsAssignableFrom(genericListType))
      return (IList?)Activator.CreateInstance(genericListType);

    return null;
  }

  /// <summary>
  /// Converts text content to a specified target CLR type.
  /// </summary>
  /// <param name="text">The XML text value.</param>
  /// <param name="targetType">The destination type.</param>
  /// <returns>The converted value.</returns>
  private static object? ConvertFromString(string text, Type targetType)
  {
    var nonNullable = Nullable.GetUnderlyingType(targetType) ?? targetType;

    if (nonNullable == typeof(string))
      return text;
    if (nonNullable == typeof(Guid))
      return Guid.Parse(text);
    if (nonNullable == typeof(DateTime))
      return XmlConvert.ToDateTime(text, XmlDateTimeSerializationMode.RoundtripKind);
    if (nonNullable == typeof(DateTimeOffset))
      return XmlConvert.ToDateTimeOffset(text);
    if (nonNullable == typeof(TimeSpan))
      return XmlConvert.ToTimeSpan(text);
    if (nonNullable == typeof(bool))
      return XmlConvert.ToBoolean(text);
    if (nonNullable.IsEnum)
      return Enum.Parse(nonNullable, text, ignoreCase: true);

    return Convert.ChangeType(text, nonNullable, CultureInfo.InvariantCulture);
  }
}
