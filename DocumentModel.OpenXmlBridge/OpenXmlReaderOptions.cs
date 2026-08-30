namespace DocumentModel.OpenXmlBridge;

/// <summary>
/// Options that control how <see cref="OpenXmlReader"/> opens and processes Wordprocessing documents.
/// </summary>
public sealed class OpenXmlReaderOptions
{
  /// <summary>
  /// Gets or sets a value indicating whether documents should be opened in editable mode.
  /// </summary>
  public bool Editable { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether non-fatal parsing warnings should be collected.
  /// </summary>
  public bool CollectWarnings { get; set; } = true;
}
