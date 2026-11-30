using DocumentFormat.OpenXml.Spreadsheet;

namespace DocumentModel;

/// <summary>
/// Provides XML serialization support for the <see cref="DocumentProperty"/> class.
/// </summary>
public partial class ModelElement : IXmlSerializableObject
{
  private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, MethodInfo[]> XmlAddMethods = new();

  /// <summary>
  /// Checks if the instance is empty and should be serialized.
  /// </summary>
  bool IXmlSerializableObject.ShouldSerialize() => true;// !IsEmpty();

  /// <summary>
  /// Gets the XML schema for the object. This method is not implemented and returns null.
  /// </summary>
  XmlSchema? IXmlSerializable.GetSchema() => null;

  private static void RegisterStringConverters()
  {
    TypeToStringConverter.RegisterType(typeof(DateTime));
  }

  /// <summary>
  /// Reads the XML representation of the current instance from the specified <see cref="XmlReader"/>.
  /// </summary>
  /// <param name="reader"></param>
  public virtual void ReadXml(XmlReader reader)
  {
    ReadXmlCore(reader);
  }

  /// <summary>
  /// Reads the element. Used by <see cref="ReadXml"/> and by generated overrides.
  /// </summary>
  /// <param name="reader">The reader positioned on the element.</param>
  protected void ReadXmlCore(XmlReader reader)
  {
    using var _ = BeginUpdateScope(ModelUpdateScope.DeserializingModel);
    SetIsLoading(true);
    try
    {
      if (reader.NodeType == XmlNodeType.None)
        reader.Read();
      var isElement = reader.NodeType == XmlNodeType.Element;
      if (!isElement)
        throw new XmlException(
          $"Unexpected XML node. Expected start element but {reader.NodeType} found");

      var isEmptyElement = reader.IsEmptyElement;
      var entryElement = reader.Name;

      var serializableProperties = this.GetType().GetModelPropertiesInfo();

      // Read attributes
      ReadAttributes(reader, serializableProperties);

      reader.ReadStartElement();
      if (!isEmptyElement)
      {
        reader.MoveToContent();
        // Read child elements serialized as properties.
        if (reader.NodeType != XmlNodeType.EndElement)
          ReadProperties(reader, serializableProperties);

        // Read remaining child elements serialized as collection items.
        if (reader.NodeType != XmlNodeType.EndElement)
          ReadItems(reader);

        if (reader.NodeType != XmlNodeType.None)
        {
          if (isElement && !isEmptyElement)
          {
            if (reader.NodeType != XmlNodeType.EndElement || reader.Name != entryElement)
              throw new XmlException(
                $"Unexpected XML node. Expected end element for '{entryElement}', but found '{reader.Name}'.");

            reader.ReadEndElement();
          }
        }
      }

      // After model XML deserialization, data is in model fields but usually not yet
      // synchronized to a backstage OpenXml object. Keep the element in "needs sync"
      // state so the first UpdateData call materializes all attributes/elements.
      SetIsUpdated(false);
    }
    finally
    {
      SetIsLoading(false);
    }
  }

  /// <summary>
  /// Reads the attributes of the current XML element and sets the corresponding properties of the current instance.
  /// </summary>
  /// <param name="reader">The <see cref="XmlReader"/> from which the XML representation of the attributes will be read.</param>
  /// <param name="modelProperties">A <see cref="ModelPropertiesInfo"/> object representing the properties to be read from the XML.</param>
  protected virtual void ReadAttributes(XmlReader reader, ModelPropertiesInfo modelProperties)
  {
    if (reader.NodeType == XmlNodeType.Element && reader.MoveToFirstAttribute())
    {
      do
      {
        var propName = reader.LocalName;
        var propValue = reader.Value;
        if (TryReadXmlAttribute(propName, propValue))
          continue;
        var property =
          modelProperties.PropertiesByName.Values.FirstOrDefault(p => p.Name.Equals(propName, StringComparison.OrdinalIgnoreCase));
        if (property != null && property.CanWrite)
        {
          var valueType = property.PropertyType;
          var value = ObjectToStringConverter.ConvertFromString(propValue, valueType);

          property.SetValue(this, value);
        }
      } while (reader.MoveToNextAttribute());
      reader.MoveToElement();
    }
  }

