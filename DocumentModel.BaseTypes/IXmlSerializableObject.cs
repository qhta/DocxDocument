using System.Xml;
using System.Xml.Schema;

namespace DocumentModel;

/// <summary>
/// This interface defines methods for XML serialization and deserialization of objects.
/// It replaces the standard IXmlSerializable interface by adding a method to determine whether the object should be serialized.
/// </summary>
public interface IXmlSerializableObject : IXmlSerializable
{
  /// <summary>
  /// Determines whether the current object should be serialized.
  /// </summary>
  /// <returns><see langword="true"/> if the object should be serialized; otherwise, <see langword="false"/>.</returns>
  public bool ShouldSerialize();

  ///// <summary>
  ///// Reads the XML representation of the object from the specified <see cref="XmlReader"/>.
  ///// </summary>
  ///// <param name="reader"></param>
  //void ReadXml(XmlReader reader);

  ///// <summary>
  ///// Writes the XML representation of the object to the specified <see cref="XmlWriter"/>.
  ///// </summary>
  ///// <param name="writer"></param>
  //void WriteXml(XmlWriter writer);
}