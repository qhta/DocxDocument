namespace DocumentModel.Drawings;

/// <summary>
/// Represents an XY adjust handle, providing guides and limits for horizontal and vertical adjustments of a shape.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Position</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.AdjustHandleXY))]
[DataContract]
[XmlRoot("AdjustHandleXY", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(AdjustHandleList))]
public partial class AdjustHandleXY: ModelElement<DXD.AdjustHandleXY>
{
  /// <summary>
  /// Horizontal adjustment guide, which determines how the X coordinate is adjusted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.XAdjustmentGuide))]
  public string? XAdjustmentGuide
  {
    get => GetProperty(ref _XAdjustmentGuide, GetBackstageObject()?.XAdjustmentGuide);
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
    get => GetProperty(ref _MinX, GetBackstageObject()?.MinX);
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
    get => GetProperty(ref _MaxX, GetBackstageObject()?.MaxX);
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
    get => GetProperty(ref _YAdjustmentGuide, GetBackstageObject()?.YAdjustmentGuide);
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
    get => GetProperty(ref _MinY, GetBackstageObject()?.MinY);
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
    get => GetProperty(ref _MaxY, GetBackstageObject()?.MaxY);
    set => SetProperty(ref _MaxY, value);
  }
  private string? _MaxY;

  /// <summary>
  /// Position of the adjust handle as a two-dimensional point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.Position))]
  public Point? Position
  {
    get => GetProperty<Point>(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private Point? _Position;
}
