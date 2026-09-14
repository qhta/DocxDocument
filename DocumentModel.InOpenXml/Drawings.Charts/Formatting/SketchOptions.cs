namespace DocumentModel.Drawings.Charts;

/// <summary>
/// Defines options for the sketch mode configuration of a chart.
/// </summary>
[OpenXmlType(typeof(DXO10DC.SketchOptions))]
[DataContract]
[XmlRoot("SketchOptions", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ChartSpaceExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class SketchOptions: ModelElement<DXO10DC.SketchOptions>
{
  /// <summary>
  /// Boolean value indicating whether the chart is currently rendered in sketch mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.SketchOptions.InSketchMode))]
  public bool? InSketchMode
  {
    get => GetProperty<bool>(ref _InSketchMode, GetBackstageObject()?.InSketchMode);
    set => SetProperty(ref _InSketchMode, value);
  }
  private bool? _InSketchMode;

  /// <summary>
  /// Boolean value specifying if the sketch mode button should be visible in the user class.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.SketchOptions.ShowSketchButton))]
  public bool? ShowSketchButton
  {
    get => GetProperty<bool>(ref _ShowSketchButton, GetBackstageObject()?.ShowSketchButton);
    set => SetProperty(ref _ShowSketchButton, value);
  }
  private bool? _ShowSketchButton;
}