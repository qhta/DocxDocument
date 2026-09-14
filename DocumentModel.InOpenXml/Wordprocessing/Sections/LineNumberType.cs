namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents line numbering settings for a section in a Wordprocessing document.
/// This class provides properties for line number increments, starting value, distance between text and line numbers, and restart settings, enabling advanced configuration of line numbering behavior and appearance.
/// </summary>
[OpenXmlType(typeof(DXW.LineNumberType))]
[DataContract]
[XmlRoot("LineNumberType", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(PreviousSectionProperties))]
[ChildOf(typeof(SectionProperties))]
public partial class LineNumberType: ModelElement<DXW.LineNumberType>, ISectionPropertiesContent
{
  /// <summary>
  /// Distance number increments to display, specifying the interval between displayed line numbers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LineNumberType.CountBy))]
  public Int16? CountBy
  {
    get => GetProperty<Int16>(ref _CountBy, GetBackstageObject()?.CountBy);
    set => SetProperty(ref _CountBy, value);
  }
  private Int16? _CountBy;

  /// <summary>
  /// Distance numbering starting value, specifying the initial line number for the section.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LineNumberType.Start))]
  public Int16? Start
  {
    get => GetProperty<Int16>(ref _Start, GetBackstageObject()?.Start);
    set => SetProperty(ref _Start, value);
  }
  private Int16? _Start;

  /// <summary>
  /// Distance between text and line numbering, specifying the spacing for line number placement.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LineNumberType.Distance))]
  public string? Distance
  {
    get => GetProperty(ref _Distance, GetBackstageObject()?.Distance);
    set => SetProperty(ref _Distance, value);
  }
  private string? _Distance;

  /// <summary>
  /// Distance numbering restart setting, specifying when line numbering should restart (e.g., each page or section).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.LineNumberType.Restart))]
  public LineNumberRestart? Restart
  {
    get => GetProperty<LineNumberRestart>(ref _Restart, GetBackstageObject()?.Restart);
    set => SetProperty(ref _Restart, value);
  }
  private LineNumberRestart? _Restart;
}