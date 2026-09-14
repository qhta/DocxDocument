namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the MaxValueColorEndPosition Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.MaxValueColorEndPosition))]
[DataContract]
[XmlRoot("MaxValueColorEndPosition", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ValueColorPositions))]
public partial class MaxValueColorEndPosition: ModelElement<DXO16DCD.MaxValueColorEndPosition>
{
  /// <summary>
  /// Specifies the extreme value color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MaxValueColorEndPosition.ExtremeValueColorPosition))]
  public bool? ExtremeValueColorPosition
  {
    get => GetProperty<bool>(ref _ExtremeValueColorPosition, GetBackstageObject()?.ExtremeValueColorPosition);
    set => SetProperty(ref _ExtremeValueColorPosition, value);
  }
  private bool? _ExtremeValueColorPosition;

  /// <summary>
  /// Specifies the number color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MaxValueColorEndPosition.NumberColorPosition))]
  public Double? NumberColorPosition
  {
    get => GetProperty<Double>(ref _NumberColorPosition, GetBackstageObject()?.NumberColorPosition);
    set => SetProperty(ref _NumberColorPosition, value);
  }
  private Double? _NumberColorPosition;

  /// <summary>
  /// Specifies the percentage color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MaxValueColorEndPosition.PercentageColorPosition))]
  public Double? PercentageColorPosition
  {
    get => GetProperty<Double>(ref _PercentageColorPosition, GetBackstageObject()?.PercentageColorPosition);
    set => SetProperty(ref _PercentageColorPosition, value);
  }
  private Double? _PercentageColorPosition;
}