namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for BaseParagraphProperties.
/// </summary>
public class BaseParagraphPropertiesTest : _AbstractModelTestClass<BaseParagraphProperties>
{
  
  /// <summary>
  /// Do not run StoreInOpenXml
  /// </summary>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    whichTests &= WhichTest.JsonSerialization | WhichTest.XmlSerialization | WhichTest.EdgeCases;
    return base.Run(whichTests, verbose);
  }

  /// <summary>
  /// Creates a sample Styles object with BaseParagraphProperties.
  /// </summary>
  /// <returns>A populated Styles object.</returns>
  protected override BaseParagraphProperties CreateSampleData()
  {
    return CreateSampleParagraphProperties(false);
  }

  /// <inheritdoc />
  protected override bool TestEdgeCases(bool verbose)
  {
    if (!base.TestEdgeCases(verbose))
      return false;

    var cases = new (string Text, int? Distance, int? Chars)[]
    {
      ("24pt; 240 chars", 480, 240),
      ("-1.25pt; -3 chars", -25, -3),
      ("0; 0 chars", 0, 0),
      ("24pt", 480, null),
      ("240 chars", null, 240)
    };
    foreach (var item in cases)
    {
      var parsed = ParagraphIndent.Parse(item.Text);
      if (parsed.Distance?.IntValue != item.Distance || parsed.Chars != item.Chars || parsed.ToString() != item.Text)
      {
        Console.WriteLine($"ParagraphIndent did not round-trip '{item.Text}'.");
        return false;
      }
    }

    foreach (var text in new[] { "", "24pt;", "; 240 chars", "24pt; invalid chars", "24pt; 240 chars; 1 chars", "auto; 2 chars" })
    {
      if (ParagraphIndent.TryParse(text, out _))
      {
        Console.WriteLine($"ParagraphIndent unexpectedly accepted '{text}'.");
        return false;
      }
    }

    if (new ParagraphIndent().ToString() != null)
    {
      Console.WriteLine("An empty ParagraphIndent should not have a text value.");
      return false;
    }
    Console.WriteLine("ParagraphIndent text round-trips passed.");
    return TestIndentXmlRoundTrip();
  }

  private static bool TestIndentXmlRoundTrip()
  {
    var source = new BaseParagraphProperties
    {
      StartIndent = new ParagraphIndent { Distance = new Twips(480), Chars = 240 },
      EndIndent = new ParagraphIndent { Distance = new Twips(0), Chars = 0 },
      HangingIndent = new ParagraphIndent { Distance = new Twips(-25) },
      FirstLineIndent = new ParagraphIndent { Chars = -3 }
    };
    var serializer = XmlSerializationHelper.CreateXmlSerializer(source);
    using var output = new StringWriter();
    serializer.Serialize(output, source, XmlSerializationHelper.Namespaces);
    var root = System.Xml.Linq.XDocument.Parse(output.ToString()).Root!;
    if ((string?)root.Attribute("startIndent") != "24pt; 240 chars" ||
        (string?)root.Attribute("endIndent") != "0; 0 chars" ||
        (string?)root.Attribute("hangingIndent") != "-1.25pt" ||
        (string?)root.Attribute("firstLineIndent") != "-3 chars")
    {
      Console.WriteLine("Paragraph indent XML attributes were not written as expected.");
      return false;
    }

    using var input = new StringReader(output.ToString());
    var restored = (BaseParagraphProperties?)serializer.Deserialize(input);
    if (restored?.StartIndent?.Distance?.IntValue != 480 || restored.StartIndent.Chars != 240 ||
        restored.EndIndent?.Distance?.IntValue != 0 || restored.EndIndent.Chars != 0 ||
        restored.HangingIndent?.Distance?.IntValue != -25 || restored.HangingIndent.Chars != null ||
        restored.FirstLineIndent?.Distance != null || restored.FirstLineIndent?.Chars != -3)
    {
      Console.WriteLine("Paragraph indent XML values were not restored correctly.");
      return false;
    }
    Console.WriteLine("Paragraph indent XML round-trip passed.");
    return true;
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
      NumberingProperties = new NumberingProperties
      {
        NumberingId = 1,
        NumberingLevelReference = 0,
      }
    };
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