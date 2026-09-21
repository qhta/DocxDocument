namespace DocumentModel.Vml;
/// <summary>
/// Provides XML serialization support for the <see cref = "TextBox"/> class.
/// </summary>
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeDefaults))]
[ChildOf(typeof(ShapeType))]
public partial class TextBox : IXmlSerializableObject
{
  /// <summary>
  /// Checks if the instance is empty and should be serialized.
  /// </summary>
  bool IXmlSerializableObject.ShouldSerialize() => !IsEmpty();

  /// <summary>
  /// Deserializes the <see cref = "TexBox"/> value from XML.
  /// </summary>
  /// <param name = "reader">The <see cref = "XmlReader"/> to read from.</param>
  public override void ReadXml(XmlReader reader)
  {
    reader.MoveToContent();

    var serializableProperties = this.GetType().GetModelPropertiesInfo();

    // Read attributes
    ReadAttributes(reader, serializableProperties);

    var isEmptyElement = reader.IsEmptyElement;
    reader.ReadStartElement();
    if (isEmptyElement)
      return;

    var innerXml = reader.NodeType == XmlNodeType.Text ? reader.ReadContentAsString() :
      reader.ReadInnerXml();
    //if (string.IsNullOrWhiteSpace(innerXml))
    //  TextBoxContent = null;
    //else
    //  TextBoxContent = TextBoxContent.Parse(innerXml);

    if (reader.NodeType == XmlNodeType.EndElement)
      reader.ReadEndElement();
  }

  /// <summary>
  /// Serializes the <see cref = "TextBox"/> value to XML.
  /// </summary>
  /// <param name = "writer">The <see cref = "XmlWriter"/> to write to.</param>
  /// <remarks>
  /// The value is written as a string representing <see cref = "TextBox"/> .
  /// </remarks>
  public override void WriteXml(XmlWriter writer)
  {
    base.WriteXml(writer);
    if (TextBoxContent is not null)
      writer.WriteRaw(TextBoxContent.ToString() ?? string.Empty);
  }
}
