namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for DocumentModel.Styles.
/// </summary>
public class LatentStylesTest : _AbstractModelTestClass<Styles>
{
  /// <summary>
  /// Runs the selected latent style tests.
  /// </summary>
  public override bool Run(WhichTest whichTests, bool verbose)
  {
    if (whichTests.HasFlag(WhichTest.OtherTests) && !TestLatentStyleMapping())
      return false;
    return base.Run(whichTests, verbose);
  }

  private static bool TestLatentStyleMapping()
  {
    var model = new LatentStyle { Name = "Heading 1", StyleName = "Local name", Aliases = new List<string> { "Alias" }, PrimaryStyle = true };
    var target = new DXW.LatentStyleExceptionInfo();
    var type = typeof(LatentStyle);
    foreach (var name in new[] { nameof(LatentStyle.StyleName), nameof(LatentStyle.Aliases) })
    {
      var property = type.GetModelPropertyInfo(name)!;
      if (!property.IsOpenXmlNotMapped || DM.OpenXml.OpenXmlModelConverter.TryUpdateModelProperty(model, property, target, target.GetType()))
        throw new InvalidOperationException($"DocumentModel.Wordprocessing.LatentStyle.{name} should have [OpenXmlNotMapped] attribute.");
    }
    if (!DM.OpenXml.OpenXmlModelConverter.TryUpdateModelProperties(model, target, target.GetType(), type) ||
        target.Name?.Value != "Heading 1" || target.PrimaryStyle?.Value != true ||
        model.StyleName != "Local name" || model.Aliases?.Single() != "Alias")
      throw new InvalidOperationException("Latent style property mapping failed.");

    var loaded = new LatentStyle();
    if (!DM.OpenXml.OpenXmlModelConverter.TryLoadProperty(loaded, type.GetModelPropertyInfo(nameof(LatentStyle.Name))!, target) ||
        loaded.Name != "Heading 1" || loaded.StyleName != null || loaded.Aliases != null)
      throw new InvalidOperationException("Latent style name did not round-trip correctly.");
    return true;
  }

  /// <summary>
  /// Creates a sample Styles object with various property types.
  /// </summary>
  /// <returns>A populated Styles object.</returns>
  protected override Styles CreateSampleData()
  {
    var Styles = new Styles
    {
      LatentStyles = CreateSampleLatentStyles(),
    };
    return Styles;
  }

  /// <summary>
  /// Creates a collection of sample latent styles for use in document formatting.
  /// </summary>
  /// <remarks>This method initializes several latent styles with specific properties, such as primary
  /// status and UI priority, to facilitate consistent document styling.</remarks>
  /// <returns>A LatentStyles object containing predefined latent styles, including primary styles and annotations.</returns>
  internal static LatentStyles CreateSampleLatentStyles()
  {
    var latentStyles = new LatentStyles();
    latentStyles.Add(new LatentStyle()
    {
      Name = "Normal",
      PrimaryStyle = true
    });
    latentStyles.Add(new LatentStyle()
    {
      Name = "Heading 1",
      PrimaryStyle = true
    });
    latentStyles.Add(new LatentStyle()
    {
      Name = "Heading 6",
      SemiHidden = true,
      UnhideWhenUsed = true,
      PrimaryStyle = true
    });
    latentStyles.Add(new LatentStyle()
    {
      Name = "annotation text",
      UiPriority = 99,
    });
    latentStyles.Add(new LatentStyle()
    {
      Name = "Book title",
      UiPriority = 33,
      PrimaryStyle = true
    });

    return latentStyles;
  }

  /// <summary>
  /// Updates the specified document with the provided style data.
  /// </summary>
  /// <param name="document">The document to update with new style information.</param>
  /// <param name="data">The style data to apply to the document.</param>
  /// <returns>The updated style data after changes have been applied.</returns>
  protected override Styles UpdateDataInDocument(Document document, Styles data)
  {
    data.LatentStyles.Add(new LatentStyle()
    {
      Name = "Updated GroupStyle",
      PrimaryStyle = true
    });
    return data;
  }

  /// <summary>
  /// Retrieves the raw Open XML markup for the style definitions part of the specified WordprocessingML document.
  /// </summary>
  /// <remarks>This method assumes that the document contains a main document part and a style definitions part.
  /// If these parts are missing, a NullReferenceException may occur.</remarks>
  /// <param name="document">The document from which to extract the style definitions as Open XML. Must not be null and must contain a valid
  /// style definitions part.</param>
  /// <returns>A string containing the outer XML of the style definitions part of the document.</returns>
  protected override string GetOpenXmlFromDocument(Document document)
  {
    return document.WordprocessingDocument!.MainDocumentPart!.StyleDefinitionsPart!.Styles!.OuterXml;
  }


}