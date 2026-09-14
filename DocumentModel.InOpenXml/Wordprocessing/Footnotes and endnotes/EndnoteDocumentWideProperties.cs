namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents document-wide properties for endnotes in a WordprocessingML document.
/// This class provides properties for endnote placement, numbering format, starting value, restart location, and special endnote references, enabling advanced configuration and management of endnote behavior and formatting across the entire document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.EndnoteSeparators</description></item>
/// <item><description>DocumentModel.Wordprocessing.EndnoteSpecialReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.NumberingFormat</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.EndnoteDocumentWideProperties))]
[DataContract]
[XmlRoot("EndnoteDocumentWideProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
public partial class EndnoteDocumentWideProperties: ModelElement<DXW.EndnoteDocumentWideProperties>
{
  /// <summary>
  /// Placement of endnotes in the document, specifying where endnotes appear (e.g., end of section, end of document).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteDocumentWideProperties.EndnotePosition))]
  public EndnotePosition? EndnotePosition
  {
    get => GetProperty<EndnotePosition>(ref _EndnotePosition, GetBackstageObject()?.EndnotePosition);
    set => SetProperty(ref _EndnotePosition, value);
  }
  private EndnotePosition? _EndnotePosition;

  /// <summary>
  /// Numbering format for endnotes, specifying the style of numbering (e.g., Arabic, Roman, letters).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteDocumentWideProperties.NumberingFormat))]
  public NumberingFormat? NumberingFormat
  {
    get => GetProperty<NumberingFormat>(ref _NumberingFormat, GetBackstageObject()?.NumberingFormat);
    set => SetProperty(ref _NumberingFormat, value);
  }
  private NumberingFormat? _NumberingFormat;

  /// <summary>
  /// Starting value for endnote numbering, specifying the initial number used for the first endnote.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteDocumentWideProperties.NumberingStart))]
  public UInt16? NumberingStart
  {
    get => GetProperty<UInt16>(ref _NumberingStart, GetBackstageObject()?.NumberingStart);
    set => SetProperty(ref _NumberingStart, value);
  }
  private UInt16? _NumberingStart;

  /// <summary>
  /// Location where endnote numbering restarts (e.g., each section, each page, continuous).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteDocumentWideProperties.NumberingRestart))]
  public RestartNumber? NumberingRestart
  {
    get => GetProperty<RestartNumber>(ref _NumberingRestart, GetBackstageObject()?.NumberingRestart);
    set => SetProperty(ref _NumberingRestart, value);
  }
  private RestartNumber? _NumberingRestart;

  /// <summary>
  /// Special references for endnotes, such as separators and continuation notices.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXW.EndnoteSpecialReference))]
  public EndnoteSeparators EndnoteSeparators
  {
    get => _EndnoteSeparators ??= new EndnoteSeparators(this);
    set => SetProperty(ref _EndnoteSeparators, value);
  }
  private EndnoteSeparators? _EndnoteSeparators;
}
