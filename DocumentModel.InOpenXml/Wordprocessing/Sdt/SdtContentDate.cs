namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the configuration for a date picker content control in a structured document tag (SDT) in a Wordprocessing document.
/// This class provides properties for the last known date, display format, language ID, XML data storage format, and calendar type, enabling advanced customization and management of date input and display in SDTs.
/// </summary>
[OpenXmlType(typeof(DXW.SdtContentDate))]
[DataContract]
[XmlRoot("SdtContentDate", Namespace = "DocumentModel.Wordprocessing")]
public partial class SdtContentDate: ModelElement<DXW.SdtContentDate>
{
  /// <summary>
  /// Last known date in XML Schema DateTime format, specifying the most recently selected or stored date value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDate.FullDate))]
  public DateTime? FullDate
  {
    get => GetValueProperty<DateTime>(ref _FullDate, GetBackstageElement()?.FullDate);
    set => UpdateField(ref _FullDate, value);
  }

  private DateTime? _FullDate;

  /// <summary>
  /// Date display mask, specifying the format string used to display the date in the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDate.DateFormat))]
  public string? DateFormat
  {
    get => GetStringProperty(ref _DateFormat, GetBackstageElement()?.DateFormat);
    set => UpdateStringField(ref _DateFormat, value);
  }

  private string? _DateFormat;

  /// <summary>
  /// Date picker language ID, specifying the locale for date formatting and calendar display.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDate.LanguageId))]
  public string? LanguageId
  {
    get => GetStringProperty(ref _LanguageId, GetBackstageElement()?.LanguageId);
    set => UpdateStringField(ref _LanguageId, value);
  }

  private string? _LanguageId;

  /// <summary>
  /// Custom XML data date storage format, specifying how the date is stored in the underlying XML data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDate.SdtDateMappingType))]
  public DateFormat? SdtDateMappingType
  {
    get => GetValueProperty<DateFormat>(ref _SdtDateMappingType, GetBackstageElement()?.SdtDateMappingType);
    set => UpdateField(ref _SdtDateMappingType, value);
  }

  private DateFormat? _SdtDateMappingType;

  /// <summary>
  /// Date picker calendar type, specifying the calendar system used for date selection (e.g., Gregorian, Hijri).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentDate.Calendar))]
  public Calendar? Calendar
  {
    get => GetValueProperty<Calendar>(ref _Calendar, GetBackstageElement()?.Calendar);
    set => UpdateField(ref _Calendar, value);
  }

  private Calendar? _Calendar;
}