namespace DocumentModel.Drawings;

/// <summary>
/// Represents a polar adjust handle, providing guides and limits for radial and angular adjustments of a shape.
/// </summary>
[OpenXmlType(typeof(DXD.AdjustHandlePolar))]
[DataContract]
[XmlRoot("AdjustHandlePolar", Namespace = "DocumentModel.Drawings")]
public partial class AdjustHandlePolar: ModelElement<DXD.AdjustHandlePolar>
{
  /// <summary>
  /// Radial adjustment guide, which determines how the radial distance is adjusted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.RadialAdjustmentGuide))]
  public string? RadialAdjustmentGuide
  {
    get => GetStringProperty(ref _RadialAdjustmentGuide, GetBackstageElement()?.RadialAdjustmentGuide);
    set => UpdateStringField(ref _RadialAdjustmentGuide, value);
  }
  private string? _RadialAdjustmentGuide;

  /// <summary>
  /// Minimum allowed value for radial adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.MinRadial))]
  public string? MinRadial
  {
    get => GetStringProperty(ref _MinRadial, GetBackstageElement()?.MinRadial);
    set => UpdateStringField(ref _MinRadial, value);
  }
  private string? _MinRadial;

  /// <summary>
  /// Maximum allowed value for radial adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.MaxRadial))]
  public string? MaxRadial
  {
    get => GetStringProperty(ref _MaxRadial, GetBackstageElement()?.MaxRadial);
    set => UpdateStringField(ref _MaxRadial, value);
  }
  private string? _MaxRadial;

  /// <summary>
  /// Angle adjustment guide, which determines how the angle is adjusted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.AngleAdjustmentGuide))]
  public string? AngleAdjustmentGuide
  {
    get => GetStringProperty(ref _AngleAdjustmentGuide, GetBackstageElement()?.AngleAdjustmentGuide);
    set => UpdateStringField(ref _AngleAdjustmentGuide, value);
  }
  private string? _AngleAdjustmentGuide;

  /// <summary>
  /// Minimum allowed value for angle adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.MinAngle))]
  public string? MinAngle
  {
    get => GetStringProperty(ref _MinAngle, GetBackstageElement()?.MinAngle);
    set => UpdateStringField(ref _MinAngle, value);
  }
  private string? _MinAngle;

  /// <summary>
  /// Maximum allowed value for angle adjustment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.MaxAngle))]
  public string? MaxAngle
  {
    get => GetStringProperty(ref _MaxAngle, GetBackstageElement()?.MaxAngle);
    set => UpdateStringField(ref _MaxAngle, value);
  }
  private string? _MaxAngle;

  /// <summary>
  /// Position of the adjust handle as a two-dimensional coordinate.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AdjustHandlePolar.Position))]
  public AdjustPoint2DType? Position
  {
    get => GetProperty<AdjustPoint2DType>(ref _Position, GetBackstageElement()?.Position);
    set => UpdateField(ref _Position, value);
  }
  private AdjustPoint2DType? _Position;
}