namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a reference to multi-level string data for a chart axis or series.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.MultiLevelStringCache</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.MultiLevelStringReference))]
[DataContract]
[XmlRoot("MultiLevelStringReference", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AxisDataSourceType))]
[ChildOf(typeof(CategoryAxisData))]
[ChildOf(typeof(XValues))]
public partial class MultiLevelStringReference: ModelElement<DXDC.MultiLevelStringReference>
{
  /// <summary>
  ///   Formula used to reference the multi-level string data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.MultiLevelStringReference.Formula))]
  public string? Formula
  {
    get => GetProperty(ref _Formula, GetBackstageObject()?.Formula);
    set => SetProperty(ref _Formula, value);
  }
  private string? _Formula;

  /// <summary>
  ///   Cache containing the multi-level string values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.MultiLevelStringReference.MultiLevelStringCache))]
  public MultiLevelStringCache? MultiLevelStringCache
  {
    get => GetProperty<MultiLevelStringCache>(ref _MultiLevelStringCache, GetBackstageObject()?.MultiLevelStringCache);
    set => SetProperty(ref _MultiLevelStringCache, value);
  }
  private MultiLevelStringCache? _MultiLevelStringCache;

  /// <summary>
  ///   Collection of extension elements for additional reference properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.MultiLevelStringReference.MultiLvlStrRefExtensionList))]
  public MultiLvlStrRefExtensionList? MultiLvlStrRefExtensionList
  {
    get => GetProperty<MultiLvlStrRefExtensionList>(ref _MultiLvlStrRefExtensionList, GetBackstageObject()?.MultiLvlStrRefExtensionList);
    set => SetProperty(ref _MultiLvlStrRefExtensionList, value);
  }
  private MultiLvlStrRefExtensionList? _MultiLvlStrRefExtensionList;
}
