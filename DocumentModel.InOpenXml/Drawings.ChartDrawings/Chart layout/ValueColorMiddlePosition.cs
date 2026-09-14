namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the ValueColorMiddlePosition Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.ValueColorMiddlePosition))]
[DataContract]
[XmlRoot("ValueColorMiddlePosition", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ValueColorPositions))]
public partial class ValueColorMiddlePosition: ModelElement<DXO16DCD.ValueColorMiddlePosition>
{
  /// <summary>
  /// Specifies the number color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorMiddlePosition.NumberColorPosition))]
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
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorMiddlePosition.PercentageColorPosition))]
  public Double? PercentageColorPosition
  {
    get => GetProperty<Double>(ref _PercentageColorPosition, GetBackstageObject()?.PercentageColorPosition);
    set => SetProperty(ref _PercentageColorPosition, value);
  }
  private Double? _PercentageColorPosition;
}