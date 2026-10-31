namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for BaseTableRowProperties.
/// </summary>
public class BaseTableRowPropertiesTest : _AbstractModelTestClass<BaseTableRowProperties>
{
  /// <summary>
  /// Paragraphs all BaseTableRowProperties tests.
  /// </summary>
  /// <returns>True if all tests pass; otherwise, false.</returns>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    whichTests &= WhichTest.JsonSerialization | WhichTest.XmlSerialization | WhichTest.EdgeCases;
    return base.Run(whichTests, verbose);
  }

  /// <summary>
  /// Creates a sample BaseTableRowProperties object with test data for serialization tests.
  /// </summary>
  /// <returns></returns>
  protected override BaseTableRowProperties CreateSampleData()
  {
    return CreateBaseTableRowProperties(false);
  }


  /// <summary>
  /// Creates a sample BaseTableRowProperties object with test data for all properties,
  /// optionally with updated values for update scenarios.
  /// </summary>
  /// <param name="isUpdated">Indicates whether to create updated sample properties for update scenarios.</param>
  /// <returns>A populated BaseTableRowProperties object.</returns>
  private BaseTableRowProperties CreateBaseTableRowProperties(bool isUpdated = false)
  {
    return new BaseTableRowProperties
    {
      RowHeight = new HeightMeasure
      {
        Value = isUpdated ? 420 : 360,
        Type = isUpdated ? HeightMeasureType.Exact : HeightMeasureType.AtLeast
      },
      CantSplit = true,
      IsHeader = isUpdated,
      RowAlignment = isUpdated ? TableRowAlignment.Center : TableRowAlignment.Left,
      CellSpacing = isUpdated ? new TableMeasure(120) : new TableMeasure(60),
      GlyphHidden = isUpdated,
      GridBefore = isUpdated ? 1 : 0,
      GridAfter = isUpdated ? 2 : 1,
      WidthBefore = isUpdated ? new TableMeasure(720) : new TableMeasure(360),
      WidthAfter = isUpdated ? new TableMeasure(720) : new TableMeasure(360),
      DivId = isUpdated ? "row-div-updated" : "row-div",
      //ConditionalFormatStyle = ConditionalFormatFlags.FirstRow | ConditionalFormatFlags.FirstColumn
    };
  }

  /// <summary>
  /// Serializes a Styles object to an XML string.
  /// </summary>
  /// <param name="props">The Styles object to serialize.</param>
  /// <returns>The serialized XML string.</returns>
  private string SerializeToXml(Styles props)
  {
    var xmlSerializer = new XmlSerializer(typeof(Styles));
    using (var stringWriter = new StringWriter())
    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
    {
      xmlSerializer.Serialize(xmlWriter, props);
      return stringWriter.ToString();
    }
  }

  /// <summary>
  /// Deserializes a Styles object from an XML string.
  /// </summary>
  /// <param name="xml">The XML string to deserialize.</param>
  /// <returns>The deserialized Styles object, or null if deserialization fails.</returns>
  private Styles? DeserializeFromXml(string xml)
  {
    var xmlSerializer = new XmlSerializer(typeof(Styles));
    using (var stringReader = new StringReader(xml))
    {
      return (Styles?)xmlSerializer.Deserialize(stringReader);
    }
  }

  /// <summary>
  /// Serializes a Styles object to a JSON string.
  /// </summary>
  /// <param name="props">The Styles object to serialize.</param>
  /// <returns>The serialized JSON string.</returns>
  private string SerializeToJson(Styles props)
  {
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    return JsonSerializer.Serialize(props, jsonOptions);
  }

  /// <summary>
  /// Deserializes a Styles object from a JSON string.
  /// </summary>
  /// <param name="json">The JSON string to deserialize.</param>
  /// <returns>The deserialized Styles object, or null if deserialization fails.</returns>
  private Styles? DeserializeFromJson(string json)
  {
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    return JsonSerializer.Deserialize<Styles>(json, jsonOptions);
  }

  /// <summary>
  /// Gets the OpenXml representation of the model collection from the specified document.
  /// </summary>
  /// <param name="document">The document from which to retrieve the OpenXml representation.</param>
  /// <returns>The OpenXml representation of the model collection.</returns>
  protected override string GetOpenXmlFromDocument(Document document)
  {
    return document.WordprocessingDocument!.MainDocumentPart!.StyleDefinitionsPart!.Styles!.OuterXml;
  }
}