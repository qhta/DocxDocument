namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the PivotOptions Class.
/// </summary>
[OpenXmlType(typeof(DXO10DC.PivotOptions))]
[DataContract]
[XmlRoot("PivotOptions", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ChartSpaceExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class PivotOptions: ModelElement<DXO10DC.PivotOptions>
{
  /// <summary>
  ///   DropZoneFilter.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZoneFilter))]
  public bool? DropZoneFilter
  {
    get => GetProperty<bool>(ref _DropZoneFilter, GetBackstageObject()?.DropZoneFilter);
    set => SetProperty(ref _DropZoneFilter, value);
  }
  private bool? _DropZoneFilter;

  /// <summary>
  ///   DropZoneCategories.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZoneCategories))]
  public bool? DropZoneCategories
  {
    get => GetProperty<bool>(ref _DropZoneCategories, GetBackstageObject()?.DropZoneCategories);
    set => SetProperty(ref _DropZoneCategories, value);
  }
  private bool? _DropZoneCategories;

  /// <summary>
  ///   DropZoneData.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZoneData))]
  public bool? DropZoneData
  {
    get => GetProperty<bool>(ref _DropZoneData, GetBackstageObject()?.DropZoneData);
    set => SetProperty(ref _DropZoneData, value);
  }
  private bool? _DropZoneData;

  /// <summary>
  ///   DropZoneSeries.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZoneSeries))]
  public bool? DropZoneSeries
  {
    get => GetProperty<bool>(ref _DropZoneSeries, GetBackstageObject()?.DropZoneSeries);
    set => SetProperty(ref _DropZoneSeries, value);
  }
  private bool? _DropZoneSeries;

  /// <summary>
  ///   DropZonesVisible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.PivotOptions.DropZonesVisible))]
  public bool? DropZonesVisible
  {
    get => GetProperty<bool>(ref _DropZonesVisible, GetBackstageObject()?.DropZonesVisible);
    set => SetProperty(ref _DropZonesVisible, value);
  }
  private bool? _DropZonesVisible;
}