  /// <summary>
  /// Reads a single XML attribute into a property using typed code. Overridden by generated code.
  /// </summary>
  /// <param name="name">The local name of the attribute.</param>
  /// <param name="value">The attribute value.</param>
  /// <returns><see langword="true"/> when the attribute was handled; otherwise the reflection-based lookup is used.</returns>
  protected virtual bool TryReadXmlAttribute(string name, string value) => false;

  /// <summary>
  /// Reads the child elements of the current XML element and sets the corresponding properties of the current instance.
  /// </summary>
  /// <param name="reader">The <see cref="XmlReader"/> from which the XML representation of the properties will be read.</param>
  /// <param name="modelProperties">A <see cref="ModelPropertiesInfo"/> object representing the properties to be read from the XML.</param>
  protected virtual void ReadProperties(XmlReader reader, ModelPropertiesInfo modelProperties)
  {
    while (reader.NodeType == XmlNodeType.Element)
    {

      var propName = reader.LocalName;
      if (Char.IsUpper(propName.First()))
        break;
      var property = modelProperties.PropertiesByName.Values.FirstOrDefault(p => p.Name.Equals(propName, StringComparison.OrdinalIgnoreCase));
      if (property == null)
        break;

      var isEmptyElement = reader.IsEmptyElement;
      var propertyType = property.PropertyType.GetNotNullableType();
      if (property.CanWrite)
      {
        if (propertyType.IsAbstract)
        {
          reader.ReadStartElement();
          var elementName = reader.LocalName;
          var prefix = reader.Prefix;
          var ns = reader.LookupNamespace(prefix);
          var elementType = XmlSerializationHelper.ResolveType(elementName, ns);
          if (elementType == null)
            throw new InvalidOperationException(
              $"Cannot resolve type for element '{elementName}' in namespace '{ns}'");
          var value = Activator.CreateInstance(elementType)!;
          if (value is IXmlSerializable xmlSerializable)
          {
            xmlSerializable.ReadXml(reader);
            property.SetValue(this, value);
          }
          else
          {
            reader.Skip();
          }
          if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == propName)
            reader.ReadEndElement();
        }
        else
        {
          var value = Activator.CreateInstance(propertyType);
          if (value is IXmlSerializable xmlSerializable)
          {
            xmlSerializable.ReadXml(reader);
            property.SetValue(this, value);
          }
          else
          {
            reader.Skip();
          }
        }
      }
      else
      {
        var value = property.GetValue(this);
        if (value is IXmlSerializable xmlSerializable)
          xmlSerializable.ReadXml(reader);
        else
          reader.Skip();
      }
    }
  }

  /// <summary>
  /// Reads the child elements of the current XML element and adds them to the current instance using the appropriate "Add" method.
  /// </summary>
  /// <param name="reader">The <see cref="XmlReader"/> from which the XML representation of the items will be read.</param>
  /// <exception cref="InvalidOperationException">Thrown when no suitable Add method is found for a given type.</exception>
  protected virtual void ReadItems(XmlReader reader)
  {
    var thisType = this.GetType();
    var addMethods = XmlAddMethods.GetOrAdd(thisType, type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
      .Where(m => m.Name.StartsWith("Add") && m.GetParameters().Length == 1).ToArray());

    while (reader.NodeType == XmlNodeType.Element)
    {
      var localName = reader.LocalName;
      var prefix = reader.Prefix;
      var ns = reader.LookupNamespace(prefix);
      var elementType = XmlSerializationHelper.ResolveType(localName, ns);
      if (elementType == null)
        throw new InvalidOperationException(
          $"Cannot resolve type for element '{localName}' in namespace '{ns}'");
      if (!AcceptsXmlItem(elementType))
      {
        reader.Skip();
        continue;
      }
      var item = Activator.CreateInstance(elementType)!;
      if (item is IXmlSerializable xmlSerializable)
      {
        xmlSerializable.ReadXml(reader);
        var contentPropertyInfo = this.GetType().GetContentPropertyInfo();
        if (contentPropertyInfo != null && contentPropertyInfo.PropertyType.IsEnumerable())
        {
          var contentPropertyInstance = contentPropertyInfo.GetValue(this);
          if (contentPropertyInstance is IList list)
          {
            list.Add(item);
          }
          else
          {
            throw new InvalidOperationException(
              $"Content property '{contentPropertyInfo.Name}' in {thisType.FullName} is not a collection type.");
          }
        }
        else
          if (contentPropertyInfo != null && contentPropertyInfo.PropertyType.IsAssignableFrom(elementType))
          {
            try
            {
              contentPropertyInfo.SetValue(this, item);
            }
            catch (Exception e)
            {
              throw e.GetBaseException();
            }
          }
          else
          {
            var addMethod =
              addMethods.FirstOrDefault(m => m.GetParameters()[0].ParameterType.IsAssignableFrom(elementType));

            if (addMethod != null)
            {
              try
              {
                addMethod.Invoke(this, BindingFlags.DoNotWrapExceptions, null, [item], null);
              }
              catch (Exception e)
              {
                throw e.GetBaseException();
              }
            }
            else
            {

              {
                throw new InvalidOperationException(
                  $"No suitable Add method found in {thisType.FullName} for {elementType.FullName}");
              }
            }
          }
      }
      else
      {
        throw new InvalidOperationException($"Item of type {elementType.FullName} does not implement IXmlSerializable");
      }
    }
  }

  /// <summary>
  /// Determines whether the current instance accepts an XML item of the specified type.
  /// This method can be overridden in derived classes to provide custom logic for accepting or rejecting specific item types.
  /// </summary>
  /// <param name="itemType">The type of the XML item to check.</param>
  /// <returns>True if the item is accepted; otherwise, false.</returns>
  protected virtual bool AcceptsXmlItem(Type itemType)
  {
    return true;
  }

  /// <summary>
  /// Writes the XML representation of the current instance to the specified <see cref="XmlWriter"/>, including the root element.
  /// </summary>
  /// <param name="writer">The <see cref="XmlWriter"/> to which the XML representation of the current instance will be written.</param>
  public virtual void WriteRootElement(XmlWriter writer)
  {
    var (elementName, elementNamespace) = GetElementNameAndNamespace(this.GetType(), this.GetType().Name);
    WriteStartElement(writer, elementName, elementNamespace);
    foreach (var ns in XmlSerializationHelper.Namespaces.ToArray())
      writer.WriteAttributeString("xmlns", ns.Name, null, ns.Namespace);
    WriteXml(writer);
    writer.WriteEndElement();
  }

  /// <summary>
  /// Writes the XML representation of the current instance to the specified <see cref="XmlWriter"/>.
  /// </summary>
  /// <param name="writer">The <see cref="XmlWriter"/> to which the XML representation of the current instance will be written.</param>
  public virtual void WriteXml(XmlWriter writer)
  {
    var modelProperties = this.GetType().GetModelPropertiesInfo();
    WriteAttributes(writer, modelProperties.AttributeProperties, out var extraElementProperties);
#pragma warning disable IDE0028
    WriteProperties(writer, modelProperties.ElementProperties.Concat(extraElementProperties).ToArray());
#pragma warning restore IDE0028
    if (modelProperties.ContentProperty != null)
      WriteContentProperty(writer, modelProperties.ContentProperty);
    else
      WriteItems(writer);
  }

  /// <summary>
  /// Writes everything that follows attributes written by a generated <c>WriteXml</c> override:
  /// remaining attributes, child element properties and content.
  /// </summary>
  /// <param name="writer">The target writer.</param>
  /// <param name="extraAttributeNames">Names of attribute properties that have to be written as child elements.</param>
  /// <param name="handledAttributeNames">Names of attribute properties already written by generated code.</param>
  protected void WriteXmlContent(XmlWriter writer, List<string>? extraAttributeNames, string[] handledAttributeNames)
  {
    var modelProperties = this.GetType().GetModelPropertiesInfo();
    var layout = GetXmlWriteLayout(modelProperties, handledAttributeNames);

    var extraElementProperties = Array.Empty<ModelPropertyInfo>();
    if (layout.RemainingAttributes.Length > 0)
    {
      WriteAttributes(writer, layout.RemainingAttributes, out extraElementProperties);
    }
    var elementProperties = layout.ElementProperties;
    if (extraAttributeNames != null || extraElementProperties.Length > 0)
    {
      var list = new List<ModelPropertyInfo>(elementProperties);
      if (extraAttributeNames != null)
        foreach (var name in extraAttributeNames)
          if (modelProperties.PropertiesByName.TryGetValue(name, out var extra))
            list.Add(extra);
      list.AddRange(extraElementProperties);
      elementProperties = list.ToArray();
    }
    WriteProperties(writer, elementProperties);
    if (modelProperties.ContentProperty != null)
      WriteContentProperty(writer, modelProperties.ContentProperty);
    else
      WriteItems(writer);
  }

  private sealed record XmlWriteLayout(ModelPropertiesInfo Source, ModelPropertyInfo[] RemainingAttributes, ModelPropertyInfo[] ElementProperties);

  private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, XmlWriteLayout> XmlWriteLayouts = new();

  private XmlWriteLayout GetXmlWriteLayout(ModelPropertiesInfo modelProperties, string[] handledAttributeNames)
  {
    var type = GetType();
    if (XmlWriteLayouts.TryGetValue(type, out var layout) && ReferenceEquals(layout.Source, modelProperties))
      return layout;
    layout = new XmlWriteLayout(modelProperties,
      modelProperties.AttributeProperties.Where(p => Array.IndexOf(handledAttributeNames, p.Name) < 0).ToArray(),
      modelProperties.ElementProperties.ToArray());
    XmlWriteLayouts[type] = layout;
    return layout;
  }

  /// <summary>
  /// Writes the attributes of the current instance to the specified <see cref="XmlWriter"/>.
  /// </summary>
  /// <param name="writer">The <see cref="XmlWriter"/> to which the XML representation of the attributes will be written.</param>
  /// <param name="attributeProperties">An array of <see cref="PropertyInfo"/> objects representing the properties to be written as attributes.</param>
  /// <param name="extraElementProperties">An array  of <see cref="PropertyInfo"/> objects representing the properties to be written as child elements.</param>
  protected virtual void WriteAttributes(XmlWriter writer, IEnumerable<ModelPropertyInfo> attributeProperties,
    out ModelPropertyInfo[] extraElementProperties)
  {
    List<ModelPropertyInfo> extraElements = new List<ModelPropertyInfo>();
    try
    {
      foreach (var property in attributeProperties)
      {
        var value = property.GetValue(this);
        if (value != null)
        {
          var valueType = value.GetType();

          TypeToStringConverter.RegisterType(valueType);
          string? valueString = null;
          if (property.MeasureUnit is { } measureUnit)
            valueString = ObjectToStringConverter.ConvertToString(value, measureUnit);
          else
            valueString = ObjectToStringConverter.ConvertToString(value);

          if (valueString != null)
            writer.WriteAttributeString(property.Name.ToLowerFirst(), valueString);
          else
            extraElements.Add(property);

        }
      }
      extraElementProperties = extraElements.ToArray();
    }
    catch (Exception ex)
    {
      Debug.WriteLine(ex);
      throw;
    }
  }


  /// <summary>
  /// Writes the properties of the current instance to the specified <see cref="XmlWriter"/> as child elements.
  /// </summary>
  /// <param name="writer">The <see cref="XmlWriter"/> to which the XML representation of the properties will be written.</param>
  /// <param name="elementProperties">An array of <see cref="ModelPropertyInfo"/> objects representing the properties to be written as child elements.</param>
  protected virtual void WriteProperties(XmlWriter writer, ModelPropertyInfo[] elementProperties)
  {
    if (elementProperties.Any())
    {
      foreach (var property in elementProperties)
      {
        var value = property.GetValue(this);
        if (value != null)
        {
          string? elementName = null;
          if (property.IsXmlElement)
          {
            elementName = property.XmlName ?? property.Name.ToLowerFirst();
          }
          else if (property.IsXmlArray)
            elementName = property.XmlName ?? property.Name.ToLowerFirst();
          if (string.IsNullOrEmpty(elementName))
          {
            if (value is IXmlSerializable xmlSerializable)
              xmlSerializable.WriteXml(writer);
          }
          else
          {
            if (value is IXmlSerializableObject xmlSerializable && xmlSerializable.ShouldSerialize())
            {
              writer.WriteStartElement(elementName);
              if (property.PropertyType.IsAbstract)
              {
                var (instanceElementName, elementNamespace) = GetElementNameAndNamespace(value.GetType(), value.GetType().Name);
                WriteStartElement(writer, instanceElementName, elementNamespace);
                xmlSerializable.WriteXml(writer);
                writer.WriteEndElement();
              }
              else
                xmlSerializable.WriteXml(writer);
              writer.WriteEndElement();
            }
          }
        }
      }
    }
  }


  /// <summary>
  /// Writes the child elements of the current instance to the specified <see cref="XmlWriter"/>.
  /// </summary>
  /// <param name="writer">The <see cref="XmlWriter"/> to which the XML representation of the child elements will be written.</param>
  protected virtual void WriteItems(XmlWriter writer)
  {
    if (this is IEnumerable enumerable)
    {
      foreach (var item in enumerable)
      {
        var itemType = item.GetType();
        if (item is IXmlSerializable xmlSerializable)
        {
          var (elementName, elementNamespace) = GetElementNameAndNamespace(itemType, itemType.Name);
          WriteStartElement(writer, elementName, elementNamespace);
          xmlSerializable.WriteXml(writer);
          writer.WriteEndElement();
        }
      }
    }
  }

  /// <summary>
  /// Writes content of the current instance represented by the <paramref name="contentProperty"/> to the specified <see cref="XmlWriter"/>.
  /// </summary>
  /// <param name="writer">The <see cref="XmlWriter"/> to which the XML representation of the content will be written.</param>
  /// <param name="contentProperty">The <see cref="ModelPropertyInfo"/> representing the content property to be written.</param>
  protected virtual void WriteContentProperty(XmlWriter writer, ModelPropertyInfo contentProperty)
  {
    var value = contentProperty.GetValue(this);
    if (value is IEnumerable enumerable)
    {
      foreach (var item in enumerable)
      {
        var itemType = item.GetType();
        if (item is IXmlSerializable xmlSerializable)
        {
          var (elementName, elementNamespace) = GetElementNameAndNamespace(itemType, itemType.Name);
          WriteStartElement(writer, elementName, elementNamespace);
          xmlSerializable.WriteXml(writer);
          writer.WriteEndElement();
        }
      }
    }
    else if (value is not null)
    {
      var valueType = value.GetType();
      var (elementName, elementNamespace) = GetElementNameAndNamespace(valueType, valueType.Name);
      if (value is IXmlSerializable xmlSerializable)
      {
        WriteStartElement(writer, elementName, elementNamespace);
        xmlSerializable.WriteXml(writer);
        writer.WriteEndElement();
      }
    }
  }

  private static (string ElementName, string? Namespace) GetElementNameAndNamespace(Type elementType, string fallbackName)
  {
    var (xmlRootName, xmlRootNamespace) = ModelTypeMapping.GetXmlRoot(elementType);
    var elementName = string.IsNullOrEmpty(xmlRootName) ? fallbackName : xmlRootName;
    var elementNamespace = string.IsNullOrEmpty(xmlRootNamespace) ? null : xmlRootNamespace;
    return (elementName, elementNamespace);
  }

  private static void WriteStartElement(XmlWriter writer, string elementName, string? elementNamespace)
  {
    if (string.IsNullOrEmpty(elementNamespace))
    {
      writer.WriteStartElement(elementName);
      return;
    }

    var prefix = writer.LookupPrefix(elementNamespace);
    if (string.IsNullOrEmpty(prefix))
      prefix = GetPreferredPrefix(elementNamespace);
    writer.WriteStartElement(prefix, elementName, elementNamespace);
  }

  private static string? GetPreferredPrefix(string elementNamespace)
  {
    return elementNamespace switch
    {
      "DocumentModel.Math" => "m",
      "DocumentModel.Wordprocessing" => "w",
      "DocumentModel.Drawings" => "d",
      "DocumentModel.Wordprocessing.Drawings" => "wd",
      "DocumentModel.Drawings.Wordprocessing" => "dw",
      "DocumentModel.Properties" => "pr",
      "DocumentModel.Vml" => "v",
      _ => null,
    };
  }

}
