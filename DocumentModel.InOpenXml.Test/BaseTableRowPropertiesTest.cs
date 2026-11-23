namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for BaseTableRowProperties.
/// </summary>
public class BaseTableRowPropertiesTest : _AbstractModelTestClass<BaseTableRowProperties>
{

  /// <summary>
  /// Do not run StoreInOpenXml
  /// </summary>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    if (whichTests.HasFlag(WhichTest.OtherTests) && !TestConditionalFormatAndJustificationRoundTrip())
      return false;
    whichTests &= WhichTest.JsonSerialization | WhichTest.XmlSerialization | WhichTest.EdgeCases;
    return base.Run(whichTests, verbose);
  }

  private static bool TestConditionalFormatAndJustificationRoundTrip()
  {
    foreach (var value in new[] { "left", "center", "right" })
    {
      var source = new DXW.TableRowProperties(
        $"<w:trPr xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:cnfStyle w:val=\"100000000000\" w:firstRow=\"1\"/><w:jc w:val=\"{value}\"/></w:trPr>");
      var model = new TableRowProperties();
      model.SetBackstageObject(source);
      var xml = XmlSerializationHelper.SerializeObjectToXml(model);
      var restored = new TableRowProperties();
      using (var reader = XmlReader.Create(new StringReader(xml)))
        restored.ReadXml(reader);
      var expected = Enum.Parse<TableRowAlignment>(value, true);
      if (restored.TableJustification != expected || restored.ConditionalFormatFlags != ConditionalFormatFlags.FirstRow)
        throw new InvalidOperationException($"Row properties did not survive model XML serialization: {xml}");

      var result = new DXW.TableRowProperties();
      for (var i = 0; i < 2; i++)
      {
        DM.OpenXml.OpenXmlModelConverter.TryUpdateData(restored, result);
        var children = result.ChildElements.ToArray();
        if (children.Length != 2 || children[0] is not DXW.ConditionalFormatStyle conditional ||
            conditional.Val?.Value != "100000000000" || children[1] is not DXW.TableJustification justification ||
            justification.Val?.InnerText != value)
          throw new InvalidOperationException($"Row properties did not survive Open XML update: {result.OuterXml}");
      }
    }

    var sourceBody = new DXW.Body("<w:body xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:tbl><w:tblPr/><w:tblGrid/><w:tr><w:trPr><w:cnfStyle w:val=\"100000000000\" w:firstRow=\"1\"/><w:jc w:val=\"center\"/></w:trPr><w:tc><w:p/></w:tc></w:tr></w:tbl></w:body>");
    var body = new Body(sourceBody);
    var tableXml = XmlSerializationHelper.SerializeObjectToXml(body.Items.Single());
    var table = new Table();
    using (var reader = System.Xml.Linq.XElement.Parse(tableXml).CreateReader())
      table.ReadXml(reader);
    var targetBody = new DXW.Body();
    new Body(targetBody).Add(table);
    var rowProperties = targetBody.Descendants<DXW.TableRowProperties>().Single();
    if (rowProperties.ChildElements.Count != 2 || rowProperties.FirstChild is not DXW.ConditionalFormatStyle ||
        rowProperties.GetFirstChild<DXW.TableJustification>()?.Val?.InnerText != "center")
      throw new InvalidOperationException($"Body serialization lost row justification: {targetBody.OuterXml}");
    return true;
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
      TableJustification = isUpdated ? TableRowAlignment.Center : TableRowAlignment.Left,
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