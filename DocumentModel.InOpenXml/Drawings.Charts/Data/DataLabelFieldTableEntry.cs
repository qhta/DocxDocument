namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents an entry in the data label field table for a chart.
///   Each entry defines a custom field used in data labels, including its unique identifier, formula, and cached values.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabelFieldTableCache</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13DC.DataLabelFieldTableEntry))]
[DataContract]
[XmlRoot("DataLabelFieldTableEntry", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DataLabelFieldTable))]
public partial class DataLabelFieldTableEntry: ModelElement<DXO13DC.DataLabelFieldTableEntry>
{
  /// <summary>
  ///   Unique identifier (GUID) for the text field associated with this entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.DataLabelFieldTableEntry.TextFieldGuid))]
  public string? TextFieldGuid
  {
    get => GetProperty(ref _TextFieldGuid, GetBackstageObject()?.TextFieldGuid);
    set => SetProperty(ref _TextFieldGuid, value);
  }
  private string? _TextFieldGuid;

  /// <summary>
  ///   Formula used to calculate or retrieve the value for this data label field.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.DataLabelFieldTableEntry.Formula))]
  public string? Formula
  {
    get => GetProperty(ref _Formula, GetBackstageObject()?.Formula);
    set => SetProperty(ref _Formula, value);
  }
  private string? _Formula;

  /// <summary>
  ///   Cache containing the values and metadata for this data label field entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.DataLabelFieldTableEntry.DataLabelFieldTableCache))]
  public DataLabelFieldTableCache? DataLabelFieldTableCache
  {
    get => GetProperty<DataLabelFieldTableCache>(ref _DataLabelFieldTableCache, GetBackstageObject()?.DataLabelFieldTableCache);
    set => SetProperty(ref _DataLabelFieldTableCache, value);
  }
  private DataLabelFieldTableCache? _DataLabelFieldTableCache;
}
