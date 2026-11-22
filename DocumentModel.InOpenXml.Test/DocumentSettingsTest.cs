namespace DocumentModel.InOpenXml.Test
{
  /// <summary>
  /// Provides comprehensive serialization tests for <see cref="DocumentSettings"/>.
  /// </summary>
  public class DocumentSettingsTest : _AbstractModelTestClass<DocumentSettings>
  {

    /// <summary>
    /// Creates a new instance of <see cref="DocumentSettings"/> populated with sample test data.
    /// </summary>
    /// <returns>A <see cref="DocumentSettings"/> instance with sample data.</returns>
    protected override DocumentSettings CreateSampleData()
    {
      var result = new DocumentSettings();
      TestHelper.PopulateTestData(result);
      return result;
    }

    /// <inheritdoc />
    protected override bool TestEdgeCases(bool verbose)
    {
      return base.TestEdgeCases(verbose) && TestCopyMappingFlags() && TestAutoCaptionsRoundTrip();
    }

    private static bool TestCopyMappingFlags()
    {
      var source = new CopyMappingSample { General = "source", OpenOnly = "source", Normal = "source" };
      var destination = new CopyMappingSample { General = "destination" };
      destination.CopyFrom(source);
      if (destination.General != "destination" || destination.OpenOnly != "source" || destination.Normal != "source")
      {
        Console.WriteLine("Copy did not respect the distinct mapping attributes.");
        return false;
      }
      return true;
    }

    private sealed class CopyMappingSample : DM.ModelElement
    {
      [System.ComponentModel.DataAnnotations.Schema.NotMapped]
      public string? General { get; set; }

      [DM.OpenXmlNotMapped]
      public string? OpenOnly { get; set; }

      public string? Normal { get; set; }
    }

    private static bool TestAutoCaptionsRoundTrip()
    {
      (string? Name, string? Caption)[] expected = Enumerable.Range(1, 4)
        .Select(i => (Name: (string?)$"Sample Name {i}", Caption: (string?)$"Sample Caption {i}"))
        .ToArray();
      var autoCaptions = new AutoCaptions();
      foreach (var item in expected)
        autoCaptions.Add(new AutoCaption { Name = item.Name, Caption = item.Caption });

      var copy = new AutoCaptions();
      copy.CopyFrom((DM.ModelElement)autoCaptions);
      if (!expected.SequenceEqual(copy.Select(item => (item.Name, item.Caption))))
      {
        Console.WriteLine("AutoCaptions copy did not preserve the items in order.");
        return false;
      }

      var path = Path.Combine(Path.GetTempPath(), $"DocumentSettings-{Guid.NewGuid():N}.docx");
      try
      {
        using (var document = Document.Open(path, FileMode.CreateNew))
          document.DocumentSettings = new DocumentSettings { Captions = new Captions { AutoCaptions = autoCaptions } };

        using (var document = Document.Open(path))
        {
          var settings = document.WordprocessingDocument!.GetDocumentSettings()!;
          var openXmlItems = settings.GetFirstChild<DXW.Captions>()?
            .GetFirstChild<DXW.AutoCaptions>()?.Elements<DXW.AutoCaption>()
            .Select(item => (Name: item.Name?.Value, Caption: item.Caption?.Value)).ToArray();
          if (openXmlItems == null || !expected.SequenceEqual(openXmlItems))
          {
            Console.WriteLine("Stored Open XML auto captions did not match the model.");
            return false;
          }

          var loadedSettings = document.DocumentSettings;
          loadedSettings.LoadBackstageData("AutoCaptions regression");
          var loadedItems = loadedSettings.Captions?.AutoCaptions?
            .Select(item => (item.Name, item.Caption)).ToArray();
          if (loadedItems == null || !expected.SequenceEqual(loadedItems))
          {
            Console.WriteLine("Reloaded auto captions did not match the model.");
            return false;
          }
        }
      }
      finally
      {
        if (File.Exists(path))
          File.Delete(path);
      }

      Console.WriteLine("AutoCaptions copy and Open XML round-trip passed.");
      return true;
    }

    /// <summary>
    /// Updates the provided <see cref="DocumentSettings"/> instance with new test data and adds a compatibility setting.
    /// </summary>
    /// <param name="document">The document in which to update the settings.</param>
    /// <param name="data">The document settings to update.</param>
    /// <returns>The updated document settings.</returns>
    protected override DocumentSettings UpdateDataInDocument(Document document, DocumentSettings data)
    {
      TestHelper.UpdateTestData(data);
      data.Add(new CompatibilitySetting { Name = "CompatibilityMode", Val = "value" });
      return data;
    }

    /// <summary>
    /// Retrieves the XML representation of the document settings from the specified WordprocessingML document.
    /// </summary>
    /// <remarks>The returned XML represents the settings part of the WordprocessingML document, which may
    /// include configuration such as compatibility options, protection settings, and other document-level properties.
    /// Ensure that the document contains a settings part; otherwise, a NullReferenceException may occur.</remarks>
    /// <param name="document">The document from which to extract the settings as Open XML. Must contain a valid WordprocessingDocument with
    /// settings part present.</param>
    /// <returns>A string containing the outer XML of the document settings part.</returns>
    protected override string GetOpenXmlFromDocument(Document document)
    {
      return document.WordprocessingDocument!.GetDocumentSettings()!.OuterXml;
    }
  }
}