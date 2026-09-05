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
    get => _XAdjustmentGuide ??= GetStringProperty(GetBackstageElement()?.XAdjustmentGuide);
    set => UpdateStringField(ref _XAdjustmentGuide, value, nameof(XAdjustmentGuide));
  }
  private string? _XAdjustmentGuide;

  /// <summary>
  /// Minimum allowed value for horizontal adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.MinX))]
  public string? MinX
  {
    get => _MinX ??= GetStringProperty(GetBackstageElement()?.MinX);
    set => UpdateStringField(ref _MinX, value, nameof(MinX));
  }
  private string? _MinX;

  /// <summary>
  /// Maximum allowed value for horizontal adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.MaxX))]
  public string? MaxX
  {
    get => _MaxX ??= GetStringProperty(GetBackstageElement()?.MaxX);
    set => UpdateStringField(ref _MaxX, value, nameof(MaxX));
  }
  private string? _MaxX;

  /// <summary>
  /// Vertical adjustment guide, which determines how the Y coordinate is adjusted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.YAdjustmentGuide))]
  public string? YAdjustmentGuide
  {
    get => _YAdjustmentGuide ??= GetStringProperty(GetBackstageElement()?.YAdjustmentGuide);
    set => UpdateStringField(ref _YAdjustmentGuide, value, nameof(YAdjustmentGuide));
  }
  private string? _YAdjustmentGuide;

  /// <summary>
  /// Minimum allowed value for vertical adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.MinY))]
  public string? MinY
  {
    get => _MinY ??= GetStringProperty(GetBackstageElement()?.MinY);
    set => UpdateStringField(ref _MinY, value, nameof(MinY));
  }
  private string? _MinY;

  /// <summary>
  /// Maximum allowed value for vertical adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandleXY.MaxY))]
  public string? MaxY
  {
    get => _MaxY ??= GetStringProperty(GetBackstageElement()?.MaxY);
    set => UpdateStringField(ref _MaxY, value, nameof(MaxY));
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
    set => UpdateField(ref _Position, value, nameof(Position));
  }
  private AdjustPoint2DType? _Position;
}