namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for BaseRunProperties.
/// </summary>
public class BaseRunPropertiesTest : _AbstractModelTestClass<BaseRunProperties>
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
  /// Creates sample data for testing BaseRunProperties.
  /// </summary>
  /// <returns></returns>
  protected override BaseRunProperties CreateSampleData()
  {
    return CreateSampleRunProperties(false);
  }

  /// <summary>
  /// This method is used also in StyleDocDefaultsRunPropertiesTest.
  /// </summary>
  /// <param name="isUpdated">Indicates whether to create updated sample properties for update scenarios.</param>
  /// <returns>A populated BaseRUnProperties object.</returns>
  internal static BaseRunProperties CreateSampleRunProperties(bool isUpdated = false)
  {
    return new BaseRunProperties
    {
      RunFonts = new RunFonts
      {
        Ascii = "Times New Roman",
        HighAnsi = "Times New Roman",
        ComplexScript = "Arial",
        EastAsia = "Arial"
      },
      Bold = true,
      BoldCS = true,
      Italic = true,
      ItalicCS = false,
      FontSize = isUpdated ? 28 : 24,
      FontSizeCS = isUpdated ? new HalfPoints("12 pt") : "10 pt",
      AllCaps = isUpdated ? false : true,
      SmallCaps = true,
      Strike = true,
      DoubleStrike = isUpdated ? true : null,
      Color = isUpdated ? new DMW.WordColor("00AA00") : new DMW.WordColor { Value = "000000", ThemeColor = DMD.SchemeColors.Text1 },
      Underline = new Underline { Type = UnderlineType.Wave, Color = "FF0000" },
      Spacing = isUpdated ? new Twips(30) : new Twips(20),
      CharacterScale = isUpdated ? new BytePercent(115) : new BytePercent(110),
      NoProof = true,
      Kern = isUpdated ? new HalfPoints("10 pt") : new HalfPoints("12 pt"),
      Languages = isUpdated ? "en-US" : new Languages("fr-FR", "ar-SA", "ja-JP"),
      Border = new DMW.Border<DXW.Border>
      {
        Type = isUpdated ? null : BorderType.Dashed,
        ArtStyle = isUpdated ? "Apples" : null,
        Color = "0000FF",
        Width = "0.5pt",
        Space = "0.25pt",
        Shadow = true,
        Frame = false,
      },
      TextEffect = isUpdated ? TextEffect.BlinkBackground : TextEffect.None,
      FitText = new FitText { Id = 50, Width = "0.5in" },
      Emphasis = isUpdated ? EmphasisMark.Circle : EmphasisMark.None,
      EastAsianLayout = new EastAsianLayout
      {
        Id = 1,
        Combine = true,
        CombineBrackets = CombineBracket.Square,
        Vertical = true,
        VerticalCompress = false
      },
      Hidden = true,
      HiddenAlways = true,
      HiddenInWeb = true,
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