using System.Security.AccessControl;

using Qhta.Conversion;

namespace DocumentModel.DocumentProperties;

/// <summary>
/// Provides XML serialization support for the <see cref="DocumentProperty"/> class.
/// </summary>
public partial class DocumentProperties : IXmlSerializableObject
{
  static DocumentProperties()
  {
    // Register known types for XML serialization
    TypeToStringConverter.RegisterType(typeof(DocumentProperty));
  }
  /// <summary>
  /// Checks if the instance is empty and should be serialized.
  /// </summary>
  bool IXmlSerializableObject.ShouldSerialize() => !IsEmpty();

  void IXmlSerializable.ReadXml(XmlReader reader)
  {
    reader.Read();
    while (reader.NodeType != XmlNodeType.EndElement)
    {
      if (reader.NodeType == XmlNodeType.None)
        return;
      if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "DocumentProperty")
      {
        DocumentProperty property;
        if (reader.GetAttribute("propertyId") == null)
          property = new BuiltInProperty();
        else
          property = new CustomProperty();

        ((IXmlSerializable)property).ReadXml(reader);
        Add(property);
      }
      else
      {
        reader.Read();
      }
    }

    reader.Read();
  }

  void IXmlSerializable.WriteXml(XmlWriter writer)
  {
    foreach (var property in this)
    {
      writer.WriteStartElement("DocumentProperty");
        (property as IXmlSerializable)?.WriteXml(writer);
      writer.WriteEndElement();
    }
  }

}
