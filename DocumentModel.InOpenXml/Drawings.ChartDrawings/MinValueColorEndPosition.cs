namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the MinValueColorEndPosition Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.MinValueColorEndPosition))]
[DataContract]
[XmlRoot("MinValueColorEndPosition", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class MinValueColorEndPosition: ModelElement<DXO16DCD.MinValueColorEndPosition>
{
  /// <summary>
  /// Specifies the extreme value color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MinValueColorEndPosition.ExtremeValueColorPosition))]
  public bool? ExtremeValueColorPosition
  {
    get => _ExtremeValueColorPosition ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ExtremeValueColorPosition);
    set => UpdateField(ref _ExtremeValueColorPosition, value, nameof(ExtremeValueColorPosition));
  }

  private bool? _ExtremeValueColorPosition;

  /// <summary>
  /// Specifies the number color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MinValueColorEndPosition.NumberColorPosition))]
  public Double? NumberColorPosition
  {
    get => _NumberColorPosition ??= (Double?)GetProperty<Double?>(GetBackstageElement()?.NumberColorPosition);
    set => UpdateField(ref _NumberColorPosition, value, nameof(NumberColorPosition));
  }

  private Double? _NumberColorPosition;

  /// <summary>
  /// Specifies the percentage color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MinValueColorEndPosition.PercentageColorPosition))]
  public Double? PercentageColorPosition
  {
    get => _PercentageColorPosition ??= (Double?)GetProperty<Double?>(GetBackstageElement()?.PercentageColorPosition);
    set => UpdateField(ref _PercentageColorPosition, value, nameof(PercentageColorPosition));
  }

  private Double? _PercentageColorPosition;
}