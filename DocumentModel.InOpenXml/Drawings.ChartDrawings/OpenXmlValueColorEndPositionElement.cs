namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the OpenXmlValueColorEndPositionElement Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.OpenXmlValueColorEndPositionElement))]
[DataContract]
[XmlRoot("OpenXmlValueColorEndPositionElement", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class OpenXmlValueColorEndPositionElement: ModelElement<DXO16DCD.OpenXmlValueColorEndPositionElement>
{
  /// <summary>
  /// Specifies the extreme value color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.OpenXmlValueColorEndPositionElement.ExtremeValueColorPosition))]
  public bool? ExtremeValueColorPosition
  {
    get => GetProperty<bool>(ref _ExtremeValueColorPosition, GetBackstageElement()?.ExtremeValueColorPosition);
    set => SetProperty(ref _ExtremeValueColorPosition, value);
  }
  private bool? _ExtremeValueColorPosition;

  /// <summary>
  /// Specifies the number color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.OpenXmlValueColorEndPositionElement.NumberColorPosition))]
  public Double? NumberColorPosition
  {
    get => GetProperty<Double>(ref _NumberColorPosition, GetBackstageElement()?.NumberColorPosition);
    set => SetProperty(ref _NumberColorPosition, value);
  }
  private Double? _NumberColorPosition;

  /// <summary>
  /// Specifies the percentage color position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.OpenXmlValueColorEndPositionElement.PercentageColorPosition))]
  public Double? PercentageColorPosition
  {
    get => GetProperty<Double>(ref _PercentageColorPosition, GetBackstageElement()?.PercentageColorPosition);
    set => SetProperty(ref _PercentageColorPosition, value);
  }
  private Double? _PercentageColorPosition;
}