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
    get => GetStringProperty(ref _PivotTableName, GetBackstageElement()?.PivotTableName);
    set => UpdateStringField(ref _PivotTableName, value);
  }

  private string? _PivotTableName;

  /// <summary>
  ///   Format ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotSource.FormatId))]
  public UInt32? FormatId
  {
    get => GetValueProperty<uint>(ref _FormatId, GetBackstageElement()?.FormatId);
    set => UpdateField(ref _FormatId, value);
  }

  private UInt32? _FormatId;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotSource.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}