using DocumentFormat.OpenXml.Packaging;
using DMW = DocumentModel.Wordprocessing;
using DXW = DocumentFormat.OpenXml.Wordprocessing;

namespace DocumentModel.OpenXmlBridge;

/// <summary>
/// Reads Open XML word processing documents and produces corresponding <see cref="DocumentModel.Wordprocessing.Document"/> model instances.
/// </summary>
public sealed class OpenXmlReader
{
  /// <summary>
  /// Initializes a new instance of the <see cref="OpenXmlReader"/> class.
  /// </summary>
  /// <param name="options">Reader options used when explicit options are not supplied to read methods.</param>
  public OpenXmlReader(OpenXmlReaderOptions? options = null)
  {
    Options = options ?? new OpenXmlReaderOptions();
  }

  /// <summary>
  /// Gets default options used by this reader instance.
  /// </summary>
  public OpenXmlReaderOptions Options { get; }

  /// <summary>
  /// Gets diagnostics collected during the last read operation.
  /// </summary>
  public OpenXmlReaderDiagnostics Diagnostics { get; private set; } = new();

  /// <summary>
  /// Opens and reads a Wordprocessing document from a file path using instance default options.
  /// </summary>
  /// <param name="filePath">Path to the source .docx file.</param>
  /// <returns>A populated <see cref="DocumentModel.Wordprocessing.Document"/> instance.</returns>
  public DocumentModel.Wordprocessing.Document Read(string filePath)
  {
    if (string.IsNullOrWhiteSpace(filePath))
      throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

    return Read(filePath, Options);
  }

  /// <summary>
  /// Opens and reads a Wordprocessing document from a file path using explicit options.
  /// </summary>
  /// <remarks>
  /// The returned model remains attached to the opened package. Dispose the returned document instance when finished.
  /// </remarks>
  /// <param name="filePath">Path to the source .docx file.</param>
  /// <param name="options">Options controlling opening mode and diagnostics behavior.</param>
  /// <returns>A populated <see cref="DocumentModel.Wordprocessing.Document"/> instance.</returns>
  public DocumentModel.Wordprocessing.Document Read(string filePath, OpenXmlReaderOptions options)
  {
    if (string.IsNullOrWhiteSpace(filePath))
      throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

    if (options is null)
      throw new ArgumentNullException(nameof(options));

    var wordprocessingDocument = WordprocessingDocument.Open(filePath, options.Editable);
    try
    {
      return Read(wordprocessingDocument, options);
    }
    catch
    {
      wordprocessingDocument.Dispose();
      throw;
    }
  }

  /// <summary>
  /// Opens and reads a Wordprocessing document from a stream using instance default options.
  /// </summary>
  /// <param name="stream">Input stream containing the Wordprocessing package.</param>
  /// <returns>A populated <see cref="DocumentModel.Wordprocessing.Document"/> instance.</returns>
  public DocumentModel.Wordprocessing.Document Read(Stream stream)
  {
    if (stream is null)
      throw new ArgumentNullException(nameof(stream));

    return Read(stream, Options);
  }

  /// <summary>
  /// Opens and reads a Wordprocessing document from a stream using explicit options.
  /// </summary>
  /// <remarks>
  /// The returned model remains attached to the opened package. Dispose the returned document instance when finished.
  /// </remarks>
  /// <param name="stream">Input stream containing the Wordprocessing package.</param>
  /// <param name="options">Options controlling opening mode and diagnostics behavior.</param>
  /// <returns>A populated <see cref="DocumentModel.Wordprocessing.Document"/> instance.</returns>
  public DocumentModel.Wordprocessing.Document Read(Stream stream, OpenXmlReaderOptions options)
  {
    if (stream is null)
      throw new ArgumentNullException(nameof(stream));

    if (options is null)
      throw new ArgumentNullException(nameof(options));

    var wordprocessingDocument = WordprocessingDocument.Open(stream, options.Editable);
    try
    {
      return Read(wordprocessingDocument, options);
    }
    catch
    {
      wordprocessingDocument.Dispose();
      throw;
    }
  }

  /// <summary>
  /// Reads an already opened Wordprocessing document using instance default options.
  /// </summary>
  /// <param name="wordprocessingDocument">The opened package to parse.</param>
  /// <returns>A populated <see cref="DocumentModel.Wordprocessing.Document"/> instance.</returns>
  public DocumentModel.Wordprocessing.Document Read(WordprocessingDocument wordprocessingDocument)
  {
    if (wordprocessingDocument is null)
      throw new ArgumentNullException(nameof(wordprocessingDocument));

    return Read(wordprocessingDocument, Options);
  }

