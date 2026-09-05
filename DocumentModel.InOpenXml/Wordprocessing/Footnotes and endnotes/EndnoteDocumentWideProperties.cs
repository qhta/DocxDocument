namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents document-wide properties for endnotes in a WordprocessingML document.
/// This class provides properties for endnote placement, numbering format, starting value, restart location, and special endnote references, enabling advanced configuration and management of endnote behavior and formatting across the entire document.
/// </summary>
[OpenXmlType(typeof(DXW.EndnoteDocumentWideProperties))]
[DataContract]
[XmlRoot("EndnoteDocumentWideProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class EndnoteDocumentWideProperties: ModelElement<DXW.EndnoteDocumentWideProperties>
{
  /// <summary>
  /// Placement of endnotes in the document, specifying where endnotes appear (e.g., end of section, end of document).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteDocumentWideProperties.EndnotePosition))]
  public EndnotePosition? EndnotePosition
  {
    get => GetValueProperty<EndnotePosition>(ref _EndnotePosition, GetBackstageElement()?.EndnotePosition);
    set => UpdateField(ref _EndnotePosition, value);
  }

  private EndnotePosition? _EndnotePosition;

  /// <summary>
  /// Numbering format for endnotes, specifying the style of numbering (e.g., Arabic, Roman, letters).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteDocumentWideProperties.NumberingFormat))]
  public NumberingFormat? NumberingFormat
  {
    get => GetProperty<NumberingFormat>(ref _NumberingFormat, GetBackstageElement()?.NumberingFormat);
    set => UpdateField(ref _NumberingFormat, value);
  }

  private NumberingFormat? _NumberingFormat;

  /// <summary>
  /// Starting value for endnote numbering, specifying the initial number used for the first endnote.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteDocumentWideProperties.NumberingStart))]
  public UInt16? NumberingStart
  {
    get => GetValueProperty<UInt16>(ref _NumberingStart, GetBackstageElement()?.NumberingStart);
    set => UpdateField(ref _NumberingStart, value);
  }

  private UInt16? _NumberingStart;

  /// <summary>
  /// Location where endnote numbering restarts (e.g., each section, each page, continuous).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteDocumentWideProperties.NumberingRestart))]
  public RestartNumber? NumberingRestart
  {
    get => GetValueProperty<RestartNumber>(ref _NumberingRestart, GetBackstageElement()?.NumberingRestart);
    set => UpdateField(ref _NumberingRestart, value);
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
    set => UpdateField(ref _EndnoteSeparators, value);
  }

  private EndnoteSeparators? _EndnoteSeparators;
}