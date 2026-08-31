namespace DocumentModel.Drawings.Charts;

/// <summary>
/// Defines options for the sketch mode configuration of a chart.
/// </summary>
[OpenXmlType(typeof(DXO10DC.SketchOptions))]
[DataContract]
[XmlRoot("SketchOptions", Namespace = "DocumentModel.Drawings.Charts")]
public partial class SketchOptions: ModelElement<DXO10DC.SketchOptions>
{
  /// <summary>
  /// Boolean value indicating whether the chart is currently rendered in sketch mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.SketchOptions.InSketchMode))]
  public bool? InSketchMode
  {
    get => _InSketchMode ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.InSketchMode);
    set => UpdateField(ref _InSketchMode, value, nameof(InSketchMode));
  }

  private bool? _InSketchMode;

  /// <summary>
  /// Boolean value specifying if the sketch mode button should be visible in the user class.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DC.SketchOptions.ShowSketchButton))]
  public bool? ShowSketchButton
  {
    get => _ShowSketchButton ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ShowSketchButton);
    set => UpdateField(ref _ShowSketchButton, value, nameof(ShowSketchButton));
  }

  private bool? _ShowSketchButton;
}