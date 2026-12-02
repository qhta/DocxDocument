namespace DocumentModel.InOpenXml.Test;

/// <summary>
/// Comprehensive test for DocumentModel.Rsids.
/// </summary>
public class RsidsTest : _AbstractModelTestClass<Rsids>
{
  /// <summary>
  /// Verifies loading and reloading revision IDs without changing the source XML.
  /// </summary>
  protected override bool TestEdgeCases(bool verbose)
  {
    if (!base.TestEdgeCases(verbose)) return false;

    var source = new DocumentFormat.OpenXml.Wordprocessing.Rsids(
      new DocumentFormat.OpenXml.Wordprocessing.RsidRoot { Val = "00000001" },
      new DocumentFormat.OpenXml.Wordprocessing.Rsid { Val = "00000002" },
      new DocumentFormat.OpenXml.Wordprocessing.Rsid { Val = "00000003" });
    var originalXml = source.OuterXml;
    var model = new Rsids { 99 };
    if (!model.LoadData(source, null) || model.IsLoading ||
        !model.Select(item => item.ToString()).SequenceEqual(new[] { "00000001", "00000002", "00000003" }) ||
        source.OuterXml != originalXml ||
        !model.LoadData(source, null) ||
        !model.Select(item => item.ToString()).SequenceEqual(new[] { "00000001", "00000002", "00000003" }) ||
        source.OuterXml != originalXml)
    {
      Console.WriteLine("Rsids loading or reloading failed, or changed the source XML.");
      return false;
    }

    var emptySource = new DocumentFormat.OpenXml.Wordprocessing.Rsids();
    if (!model.LoadData(emptySource, null) || model.IsLoading || model.Count != 0 || emptySource.HasChildren)
    {
      Console.WriteLine("Loading empty Rsids did not clear the model without changing the source.");
      return false;
    }

    model.Add(4);
    if (emptySource.RsidRoot?.Val?.Value != "00000004")
    {
      Console.WriteLine("Rsids changes after loading were not synchronized to the source.");
      return false;
    }
    return true;
  }

  /// <summary>
  /// Creates a sample Rsids object with various property types.
  /// </summary>
  /// <returns>A populated Rsids object.</returns>
  protected override Rsids CreateSampleData()
  {
    var props = new Rsids();
    for (int i = 1; i <= 10; i++)
    {
      props.Add(i);
    }
    return props;
  }

  /// <summary>
  /// Updates the data within the specified document using the provided data information.
  /// </summary>
  /// <param name="document">The document to update with new data.</param>
  /// <param name="data">The Rsids information to use when updating the document.</param>
  /// <returns>A new or updated Rsids object representing the result of the update operation.</returns>
  /// <exception cref="NotImplementedException">Always thrown, as this method is not implemented.</exception>
  protected override Rsids UpdateDataInDocument(Document document, Rsids data)
  {
    data.Add(data.Count + 1);
    return document.Rsids;
  }

  /// <summary>
  /// Get the Open XML representation of the document's Rsids data.
  /// </summary>
  /// <param name="document">The document from which to retrieve the OpenXml representation.</param>
  /// <returns>The OpenXml representation of the document's Rsids data.</returns>
  /// <exception cref="NotImplementedException">Always thrown, as this method is not implemented.</exception>
  protected override string GetOpenXmlFromDocument(Document document)
  {
    return document.WordprocessingDocument!.MainDocumentPart!.DocumentSettingsPart!.Settings!.OuterXml;
  }
}