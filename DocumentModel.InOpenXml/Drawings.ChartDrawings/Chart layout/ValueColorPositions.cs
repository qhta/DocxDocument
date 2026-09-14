namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the ValueColorPositions Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.MaxValueColorEndPosition</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.MinValueColorEndPosition</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ValueColorMiddlePosition</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.ValueColorPositions))]
[DataContract]
[XmlRoot("ValueColorPositions", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Series))]
public partial class ValueColorPositions : ModelElement<DXO16DCD.ValueColorPositions>
{
  /// <summary>
  /// Specifies the count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorPositions.Count))]
  public Int32? Count
  {
    get => GetProperty<int>(ref _Count, GetBackstageObject()?.Count);
    set => SetProperty(ref _Count, value);
  }
  private Int32? _Count;

  /// <summary>
  /// Specifies the min value color end position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorPositions.MinValueColorEndPosition))]
  public MinValueColorEndPosition? MinValueColorEndPosition
  {
    get => GetProperty<MinValueColorEndPosition>(ref _MinValueColorEndPosition, GetBackstageObject()?.MinValueColorEndPosition);
    set => SetProperty(ref _MinValueColorEndPosition, value);
  }
  private MinValueColorEndPosition? _MinValueColorEndPosition;

  /// <summary>
  /// Specifies the value color middle position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorPositions.ValueColorMiddlePosition))]
  public ValueColorMiddlePosition? ValueColorMiddlePosition
  {
    get => GetProperty<ValueColorMiddlePosition>(ref _ValueColorMiddlePosition, GetBackstageObject()?.ValueColorMiddlePosition);
    set => SetProperty(ref _ValueColorMiddlePosition, value);
  }
  private ValueColorMiddlePosition? _ValueColorMiddlePosition;

  /// <summary>
  /// Specifies the max value color end position.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColorPositions.MaxValueColorEndPosition))]
  public MaxValueColorEndPosition? MaxValueColorEndPosition
  {
    get => GetProperty<MaxValueColorEndPosition>(ref _MaxValueColorEndPosition, GetBackstageObject()?.MaxValueColorEndPosition);
    set => SetProperty(ref _MaxValueColorEndPosition, value);
  }
  private MaxValueColorEndPosition? _MaxValueColorEndPosition;
}
