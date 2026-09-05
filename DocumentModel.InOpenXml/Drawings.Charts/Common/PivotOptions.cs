namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the PivotOptions Class.
/// </summary>
[OpenXmlType(typeof(DXO10DC.PivotOptions))]
[DataContract]
[XmlRoot("PivotOptions", Namespace = "DocumentModel.Drawings.Charts")]
public partial class PivotOptions: ModelElement<DXO10DC.PivotOptions>
{
  /// <summary>
  ///   DropZoneFilter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZoneFilter))]
  public bool? DropZoneFilter
  {
    get => GetValueProperty<bool>(ref _DropZoneFilter, GetBackstageElement()?.DropZoneFilter);
    set => UpdateField(ref _DropZoneFilter, value);
  }

  private bool? _DropZoneFilter;

  /// <summary>
  ///   DropZoneCategories.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZoneCategories))]
  public bool? DropZoneCategories
  {
    get => GetValueProperty<bool>(ref _DropZoneCategories, GetBackstageElement()?.DropZoneCategories);
    set => UpdateField(ref _DropZoneCategories, value);
  }

  private bool? _DropZoneCategories;

  /// <summary>
  ///   DropZoneData.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZoneData))]
  public bool? DropZoneData
  {
    get => GetValueProperty<bool>(ref _DropZoneData, GetBackstageElement()?.DropZoneData);
    set => UpdateField(ref _DropZoneData, value);
  }

  private bool? _DropZoneData;

  /// <summary>
  ///   DropZoneSeries.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZoneSeries))]
  public bool? DropZoneSeries
  {
    get => GetValueProperty<bool>(ref _DropZoneSeries, GetBackstageElement()?.DropZoneSeries);
    set => UpdateField(ref _DropZoneSeries, value);
  }

  private bool? _DropZoneSeries;

  /// <summary>
  ///   DropZonesVisible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZonesVisible))]
  public bool? DropZonesVisible
  {
    get => GetValueProperty<bool>(ref _DropZonesVisible, GetBackstageElement()?.DropZonesVisible);
    set => UpdateField(ref _DropZonesVisible, value);
  }

  private bool? _DropZonesVisible;
}