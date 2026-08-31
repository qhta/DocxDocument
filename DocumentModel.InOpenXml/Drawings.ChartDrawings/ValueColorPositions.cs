namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the ValueColorPositions Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.ValueColorPositions))]
[DataContract]
[XmlRoot("ValueColorPositions", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class ValueColorPositions : ModelElement<DXO16DCD.ValueColorPositions>
{
  /// <summary>
  /// Specifies the count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorPositions.Count))]
  public Int32? Count { get => _Count ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Count); set => UpdateField(ref _Count, value, nameof(Count)); }

  private Int32? _Count;
  /// <summary>
  /// Specifies the min value color end position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorPositions.MinValueColorEndPosition))]
  public MinValueColorEndPosition? MinValueColorEndPosition { get => _MinValueColorEndPosition ??= (MinValueColorEndPosition?)GetProperty<MinValueColorEndPosition?>(GetBackstageElement()?.MinValueColorEndPosition); set => UpdateField(ref _MinValueColorEndPosition, value, nameof(MinValueColorEndPosition)); }

  private MinValueColorEndPosition? _MinValueColorEndPosition;
  /// <summary>
  /// Specifies the value color middle position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorPositions.ValueColorMiddlePosition))]
  public ValueColorMiddlePosition? ValueColorMiddlePosition { get => _ValueColorMiddlePosition ??= (ValueColorMiddlePosition?)GetProperty<ValueColorMiddlePosition?>(GetBackstageElement()?.ValueColorMiddlePosition); set => UpdateField(ref _ValueColorMiddlePosition, value, nameof(ValueColorMiddlePosition)); }

  private ValueColorMiddlePosition? _ValueColorMiddlePosition;
  /// <summary>
  /// Specifies the max value color end position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorPositions.MaxValueColorEndPosition))]
  public MaxValueColorEndPosition? MaxValueColorEndPosition { get => _MaxValueColorEndPosition ??= (MaxValueColorEndPosition?)GetProperty<MaxValueColorEndPosition?>(GetBackstageElement()?.MaxValueColorEndPosition); set => UpdateField(ref _MaxValueColorEndPosition, value, nameof(MaxValueColorEndPosition)); }

  private MaxValueColorEndPosition? _MaxValueColorEndPosition;
}