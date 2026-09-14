namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the properties of an endnote in a WordprocessingML document.
/// This class extends <see cref = "SectionPropertiesContent"/> and provides properties for endnote placement, numbering format, starting value, and numbering restart location, enabling advanced configuration and management of endnote behavior and formatting within document sections.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.NumberingFormat</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.EndnoteProperties))]
[DataContract]
[XmlRoot("EndnoteProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(PreviousSectionProperties))]
[ChildOf(typeof(SectionProperties))]
public partial class EndnoteProperties: ModelElement<DXW.EndnoteProperties>, ISectionPropertiesContent
{
  /// <summary>
  /// Placement of the endnote, specifying where the endnote appears (e.g., end of section, end of document).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteProperties.EndnotePosition))]
  public EndnotePosition? EndnotePosition
  {
    get => GetProperty<EndnotePosition>(ref _EndnotePosition, GetBackstageObject()?.EndnotePosition);
    set => SetProperty(ref _EndnotePosition, value);
  }
  private EndnotePosition? _EndnotePosition;

  /// <summary>
  /// Numbering format for the endnote, specifying the style of numbering (e.g., Arabic, Roman, letters).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteProperties.NumberingFormat))]
  public NumberingFormat? NumberingFormat
  {
    get => GetProperty<NumberingFormat>(ref _NumberingFormat, GetBackstageObject()?.NumberingFormat);
    set => SetProperty(ref _NumberingFormat, value);
  }
  private NumberingFormat? _NumberingFormat;

  /// <summary>
  /// Starting value for footnote and endnote numbering, specifying the initial number used for the first note.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteProperties.NumberingStart))]
  public UInt16? NumberingStart
  {
    get => GetProperty<UInt16>(ref _NumberingStart, GetBackstageObject()?.NumberingStart);
    set => SetProperty(ref _NumberingStart, value);
  }
  private UInt16? _NumberingStart;

  /// <summary>
  /// Location where footnote and endnote numbering restarts (e.g., each section, each page, continuous).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.EndnoteProperties.NumberingRestart))]
  public RestartNumber? NumberingRestart
  {
    get => GetProperty<RestartNumber>(ref _NumberingRestart, GetBackstageObject()?.NumberingRestart);
    set => SetProperty(ref _NumberingRestart, value);
  }
  private RestartNumber? _NumberingRestart;
}
