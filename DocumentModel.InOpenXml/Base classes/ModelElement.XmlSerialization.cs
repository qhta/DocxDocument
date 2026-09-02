namespace DocumentModel;

/// <summary>
/// Provides XML serialization support for the <see cref="DocumentProperty"/> class.
/// </summary>
public partial class ModelElement : IXmlSerializableObject
{
  /// <summary>
  /// Checks if the instance is empty and should be serialized.
  /// </summary>
  bool IXmlSerializableObject.ShouldSerialize() => !IsEmpty();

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
    reader.MoveToContent();

    var serializableProperties = this.GetType().GetSerializablePropertiesInfo();

    // Read attributes
    ReadAttributes(reader, serializableProperties);

    var isEmptyElement = reader.IsEmptyElement;
    reader.ReadStartElement();
    if (isEmptyElement)
      return;

    reader.MoveToContent();

    // Read child elements serialized as properties.
    ReadProperties(reader, serializableProperties);

    // Read remaining child elements serialized as collection items.

    ReadItems(reader);
    if (reader.NodeType == XmlNodeType.EndElement)
      reader.ReadEndElement();
  }

  /// <summary>
  /// Reads the attributes of the current XML element and sets the corresponding properties of the current instance.
  /// </summary>
  /// <param name="reader">The <see cref="XmlReader"/> from which the XML representation of the attributes will be read.</param>
  /// <param name="serializableProperties">A <see cref="SerializablePropertiesInfo"/> object representing the properties to be read from the XML.</param>
  protected virtual void ReadAttributes(XmlReader reader, SerializablePropertiesInfo serializableProperties)
  {
    if (reader.NodeType == XmlNodeType.Element && reader.MoveToFirstAttribute())
    {
      do
      {
        var propName = reader.LocalName;
        var propValue = reader.Value;
        var property =
          serializableProperties.FirstOrDefault(p => p.Name.Equals(propName, StringComparison.OrdinalIgnoreCase));
        if (property != null && property.CanWrite)
        {
          var valueType = property.PropertyType.GetNotNullableType();
          var value = ObjectToStringConverter.ConvertFromString(propValue, valueType);
          if (this is IDirectAccessElement directAccessElement)
          {
            if (directAccessElement.HasDirectAccess)
              directAccessElement.SetDataSource(GetBackstageElement());
          }
          property.SetValue(this, value);
        }
      } while (reader.MoveToNextAttribute());

      reader.MoveToElement();
    }
  }

  /// <summary>
  /// Reads the child elements of the current XML element and sets the corresponding properties of the current instance.
  /// </summary>
  /// <param name="reader">The <see cref="XmlReader"/> from which the XML representation of the properties will be read.</param>
  /// <param name="serializableProperties">A <see cref="SerializablePropertiesInfo"/> object representing the properties to be read from the XML.</param>
  protected virtual void ReadProperties(XmlReader reader, SerializablePropertiesInfo serializableProperties)
  {
    while (reader.NodeType == XmlNodeType.Element)
    {
      var propName = reader.LocalName;
      var property = serializableProperties.FirstOrDefault(p => p.Name.Equals(propName, StringComparison.OrdinalIgnoreCase));
      if (property == null)
        break;

      var propertyType = property.PropertyType.GetNotNullableType();
      if (property.CanWrite)
      {
        var value = property.GetValue(this) ?? Activator.CreateInstance(propertyType);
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
      else
      {
        var value = property.GetValue(this);
        if (value is IXmlSerializable xmlSerializable)
          xmlSerializable.ReadXml(reader);
        else
          reader.Skip();
      }
    }
    reader.MoveToContent();
  }

  /// <summary>
  /// Reads the child elements of the current XML element and adds them to the current instance using the appropriate "Add" method.
  /// </summary>
  /// <param name="reader">The <see cref="XmlReader"/> from which the XML representation of the items will be read.</param>
  /// <exception cref="ApplicationException">Thrown when no suitable Add method is found for a given type.</exception>
  protected virtual void ReadItems(XmlReader reader)
  {
    var thisType = this.GetType();
    var addMethods = thisType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
      .Where(m => m.Name.StartsWith("Add") && m.GetParameters().Length == 1).ToArray();

    while (reader.NodeType == XmlNodeType.Element)
    {
      var elementName = reader.LocalName;
      var prefix = reader.Prefix;
      var ns = reader.LookupNamespace(prefix);
      var elementType = XmlSerializationHelper.ResolveType(elementName, ns);
      if (!AcceptsXmlItem(elementType))
      {
        reader.Skip();
        continue;
      }
      var item = Activator.CreateInstance(elementType)!;
      var thisOpenXmlElement = this.GetBackstageObject("ReadItems") as DX.OpenXmlCompositeElement;
      if (item is ModelElement modelItem)
      {
        var itemOpenXmlElement = modelItem.GetBackstageObject("ReadItems") as DX.OpenXmlElement;
        if (thisOpenXmlElement is not null && itemOpenXmlElement is not null)
        {
          thisOpenXmlElement.Append(itemOpenXmlElement);
        }
      }

      if (item is IXmlSerializable xmlSerializable)
      {
        xmlSerializable.ReadXml(reader);
        var addMethod =
          addMethods.FirstOrDefault(m => m.GetParameters()[0].ParameterType.IsAssignableFrom(elementType));
        if (addMethod != null)
        {
          try
          {
            addMethod.Invoke(this, [item]);
          }
          catch (Exception e)
          {
            throw e.GetBaseException();
          }
        }
        else
        {
          var contentProperty = GetContentPropertyInfo();
          if (contentProperty != null && contentProperty.PropertyType.IsAssignableFrom(elementType))
          {
            try
            {
              contentProperty.SetValue(this, item);
            }
            catch (Exception e)
            {
              throw e.GetBaseException();
            }
          }
          else
          {
            throw new ApplicationException(
              $"No suitable Add method found in {thisType.FullName} for {elementType.FullName}");
          }
        }
      }
      else
      {
        throw new ApplicationException($"Item of type {elementType.FullName} does not implement IXmlSerializable");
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
    var serializableProperties = this.GetType().GetSerializablePropertiesInfo();
    WriteAttributes(writer, serializableProperties.AttributeProperties, out var extraElementProperties);
    WriteProperties(writer, serializableProperties.ElementProperties.Concat(extraElementProperties).ToArray());
    if (serializableProperties.ContentProperty != null)
      WriteContentProperty(writer, serializableProperties.ContentProperty);
    else
      WriteItems(writer);
  }

  /// <summary>
  /// Writes the attributes of the current instance to the specified <see cref="XmlWriter"/>.
  /// </summary>
  /// <param name="writer">The <see cref="XmlWriter"/> to which the XML representation of the attributes will be written.</param>
  /// <param name="attributeProperties">An array of <see cref="PropertyInfo"/> objects representing the properties to be written as attributes.</param>
  /// <param name="extraElementProperties">An array  of <see cref="PropertyInfo"/> objects representing the properties to be written as child elements.</param>
  protected virtual void WriteAttributes(XmlWriter writer, PropertyInfo[] attributeProperties, out PropertyInfo[] extraElementProperties)
  {
    List<PropertyInfo> extraElements = new List<PropertyInfo>();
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
          if (property.GetCustomAttributeDiag<MeasureUnitAttribute>() is { } measureUnitAttribute)
            valueString = ObjectToStringConverter.ConvertToString(value, measureUnitAttribute.MeasureUnit);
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
  /// <param name="elementProperties">An array of <see cref="PropertyInfo"/> objects representing the properties to be written as child elements.</param>
  protected virtual void WriteProperties(XmlWriter writer, PropertyInfo[] elementProperties)
  {
    if (elementProperties.Any())
    {
      foreach (var property in elementProperties)
      {
        if (property.Name== "DigitalSignature")
          Debug.Assert(true);
        var value = property.GetValue(this);
        if (value != null)
        {
          string? elementName = null;
          if (property.GetCustomAttributeDiag<XmlElementAttribute>() is XmlElementAttribute xmlElementAttribute)
          {
            elementName = xmlElementAttribute.ElementName;
          }
          else
          {
            if (property.GetCustomAttributeDiag<XmlArrayAttribute>() is XmlArrayAttribute xmlArrayAttribute)
              elementName = xmlArrayAttribute.ElementName;
            else
              elementName = property.Name.ToLowerFirst();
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
                xmlSerializable.WriteXml(writer);
                writer.WriteEndElement();
              }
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
  /// <param name="contentProperty">The <see cref="PropertyInfo"/> representing the content property to be written.</param>
  protected virtual void WriteContentProperty(XmlWriter writer, PropertyInfo contentProperty)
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
    var xmlRoot = elementType.GetCustomAttributeDiag<XmlRootAttribute>();
    var elementName = string.IsNullOrEmpty(xmlRoot?.ElementName) ? fallbackName : xmlRoot!.ElementName;
    var elementNamespace = string.IsNullOrEmpty(xmlRoot?.Namespace) ? null : xmlRoot.Namespace;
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

  /// <summary>
  /// Gets the properties of the current instance that should be serialized to XML.
  /// </summary>
  /// <returns>An array of <see cref="PropertyInfo"/> objects representing the serializable properties.</returns>
  protected virtual PropertyInfo[] GetSerializableProperties() => this.GetType().GetSerializablePropertiesInfo().SerializableProperties;

  /// <summary>
  /// Gets the content property info of the current instance that should be serialized to XML.
  /// </summary>
  /// <returns>A <see cref="PropertyInfo"/> object representing the content property, or null if none exists.</returns>
  protected virtual PropertyInfo? GetContentPropertyInfo() => 
    this.GetType().GetSerializablePropertiesInfo().ContentProperty;
}


/// <summary>
/// Provides utility methods for XML serialization
/// </summary>
public static class XmlSerializationTool
{

}