  /// <summary>
  /// Reads an already opened Wordprocessing document using explicit options.
  /// </summary>
  /// <remarks>
  /// This step bootstraps the root model and package context. Part-level parsing is implemented in subsequent steps.
  /// </remarks>
  /// <param name="wordprocessingDocument">The opened package to parse.</param>
  /// <param name="options">Options controlling opening mode and diagnostics behavior.</param>
  /// <returns>A populated <see cref="DocumentModel.Wordprocessing.Document"/> instance.</returns>
  public DocumentModel.Wordprocessing.Document Read(
    WordprocessingDocument wordprocessingDocument,
    OpenXmlReaderOptions options)
  {
    if (wordprocessingDocument is null)
      throw new ArgumentNullException(nameof(wordprocessingDocument));

    if (options is null)
      throw new ArgumentNullException(nameof(options));

    Diagnostics = new OpenXmlReaderDiagnostics();
    var modelDocument = new DocumentModel.Wordprocessing.Document(wordprocessingDocument);

    if (wordprocessingDocument.MainDocumentPart == null)
    {
      AddWarning(options, "MainDocumentPart is missing.", "/word/document.xml");
    }
    else if (wordprocessingDocument.MainDocumentPart.Document == null)
    {
      AddWarning(options, "Main document XML is missing.", "/word/document.xml");
    }

    ParseFontsPart(wordprocessingDocument, modelDocument, options);

    return modelDocument;
  }

  /// <summary>
  /// Parses the font table part and initializes the corresponding <see cref="DocumentModel.Wordprocessing.FontTable"/> model.
  /// </summary>
  /// <param name="wordprocessingDocument">The source package being read.</param>
  /// <param name="modelDocument">The destination model document.</param>
  /// <param name="options">Reader options controlling warning behavior.</param>
  private void ParseFontsPart(
    WordprocessingDocument wordprocessingDocument,
    DMW.Document modelDocument,
    OpenXmlReaderOptions options)
  {
    var mainDocumentPart = wordprocessingDocument.MainDocumentPart;
    if (mainDocumentPart == null)
      return;

    var fontTablePart = mainDocumentPart.FontTablePart;
    if (fontTablePart == null)
    {
      AddWarning(options, "FontTablePart is missing.", "/word/fontTable.xml");
      return;
    }

    var openXmlFonts = fontTablePart.Fonts;
    if (openXmlFonts == null)
    {
      AddWarning(options, "Fonts root element is missing in FontTablePart.", "/word/fontTable.xml", "Fonts");
      return;
    }

    try
    {
      var parsedFontTable = ParseFontTablePart(wordprocessingDocument, openXmlFonts, options);
      modelDocument.FontTable = parsedFontTable;
    }
    catch (Exception exception)
    {
      AddWarning(options, "Failed to parse font table part.", "/word/fontTable.xml", "Fonts", exception);
    }
  }

  /// <summary>
  /// Parses an Open XML <c>w:fonts</c> root into a <see cref="DMW.FontTable"/> model.
  /// </summary>
  /// <param name="wordprocessingDocument">The source package being read.</param>
  /// <param name="openXmlFonts">The Open XML fonts root element.</param>
  /// <param name="options">Reader options controlling warning behavior.</param>
  /// <returns>A populated <see cref="DMW.FontTable"/> instance.</returns>
  private DMW.FontTable ParseFontTablePart(
    WordprocessingDocument wordprocessingDocument,
    DXW.Fonts openXmlFonts,
    OpenXmlReaderOptions options)
  {
    var fontTable = new DMW.FontTable();

    foreach (var openXmlFont in openXmlFonts.Elements<DXW.Font>())
    {
      var parsedFont = ParseFont(wordprocessingDocument, openXmlFont, options);
      if (parsedFont != null)
        fontTable.Add(parsedFont);
    }

    return fontTable;
  }

  /// <summary>
  /// Parses a single Open XML <c>w:font</c> element into a <see cref="DMW.Font"/> model.
  /// </summary>
  /// <param name="wordprocessingDocument">The source package being read.</param>
  /// <param name="openXmlFont">The Open XML font element to parse.</param>
  /// <param name="options">Reader options controlling warning behavior.</param>
  /// <returns>A parsed <see cref="DMW.Font"/> model instance, or null if parsing fails.</returns>
  private DMW.Font? ParseFont(
    WordprocessingDocument wordprocessingDocument,
    DXW.Font openXmlFont,
    OpenXmlReaderOptions options)
  {
    try
    {
      var font = new DMW.Font();
      font.Attach(wordprocessingDocument);
      font.LoadData(openXmlFont, "OpenXmlBridge.Fonts");
      return font;
    }
    catch (Exception exception)
    {
      var fontName = openXmlFont.Name?.Value;
      var detail = string.IsNullOrWhiteSpace(fontName) ? "Unknown" : fontName;
      AddWarning(options, $"Failed to parse font '{detail}'.", "/word/fontTable.xml", "Font", exception);
      return null;
    }
  }

  private void AddWarning(
    OpenXmlReaderOptions options,
    string message,
    string? partName = null,
    string? elementName = null,
    Exception? exception = null)
  {
    if (!options.CollectWarnings)
      return;

    Diagnostics.AddWarning(message, partName, elementName, exception);
  }
}
