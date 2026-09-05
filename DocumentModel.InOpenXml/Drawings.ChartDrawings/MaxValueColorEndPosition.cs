namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the MaxValueColorEndPosition Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.MaxValueColorEndPosition))]
[DataContract]
[XmlRoot("MaxValueColorEndPosition", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class MaxValueColorEndPosition: ModelElement<DXO16DCD.MaxValueColorEndPosition>
{
  /// <summary>
  /// Specifies the extreme value color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MaxValueColorEndPosition.ExtremeValueColorPosition))]
  public bool? ExtremeValueColorPosition
  {
    get => GetValueProperty<bool>(ref _ExtremeValueColorPosition, GetBackstageElement()?.ExtremeValueColorPosition);
    set => UpdateField(ref _ExtremeValueColorPosition, value);
  }

  private bool? _ExtremeValueColorPosition;

  /// <summary>
  /// Specifies the number color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MaxValueColorEndPosition.NumberColorPosition))]
  public Double? NumberColorPosition
  {
    get => GetValueProperty<Double>(ref _NumberColorPosition, GetBackstageElement()?.NumberColorPosition);
    set => UpdateField(ref _NumberColorPosition, value);
  }

  private Double? _NumberColorPosition;

  /// <summary>
  /// Specifies the percentage color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MaxValueColorEndPosition.PercentageColorPosition))]
  public Double? PercentageColorPosition
  {
    get => GetValueProperty<Double>(ref _PercentageColorPosition, GetBackstageElement()?.PercentageColorPosition);
    set => UpdateField(ref _PercentageColorPosition, value);
  }

  private Double? _PercentageColorPosition;
}