namespace DocumentModel;

/// <summary>
/// Provides XML serialization support for the <see cref="CentiPoints"/> structure.
/// </summary>
public partial class CentiPoints : IXmlSerializableObject
{
  /// <summary>
  /// Checks if the instance is empty and should be serialized.
  /// </summary>
  bool IXmlSerializableObject.ShouldSerialize() => true;

  /// <summary>
  /// Gets the XML schema for the object. This method is not implemented and returns null.
  /// </summary>
  XmlSchema? IXmlSerializable.GetSchema() => null;

  /// <summary>
  /// Deserializes the <see cref="CentiPoints"/> value from XML.
  /// Accepts numeric values and values with unit suffixes (mm, cm, pt, in).
  /// </summary>
  /// <param name="reader">The <see cref="XmlReader"/> to read from.</param>
  /// <remarks>
  /// The method handles the following formats:
  /// <list type="bullet">
  /// <item><description>Plain numeric values (e.g., "144" representing half-points directly)</description></item>
  /// <item><description>Values with millimeter suffix (e.g., "25.4mm")</description></item>
  /// <item><description>Values with centimeter suffix (e.g., "2.54cm")</description></item>
  /// <item><description>Values with point suffix (e.g., "12pt" will be converted to 24 half-points)</description></item>
  /// <item><description>Values with inch suffix (e.g., "1in" will be converted to 144 half-points)</description></item>
  /// <item><description>Empty elements</description></item>
  /// </list>
  /// Commas in the input are automatically replaced with periods for decimal separator consistency.
  /// </remarks>
  void IXmlSerializable.ReadXml(XmlReader reader)
  {
    if (reader.IsEmptyElement)
    {
      reader.Read();
      return;
    }

    reader.Read(); // Move to content

    if (reader.NodeType == XmlNodeType.Text || reader.NodeType == XmlNodeType.CDATA)
    {
      string halfPointsString = reader.Value;

      if (!string.IsNullOrEmpty(halfPointsString))
      {
        CentiPoints parsedValue = new CentiPoints(halfPointsString);

        System.Runtime.CompilerServices.Unsafe.AsRef(in value) = parsedValue.value;
        System.Runtime.CompilerServices.Unsafe.AsRef(in unit) = parsedValue.Unit;
      }

      reader.Read(); // Move past text
    }

    if (reader.NodeType == XmlNodeType.EndElement)
    {
      reader.Read(); // Move past end element
    }
  }

  /// <summary>
  /// Serializes the <see cref="CentiPoints"/> value to XML.
  /// </summary>
  /// <param name="writer">The <see cref="XmlWriter"/> to write to.</param>
  /// <remarks>
  /// The value is written as a plain numeric string representing half-points without unit suffix.
  /// </remarks>
  void IXmlSerializable.WriteXml(XmlWriter writer)
  {
    writer.WriteString(ToString());
  }
}
