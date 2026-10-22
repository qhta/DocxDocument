namespace DocumentModel.InOpenXml.Test
{
  /// <summary>
  /// Comprehensive test for BaseTableProperties.
  /// </summary>
  public class BaseTablePropertiesTest : _AbstractModelTestClass<BaseTableProperties>
  {
    /// <summary>
    /// Paragraphs all BaseTableProperties tests.
    /// </summary>
    /// <returns>True if all tests pass; otherwise, false.</returns>
    public override bool Run(WhichTest whichTests, bool verbose)
    {
      whichTests &= WhichTest.JsonSerialization | WhichTest.XmlSerialization | WhichTest.EdgeCases;
      return base.Run(whichTests, verbose);
    }

    /// <summary>
    /// Creates a sample BaseTableProperties object with test data for all properties.
    /// </summary>
    /// <returns></returns>
    protected override BaseTableProperties CreateSampleData()
    {
      return CreateBaseTableProperties(false);
    }

    /// <summary>
    /// Creates a sample BaseTableProperties object with test data for all properties,
    /// optionally with updated values for update scenarios.
    /// </summary>
    /// <param name="isUpdated">Indicates whether to create updated sample properties for update scenarios.</param>
    /// <returns>A populated BaseTableProperties object.</returns>
    private static BaseTableProperties CreateBaseTableProperties(bool isUpdated = false)
    {
      return new BaseTableProperties
      {
        TableJustification = isUpdated ? TableRowAlignment.Center : TableRowAlignment.Left,
        TableIndentation = isUpdated ? new TableMeasure(720) : new TableMeasure(360),
        //DefaultTableCellMargin = new DefaultTableCellMargin
        //{
        //  TopMargin = new TableMeasure(120),
        //  LeftMargin = new TableMeasure(isUpdated ? 180 : 120),
        //  StartMargin = new TableMeasure(isUpdated ? 180 : 120),
        //  BottomMargin = new TableMeasure(120),
        //  RightMargin = new TableMeasure(isUpdated ? 180 : 120),
        //  EndMargin = new TableMeasure(isUpdated ? 180 : 120)
        //},
        TableCellSpacing = isUpdated ? new TableMeasure(80) : new TableMeasure(40),
        TableBorders = new TableBorders
        {
          TopBorder = new Border<DXW.TopBorder> { Type = BorderType.Single, Color = "000000", Width = 4, Space = "2mm" },
          LeftBorder = new Border<DXW.LeftBorder> { Type = BorderType.Dashed, Color = "00AA00", Width = 3, Space = "2mm" },
          StartBorder = new Border<DXW.StartBorder> { Type = BorderType.Dashed, Color = "00AA00", Width = 3, Space = "2mm" },
          BottomBorder = new Border<DXW.BottomBorder> { Type = BorderType.Double, Color = "0000AA", Width = 4, Space = "2mm" },
          RightBorder = new Border<DXW.RightBorder> { Type = BorderType.DotDash, Color = "AA0000", Width = 3, Space = "2mm" },
          EndBorder = new Border<DXW.EndBorder> { Type = BorderType.DotDash, Color = "AA0000", Width = 3, Space = "2mm" },
          InsideHorizontalBorder = new Border<DXW.InsideHorizontalBorder> { Type = BorderType.Single, Color = "777777", Width = 2, Space = "1mm" },
          InsideVerticalBorder = new Border<DXW.InsideVerticalBorder> { Type = BorderType.Single, Color = "777777", Width = 2, Space = "1mm" }
        },
        Shading = new Shading
        {
          Pattern = isUpdated ? ShadingPattern.Percent20 : ShadingPattern.Percent10,
          ForegroundColor = isUpdated ? "333333" : "666666",
          BackgroundColor = isUpdated ? "DDDDDD" : "F2F2F2"
        }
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
  }
}
