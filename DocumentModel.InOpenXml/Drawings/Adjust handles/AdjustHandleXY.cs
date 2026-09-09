namespace DocumentModel.Drawings;

/// <summary>
/// Represents an XY adjust handle, providing guides and limits for horizontal and vertical adjustments of a shape.
/// </summary>
[OpenXmlType(typeof(DXD.AdjustHandleXY))]
[DataContract]
[XmlRoot("AdjustHandleXY", Namespace = "DocumentModel.Drawings")]
public partial class AdjustHandleXY: ModelElement<DXD.AdjustHandleXY>
{
  /// <summary>
  /// Horizontal adjustment guide, which determines how the X coordinate is adjusted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.XAdjustmentGuide))]
  public string? XAdjustmentGuide
  {
    get => GetProperty(ref _XAdjustmentGuide, GetBackstageElement()?.XAdjustmentGuide);
    set => SetProperty(ref _XAdjustmentGuide, value);
  }
  private string? _XAdjustmentGuide;

  /// <summary>
  /// Minimum allowed value for horizontal adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.MinX))]
  public string? MinX
  {
    get => GetProperty(ref _MinX, GetBackstageElement()?.MinX);
    set => SetProperty(ref _MinX, value);
  }
  private string? _MinX;

  /// <summary>
  /// Maximum allowed value for horizontal adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.MaxX))]
  public string? MaxX
  {
    get => GetProperty(ref _MaxX, GetBackstageElement()?.MaxX);
    set => SetProperty(ref _MaxX, value);
  }
  private string? _MaxX;

  /// <summary>
  /// Vertical adjustment guide, which determines how the Y coordinate is adjusted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.YAdjustmentGuide))]
  public string? YAdjustmentGuide
  {
    get => GetProperty(ref _YAdjustmentGuide, GetBackstageElement()?.YAdjustmentGuide);
    set => SetProperty(ref _YAdjustmentGuide, value);
  }
  private string? _YAdjustmentGuide;

  /// <summary>
  /// Minimum allowed value for vertical adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.MinY))]
  public string? MinY
  {
    get => GetProperty(ref _MinY, GetBackstageElement()?.MinY);
    set => SetProperty(ref _MinY, value);
  }
  private string? _MinY;

  /// <summary>
  /// Maximum allowed value for vertical adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.MaxY))]
  public string? MaxY
  {
    get => GetProperty(ref _MaxY, GetBackstageElement()?.MaxY);
    set => SetProperty(ref _MaxY, value);
  }
  private string? _MaxY;

  /// <summary>
  /// Position of the adjust handle as a two-dimensional point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.Position))]
  public AdjustPoint2DType? Position
  {
    get => GetProperty<AdjustPoint2DType>(ref _Position, GetBackstageElement()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private AdjustPoint2DType? _Position;
}