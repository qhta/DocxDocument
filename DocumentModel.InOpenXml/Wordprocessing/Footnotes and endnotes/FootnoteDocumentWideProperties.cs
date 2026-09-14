namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents document-wide properties for footnotes in a WordprocessingML document.
/// This class provides properties for footnote placement, numbering format, starting value, restart location, and special footnote references, enabling advanced configuration and management of footnote behavior and formatting across the entire document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.FootnoteSeparators</description></item>
/// <item><description>DocumentModel.Wordprocessing.FootnoteSpecialReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.NumberingFormat</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.FootnoteDocumentWideProperties))]
[DataContract]
[XmlRoot("FootnoteDocumentWideProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
public partial class FootnoteDocumentWideProperties: ModelElement<DXW.FootnoteDocumentWideProperties>
{
  /// <summary>
  /// Placement of footnotes in the document, specifying where footnotes appear (e.g., bottom of page, end of document).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteDocumentWideProperties.FootnotePosition))]
  public FootnotePosition? FootnotePosition
  {
    get => GetProperty<FootnotePosition>(ref _FootnotePosition, GetBackstageObject()?.FootnotePosition);
    set => SetProperty(ref _FootnotePosition, value);
  }
  private FootnotePosition? _FootnotePosition;

  /// <summary>
  /// Numbering format for footnotes, specifying the style of numbering (e.g., Arabic, Roman, letters).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteDocumentWideProperties.NumberingFormat))]
  public NumberingFormat? NumberingFormat
  {
    get => GetProperty<NumberingFormat>(ref _NumberingFormat, GetBackstageObject()?.NumberingFormat);
    set => SetProperty(ref _NumberingFormat, value);
  }
  private NumberingFormat? _NumberingFormat;

  /// <summary>
  /// Starting value for footnote numbering, specifying the initial number used for the first footnote.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteDocumentWideProperties.NumberingStart))]
  public UInt16? NumberingStart
  {
    get => GetProperty<UInt16>(ref _NumberingStart, GetBackstageObject()?.NumberingStart);
    set => SetProperty(ref _NumberingStart, value);
  }
  private UInt16? _NumberingStart;

  /// <summary>
  /// Location where footnote numbering restarts (e.g., each section, each page, continuous).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteDocumentWideProperties.NumberingRestart))]
  public RestartNumber? NumberingRestart
  {
    get => GetProperty<RestartNumber>(ref _NumberingRestart, GetBackstageObject()?.NumberingRestart);
    set => SetProperty(ref _NumberingRestart, value);
  }
  private RestartNumber? _NumberingRestart;

  /// <summary>
  /// Special references for footnotes, such as separators and continuation notices.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXW.FootnoteSpecialReference))]
  public FootnoteSeparators FootnoteSeparators
  {
    get => _FootnoteSeparators ??= new FootnoteSeparators(this);
    set => SetProperty(ref _FootnoteSeparators, value);
  }
  private FootnoteSeparators? _FootnoteSeparators;
}
