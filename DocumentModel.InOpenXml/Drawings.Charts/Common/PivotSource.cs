namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the PivotSource Class.
/// </summary>
[OpenXmlType(typeof(DXDC.PivotSource))]
[DataContract]
[XmlRoot("PivotSource", Namespace = "DocumentModel.Drawings.Charts")]
public partial class PivotSource: ModelElement<DXDC.PivotSource>
{
  /// <summary>
  ///   Pivot Name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotSource.PivotTableName))]
  public string? PivotTableName
  {
    get => _PivotTableName ??= (string?)GetProperty<string?>(GetBackstageElement()?.PivotTableName);
    set => UpdateField(ref _PivotTableName, value, nameof(PivotTableName));
  }

  private string? _PivotTableName;

  /// <summary>
  ///   Format ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotSource.FormatId))]
  public UInt32? FormatId
  {
    get => _FormatId ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.FormatId);
    set => UpdateField(ref _FormatId, value, nameof(FormatId));
  }

  private UInt32? _FormatId;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotSource.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}