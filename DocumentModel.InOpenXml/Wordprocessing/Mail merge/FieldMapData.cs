namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the mapping between an external data source column and a merge field in a WordprocessingML mail merge operation.
/// This class extends <see cref = "CollectionItem"/> and provides properties for field type, data source column name, mapped merge field name, column index, language ID, and dynamic address ordering, enabling advanced configuration of mail merge field mappings.
/// </summary>
[OpenXmlType(typeof(DXW.FieldMapData))]
[DataContract]
[XmlRoot("FieldMapData", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DataSourceObject))]
public partial class FieldMapData: ModelElement<DXW.FieldMapData>
{
  /// <summary>
  /// Type of merge field mapping, specifying how the data source column is mapped to the merge field.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MailMergeFieldType), Order = 1)]
  public MailMergeOdsoField? MailMergeFieldType
  {
    get => GetProperty(ref _MailMergeFieldType);
    set => SetProperty(ref _MailMergeFieldType, value);
  }
  private MailMergeOdsoField? _MailMergeFieldType;

  /// <summary>
  /// Name of the data source column being mapped.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Name), Order = 2)]
  public string? Name
  {
    get => GetProperty(ref _Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Predefined merge field name to which the data source column is mapped.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MappedName), Order = 3)]
  public string? MappedName
  {
    get => GetProperty(ref _MappedName);
    set => SetProperty(ref _MappedName, value);
  }
  private string? _MappedName;

  /// <summary>
  /// Index of the data source column being mapped, specified as a zero-based index.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ColumnIndex), Order = 4)]
  public UInt16? ColumnIndex
  {
    get => GetProperty(ref _ColumnIndex);
    set => SetProperty(ref _ColumnIndex, value);
  }
  private UInt16? _ColumnIndex;

  /// <summary>
  /// Languages ID for the merge field name, specifying the language context for the mapping.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.LanguageId), Order = 5)]
  public string? LanguageId
  {
    get => GetProperty(ref _LanguageId);
    set => SetProperty(ref _LanguageId, value);
  }
  private string? _LanguageId;

  /// <summary>
  /// Indicates whether country/region-based address field ordering is used for the mapping.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DynamicAddress), Order = 6)]
  public bool? DynamicAddress
  {
    get => GetProperty(ref _DynamicAddress);
    set => SetProperty(ref _DynamicAddress, value);
  }
  private bool? _DynamicAddress;
}