namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the MinValueColorEndPosition Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.MinValueColorEndPosition))]
[DataContract]
[XmlRoot("MinValueColorEndPosition", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ValueColorPositions))]
public partial class MinValueColorEndPosition: ModelElement<DXO16DCD.MinValueColorEndPosition>
{
  /// <summary>
  /// Specifies the extreme value color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MinValueColorEndPosition.ExtremeValueColorPosition))]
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
  [OpenXmlProperty(nameof(DXO16DCD.MinValueColorEndPosition.NumberColorPosition))]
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
  [OpenXmlProperty(nameof(DXO16DCD.MinValueColorEndPosition.PercentageColorPosition))]
  public Double? PercentageColorPosition
  {
    get => GetProperty<Double>(ref _PercentageColorPosition, GetBackstageObject()?.PercentageColorPosition);
    set => SetProperty(ref _PercentageColorPosition, value);
  }
  private Double? _PercentageColorPosition;
}