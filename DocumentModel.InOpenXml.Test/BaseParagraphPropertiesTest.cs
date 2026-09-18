namespace DocumentModel.InOpenXml.Test
{
  /// <summary>
  /// Comprehensive test for BaseParagraphProperties.
  /// </summary>
  public class BaseParagraphPropertiesTest : _AbstractModelTestClass<BaseParagraphProperties>
  {

    /// <summary>
    /// Run all BaseParagraphProperties tests.
    /// </summary>
    /// <returns>True if all tests pass; otherwise, false.</returns>
    public override bool Run(bool verbose)
    {
      return base.Run(WhichTest.JsonSerialization | WhichTest.XmlSerialization | WhichTest.EdgeCases, verbose);
    }

    /// <summary>
    /// Creates a sample Styles object with BaseParagraphProperties.
    /// </summary>
    /// <returns>A populated Styles object.</returns>
    protected override BaseParagraphProperties CreateSampleData()
    {
      return CreateSampleParagraphProperties(false);
    }


    /// <summary>
    /// This method is used also in StyleDocDefaultsParagraphPropertiesTest.
    /// </summary>
    /// <param name="isUpdated">Indicates whether to create updated sample properties for update scenarios.</param>
    /// <returns>A populated BaseParagraphProperties object.</returns>
    internal static BaseParagraphProperties CreateSampleParagraphProperties(bool isUpdated = false)
    {
      return new BaseParagraphProperties
      {
        KeepNext = isUpdated,
        KeepLines = true,
        PageBreakBefore = true,
        WidowControl = true,
        SuppressLineNumbers = true,
        SuppressAutoHyphens = true,
        Kinsoku = true,
        WordWrap = true,
        OverflowPunctuation = true,
        TopLinePunctuation = true,
        AutoSpaceDE = true,
        AutoSpaceDN = true,
        BiDi = true,
        AdjustRightIndent = true,
        SnapToGrid = true,
        SpacingByContext = true,
        MirrorIndents = true,
        SuppressOverlap = true,
        Justification = isUpdated ? Justification.Center : Justification.Start,
        TextDirection = isUpdated ? TextDirection.TopToBottom : TextDirection.LeftToRight,
        VerticalTextAlignment = isUpdated ? VerticalTextAlignment.Center : VerticalTextAlignment.Top,
        TextBoxTightWrap = TextBoxTightWrap.AllLines,
        OutlineLevel = isUpdated ? OutlineLevel.Level2 : OutlineLevel.Level1,
        StartIndent = new ParagraphIndent{ Distance = isUpdated ? new Twips(720) : new Twips(480), Chars = isUpdated ? 360 : 240 },
        EndIndent = new ParagraphIndent{ Distance = isUpdated ? new Twips(720) : new Twips(480), Chars = isUpdated ? 360 : 240 },
        HangingIndent = new ParagraphIndent{ Distance = isUpdated ? new Twips(720) : new Twips(480), Chars = isUpdated ? 360 : 240 },
        FirstLineIndent = new ParagraphIndent{ Distance = isUpdated ? new Twips(720) : new Twips(480), Chars = isUpdated ? 360 : 240 },
        SpacingBefore = new ParagraphSpacing { Distance = isUpdated ? "200" : "100" },
        SpacingAfter = new ParagraphSpacing { Lines = isUpdated ? 150 : 100, AutoSpacing = isUpdated },
        SpacingInterline = new Interline { Distance = isUpdated ? "360" : "240", Rule = LineSpacingRule.AtLeast },
        Borders = new ParagraphBorders
        {
          TopBorder = new Border<DXW.TopBorder> { Type = BorderType.Single, /* Color = "FF0000", Width = 4, Space = "2mm"*/ },
          LeftBorder = new Border<DXW.LeftBorder> { Type = BorderType.Dashed, Color = "00FF00", Width = 2, Space = "2mm" },
          BottomBorder = new Border<DXW.BottomBorder> { Type = BorderType.DotDash, Color = "0000FF", Width = 3, Space = "2mm" },
          RightBorder = new Border<DXW.RightBorder> { Type = BorderType.Double, Color = "FFFF00", Width = 5, Space = "2mm" }
        },
        Shading = new Shading { Pattern = ShadingPattern.Percent10, ForegroundColor = "CCCCCC", BackgroundColor = "333333", },
        Tabs = new Tabs(
        [
          new TabStop { Type = TabStopType.Center, Position = 720, Leader = TabStopLeader.Dot }
        ]),
        NumberingProperties = new NumberingProperties
        {
          NumberingId = 1,
          NumberingLevelReference = 0,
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
