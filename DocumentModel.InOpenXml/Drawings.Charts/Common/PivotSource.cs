namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the PivotSource Class.
/// </summary>
[OpenXmlType(typeof(DXDC.PivotSource))]
[DataContract]
[XmlRoot("PivotSource", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ChartSpace))]
public partial class PivotSource: ModelElement<DXDC.PivotSource>
{
  /// <summary>
  ///   Pivot Name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotSource.PivotTableName))]
  public string? PivotTableName
  {
    get => GetProperty(ref _PivotTableName, GetBackstageObject()?.PivotTableName);
    set => SetProperty(ref _PivotTableName, value);
  }
  private string? _PivotTableName;

  /// <summary>
  ///   Format ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotSource.FormatId))]
  public UInt32? FormatId
  {
    get => GetProperty<uint>(ref _FormatId, GetBackstageObject()?.FormatId);
    set => SetProperty(ref _FormatId, value);
  }
  private UInt32? _FormatId;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotSource.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}