
namespace DocumentModel.Drawings;
/// <summary>
/// Provides XML serialization support for the <see cref = "PercentageTransformation"/> structure.
/// </summary>
public partial class PercentageTransformation<T>: IXmlSerializableObject
{
  /// <summary>
  /// Checks if the instance is empty and should be serialized.
  /// </summary>
  bool IXmlSerializableObject.ShouldSerialize() => !IsEmpty();

  /// <summary>
  /// Gets the XML schema for the object. This method is not implemented and returns null.
  /// </summary>
  XmlSchema? IXmlSerializable.GetSchema() => null;

  /// <summary>
  /// Deserializes the instance from XML.
  /// </summary>
  /// <param name = "reader">The <see cref = "XmlReader"/> to read from.</param>
  void IXmlSerializable.ReadXml(XmlReader reader)
  {
    string? indexStr = reader.GetAttribute("value");
    if (!string.IsNullOrEmpty(indexStr))
    {
      Value = Percentage.Parse(indexStr);
    }
    reader.Read();
  }

  /// <summary>
  /// Serializes the instance to XML.
  /// </summary>
  /// <param name = "writer">The <see cref = "XmlWriter"/> to write to.</param>

  void IXmlSerializable.WriteXml(XmlWriter writer)
  {
    writer.WriteAttributeString("value", Value.ToString());
  }
}
