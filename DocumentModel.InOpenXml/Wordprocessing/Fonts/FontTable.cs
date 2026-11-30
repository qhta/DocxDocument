namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the root element of the font table in a WordprocessingML document.
/// This class provides access to and management of <see cref="Font"/> objects, enabling advanced organization, referencing, and configuration of fonts used throughout the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Font</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Fonts))]
[DataContract]
[XmlRoot("FontTable")]
[ChildOf(typeof(DMD.GraphicData))]
[DirectAccess(false)]
public  sealed partial class FontTable : ModelElementCollection<Font, DXW.Fonts, DXW.Font>, IWordprocessingDocumentAware
{
  /// <summary>
  /// Default constructor.
  /// </summary>
  public FontTable()
  {
  }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name="document">The document to attach to.</param>
  public FontTable(Wordprocessing.Document document): base(document, document.WordprocessingDocument?.GetFontTable())
  {
    WordprocessingDocument = document.WordprocessingDocument;
  }

}
