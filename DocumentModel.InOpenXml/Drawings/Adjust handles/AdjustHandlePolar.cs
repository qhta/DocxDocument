namespace DocumentModel.Drawings;

/// <summary>
/// Represents a polar adjust handle, providing guides and limits for radial and angular adjustments of a shape.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Position</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.AdjustHandlePolar))]
[DataContract]
[XmlRoot("AdjustHandlePolar", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(AdjustHandleList))]
public partial class AdjustHandlePolar: ModelElement<DXD.AdjustHandlePolar>
{
  /// <summary>
  /// Radial adjustment guide, which determines how the radial distance is adjusted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.RadialAdjustmentGuide))]
  public string? RadialAdjustmentGuide
  {
    get => GetProperty(ref _RadialAdjustmentGuide, GetBackstageObject()?.RadialAdjustmentGuide);
    set => SetProperty(ref _RadialAdjustmentGuide, value);
  }
  private string? _RadialAdjustmentGuide;

  /// <summary>
  /// Minimum allowed value for radial adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.MinRadial))]
  public string? MinRadial
  {
    get => GetProperty(ref _MinRadial, GetBackstageObject()?.MinRadial);
    set => SetProperty(ref _MinRadial, value);
  }
  private string? _MinRadial;

  /// <summary>
  /// Maximum allowed value for radial adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.MaxRadial))]
  public string? MaxRadial
  {
    get => GetProperty(ref _MaxRadial, GetBackstageObject()?.MaxRadial);
    set => SetProperty(ref _MaxRadial, value);
  }
  private string? _MaxRadial;

  /// <summary>
  /// Angle adjustment guide, which determines how the angle is adjusted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.AngleAdjustmentGuide))]
  public string? AngleAdjustmentGuide
  {
    get => GetProperty(ref _AngleAdjustmentGuide, GetBackstageObject()?.AngleAdjustmentGuide);
    set => SetProperty(ref _AngleAdjustmentGuide, value);
  }
  private string? _AngleAdjustmentGuide;

  /// <summary>
  /// Minimum allowed value for angle adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.MinAngle))]
  public string? MinAngle
  {
    get => GetProperty(ref _MinAngle, GetBackstageObject()?.MinAngle);
    set => SetProperty(ref _MinAngle, value);
  }
  private string? _MinAngle;

  /// <summary>
  /// Maximum allowed value for angle adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.MaxAngle))]
  public string? MaxAngle
  {
    get => GetProperty(ref _MaxAngle, GetBackstageObject()?.MaxAngle);
    set => SetProperty(ref _MaxAngle, value);
  }
  private string? _MaxAngle;

  /// <summary>
  /// Position of the adjust handle as a two-dimensional coordinate.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.Position))]
  public Point? Position
  {
    get => GetProperty<Point>(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private Point? _Position;
}
