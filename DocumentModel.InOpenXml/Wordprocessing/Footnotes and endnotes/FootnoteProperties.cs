namespace DocumentModel.Wordprocessing;

/// <summary>
///   Represents the properties of a footnote in a WordprocessingML document.
///   This class extends <see cref = "SectionPropertiesContent"/> and provides properties for footnote placement, numbering format, starting value, and numbering restart location, enabling advanced configuration and management of footnote behavior and formatting within document sections.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.NumberingFormat</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.FootnoteProperties))]
[DataContract]
[XmlRoot("FootnoteProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(PreviousSectionProperties))]
[ChildOf(typeof(SectionProperties))]
public partial class FootnoteProperties: ModelElement<DXW.FootnoteProperties>, ISectionPropertiesContent
{
  /// <summary>
  ///   Placement of the footnote, specifying where the footnote appears (e.g., bottom of page, end of document).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteProperties.FootnotePosition))]
  public FootnotePosition? FootnotePosition
  {
    get => GetProperty<FootnotePosition>(ref _FootnotePosition, GetBackstageObject()?.FootnotePosition);
    set => SetProperty(ref _FootnotePosition, value);
  }
  private FootnotePosition? _FootnotePosition;

  /// <summary>
  ///   Numbering format for the footnote, specifying the style of numbering (e.g., Arabic, Roman, letters).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteProperties.NumberingFormat))]
  public NumberingFormat? NumberingFormat
  {
    get => GetProperty<NumberingFormat>(ref _NumberingFormat, GetBackstageObject()?.NumberingFormat);
    set => SetProperty(ref _NumberingFormat, value);
  }
  private NumberingFormat? _NumberingFormat;

  /// <summary>
  ///   Starting value for footnote and endnote numbering, specifying the initial number used for the first note.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteProperties.NumberingStart))]
  public UInt16? NumberingStart
  {
    get => GetProperty<UInt16>(ref _NumberingStart, GetBackstageObject()?.NumberingStart);
    set => SetProperty(ref _NumberingStart, value);
  }
  private UInt16? _NumberingStart;

  /// <summary>
  ///   Location where footnote and endnote numbering restarts (e.g., each section, each page, continuous).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.FootnoteProperties.NumberingRestart))]
  public RestartNumber? NumberingRestart
  {
    get => GetProperty<RestartNumber>(ref _NumberingRestart, GetBackstageObject()?.NumberingRestart);
    set => SetProperty(ref _NumberingRestart, value);
  }
  private RestartNumber? _NumberingRestart;
}
