namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents mail merge settings for a WordprocessingML document.
/// This class provides properties for configuring the main document type, data source, queries, destination, email settings, error reporting, and Office Data Source Object (ODSO) settings, enabling advanced mail merge operations and customization.
/// </summary>
[OpenXmlType(typeof(DXW.MailMerge))]
[DataContract]
[XmlRoot("MailMerge", Namespace = "DocumentModel.Wordprocessing")]
public partial class MailMerge: ModelElement<DXW.MailMerge>
{
  /// <summary>
  /// Known properties that can be set in MailMerge.
  /// </summary>
  public static KnownProperties KnownProperties
  {
    get
    {
      if (_KnownProperties == null)
        _KnownProperties = new KnownProperties(typeof(MailMerge));
      return _KnownProperties;
    }
  }

  private static KnownProperties? _KnownProperties;

  /// <summary>
  /// Source document type for the mail merge (e.g., form letter, email, envelope).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.MainDocumentType))]
  public MailMergeDocument? MainDocumentType
  {
    get => _MainDocumentType ??= GetValueProperty<MailMergeDocument>(GetBackstageElement()?.MainDocumentType);
    set => UpdateField(ref _MainDocumentType, value);
  }

  private MailMergeDocument? _MainDocumentType;

  /// <summary>
  /// Indicates whether the query contains a link to an external query file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.LinkToQuery))]
  public bool? LinkToQuery
  {
    get => _LinkToQuery ??= GetValueProperty<bool>(GetBackstageElement()?.LinkToQuery);
    set => UpdateField(ref _LinkToQuery, value);
  }

  private bool? _LinkToQuery;

  /// <summary>
  /// Data source type for the mail merge (e.g., database, spreadsheet, text file).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.DataType))]
  public MailMergeData? DataType
  {
    get => _DataType ??= GetValueProperty<MailMergeData>(GetBackstageElement()?.DataType);
    set => UpdateField(ref _DataType, value);
  }

  private MailMergeData? _DataType;

  /// <summary>
  /// Connection string used to connect to the data source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.ConnectString))]
  public string? ConnectString
  {
    get => _ConnectString ??= GetStringProperty(GetBackstageElement()?.ConnectString);
    set => UpdateStringField(ref _ConnectString, value);
  }

  private string? _ConnectString;

  /// <summary>
  /// Query used to select records from the data source for merging.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.Query))]
  public string? Query
  {
    get => _Query ??= GetStringProperty(GetBackstageElement()?.Query);
    set => UpdateStringField(ref _Query, value);
  }

  private string? _Query;

  /// <summary>
  /// File path reference to the data source.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.DataSourceReference))]
  public DataSourceReference? DataSourceReference
  {
    get => GetProperty<DataSourceReference>(ref _DataSourceReference, GetBackstageElement()?.DataSourceReference);
    set => UpdateField(ref _DataSourceReference, value);
  }

  private DataSourceReference? _DataSourceReference;

  /// <summary>
  /// File path reference to the header definition file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.HeaderSource))]
  public HeaderSource? HeaderSource
  {
    get => GetProperty<HeaderSource>(ref _HeaderSource, GetBackstageElement()?.HeaderSource);
    set => UpdateField(ref _HeaderSource, value);
  }

  private HeaderSource? _HeaderSource;

  /// <summary>
  /// Indicates whether blank lines should be removed from merged documents.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.DoNotSuppressBlankLines))]
  public bool? DoNotSuppressBlankLines
  {
    get => _DoNotSuppressBlankLines ??= GetValueProperty<bool>(GetBackstageElement()?.DoNotSuppressBlankLines);
    set => UpdateField(ref _DoNotSuppressBlankLines, value);
  }

  private bool? _DoNotSuppressBlankLines;

  /// <summary>
  /// Destination for the merged document (e.g., new document, printer, email).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.Destination))]
  public MailMergeDestination? Destination
  {
    get => _Destination ??= GetValueProperty<MailMergeDestination>(GetBackstageElement()?.Destination);
    set => UpdateField(ref _Destination, value);
  }

  private MailMergeDestination? _Destination;

  /// <summary>
  /// Name of the column containing email addresses for email merges.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.AddressFieldName))]
  public string? AddressFieldName
  {
    get => _AddressFieldName ??= GetStringProperty(GetBackstageElement()?.AddressFieldName);
    set => UpdateStringField(ref _AddressFieldName, value);
  }

  private string? _AddressFieldName;

  /// <summary>
  /// Subject line for merged email or fax messages.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.MailSubject))]
  public string? MailSubject
  {
    get => _MailSubject ??= GetStringProperty(GetBackstageElement()?.MailSubject);
    set => UpdateStringField(ref _MailSubject, value);
  }

  private string? _MailSubject;

  /// <summary>
  /// Indicates whether the merged document should be sent as an email attachment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.MailAsAttachment))]
  public bool? MailAsAttachment
  {
    get => _MailAsAttachment ??= GetValueProperty<bool>(GetBackstageElement()?.MailAsAttachment);
    set => UpdateField(ref _MailAsAttachment, value);
  }

  private bool? _MailAsAttachment;

  /// <summary>
  /// Indicates whether merged data should be displayed within the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.ViewMergedData))]
  public bool? ViewMergedData
  {
    get => _ViewMergedData ??= GetValueProperty<bool>(GetBackstageElement()?.ViewMergedData);
    set => UpdateField(ref _ViewMergedData, value);
  }

  private bool? _ViewMergedData;

  /// <summary>
  /// Record currently displayed in the merged document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.ActiveRecord))]
  public Int32? ActiveRecord
  {
    get => _ActiveRecord ??= GetValueProperty<int>(GetBackstageElement()?.ActiveRecord);
    set => UpdateField(ref _ActiveRecord, value);
  }

  private Int32? _ActiveRecord;

  /// <summary>
  /// Mail merge error reporting setting, specifying the error handling mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.CheckErrors))]
  public Int32? CheckErrors
  {
    get => _CheckErrors ??= GetValueProperty<int>(GetBackstageElement()?.CheckErrors);
    set => UpdateField(ref _CheckErrors, value);
  }

  private Int32? _CheckErrors;

  /// <summary>
  /// Office Data Source Object (ODSO) settings for advanced mail merge configuration.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.MailMerge.DataSourceObject))]
  public DataSourceObject? DataSourceObject
  {
    get => GetProperty<DataSourceObject>(ref _DataSourceObject, GetBackstageElement()?.DataSourceObject);
    set => UpdateField(ref _DataSourceObject, value);
  }

  private DataSourceObject? _DataSourceObject;
}