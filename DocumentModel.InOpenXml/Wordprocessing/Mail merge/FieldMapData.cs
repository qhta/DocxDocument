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
    get => GetElement<MailMergeOdsoField?, DXW.MailMergeFieldType>(ref _MailMergeFieldType, GetBackstageObject());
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
    get => GetElement<string, DXW.Name>(ref _Name, GetBackstageObject());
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
    get => GetElement<string, DXW.MappedName>(ref _MappedName, GetBackstageObject());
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
    get => GetElement<UInt16?, DXW.ColumnIndex>(ref _ColumnIndex, GetBackstageObject());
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
    get => GetElement<string, DXW.LanguageId>(ref _LanguageId, GetBackstageObject());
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
    get => GetElement<bool?, DXW.DynamicAddress>(ref _DynamicAddress, GetBackstageObject());
    set => SetProperty(ref _DynamicAddress, value);
  }
  private bool? _DynamicAddress;
}