namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents Office Data Source Object (ODSO) settings for mail merge in a WordprocessingML document.
/// This class provides properties for UDL connection strings, data source table names, file references, delimiters, source types, header row configuration, field mapping, and recipient data references, enabling advanced configuration and management of mail merge data sources.
/// </summary>
[OpenXmlType(typeof(DXW.DataSourceObject))]
[DataContract]
[XmlRoot("DataSourceObject", Namespace = "DocumentModel.Wordprocessing")]
public partial class DataSourceObject: ModelElement<DXW.DataSourceObject>
{
  /// <summary>
  /// UDL connection string used to connect to the data source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DataSourceObject.UdlConnectionString))]
  public string? UdlConnectionString
  {
    get => GetStringProperty(ref _UdlConnectionString, GetBackstageElement()?.UdlConnectionString);
    set => UpdateStringField(ref _UdlConnectionString, value);
  }

  private string? _UdlConnectionString;

  /// <summary>
  /// Name of the data source table used for the mail merge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DataSourceObject.DataSourceTableName))]
  public string? DataSourceTableName
  {
    get => GetStringProperty(ref _DataSourceTableName, GetBackstageElement()?.DataSourceTableName);
    set => UpdateStringField(ref _DataSourceTableName, value);
  }

  private string? _DataSourceTableName;

  /// <summary>
  /// File path reference to the ODSO data source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DataSourceObject.SourceReference))]
  public SourceReference? SourceReference
  {
    get => GetProperty<SourceReference>(ref _SourceReference, GetBackstageElement()?.SourceReference);
    set => UpdateField(ref _SourceReference, value);
  }

  private SourceReference? _SourceReference;

  /// <summary>
  /// Column delimiter used in the data source, specified as a Unicode value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DataSourceObject.ColumnDelimiter))]
  public UInt32? ColumnDelimiter
  {
    get => GetValueProperty<uint>(ref _ColumnDelimiter, GetBackstageElement()?.ColumnDelimiter);
    set => UpdateField(ref _ColumnDelimiter, value);
  }

  private UInt32? _ColumnDelimiter;

  /// <summary>
  /// Type of the ODSO data source (e.g., database, spreadsheet, text file).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DataSourceObject.MailMergeSource))]
  public MailMergeSource? MailMergeSource
  {
    get => GetValueProperty<MailMergeSource>(ref _MailMergeSource, GetBackstageElement()?.MailMergeSource);
    set => UpdateField(ref _MailMergeSource, value);
  }

  private MailMergeSource? _MailMergeSource;

  /// <summary>
  /// Indicates whether the first row of the data source contains column names.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DataSourceObject.FirstRowHeader))]
  public bool? FirstRowHeader
  {
    get => GetValueProperty<bool>(ref _FirstRowHeader, GetBackstageElement()?.FirstRowHeader);
    set => UpdateField(ref _FirstRowHeader, value);
  }

  private bool? _FirstRowHeader;

  /// <summary>
  /// Collection of field map data, specifying how data source fields are mapped to merge fields.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FieldMapData))]
  public FieldMapData? FieldMap
  {
    get => GetElement<FieldMapData, DXW.FieldMapData>(ref _FieldMap, GetBackstageElement());
    set => UpdateField(ref _FieldMap, value);
  }

  private FieldMapData? _FieldMap;

  /// <summary>
  /// Reference to recipient data, specifying an external file or data part containing recipient information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RecipientDataReference))]
  public RecipientDataReference? RecipientDataReference
  {
    get => GetElement<RecipientDataReference, DXW.RecipientDataReference>(ref _recipientDataReference, GetBackstageElement());
    set => UpdateField(ref _recipientDataReference, value);
  }

  private RecipientDataReference? _recipientDataReference;
}