namespace DocumentModel.Vml;

/// <summary>
///   Shape Handle.
/// </summary>
[OpenXmlType(typeof(DXV.ShapeHandle))]
[DataContract]
[XmlRoot("ShapeHandle", Namespace = "DocumentModel.Vml")]
public partial class ShapeHandle: ModelElement<DXV.ShapeHandle>
{
  /// <summary>
  ///   Handle Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Position))]
  public string? Position
  {
    get => _Position ??= (string?)GetProperty<string?>(GetBackstageElement()?.Position);
    set => UpdateField(ref _Position, value, nameof(Position));
  }

  private string? _Position;

  /// <summary>
  ///   Handle Polar Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Polar))]
  public string? Polar
  {
    get => _Polar ??= (string?)GetProperty<string?>(GetBackstageElement()?.Polar);
    set => UpdateField(ref _Polar, value, nameof(Polar));
  }

  private string? _Polar;

  /// <summary>
  ///   Handle Coordinate Mapping
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Map))]
  public string? Map
  {
    get => _Map ??= (string?)GetProperty<string?>(GetBackstageElement()?.Map);
    set => UpdateField(ref _Map, value, nameof(Map));
  }

  private string? _Map;

  /// <summary>
  ///   Invert Handle's X Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.InvertX))]
  public bool? InvertX
  {
    get => _InvertX ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.InvertX);
    set => UpdateField(ref _InvertX, value, nameof(InvertX));
  }

  private bool? _InvertX;

  /// <summary>
  ///   Invert Handle's Y Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.InvertY))]
  public bool? InvertY
  {
    get => _InvertY ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.InvertY);
    set => UpdateField(ref _InvertY, value, nameof(InvertY));
  }

  private bool? _InvertY;

  /// <summary>
  ///   Handle Inversion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Switch))]
  public bool? Switch
  {
    get => _Switch ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Switch);
    set => UpdateField(ref _Switch, value, nameof(Switch));
  }

  private bool? _Switch;

  /// <summary>
  ///   Handle X Position Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.XRange))]
  public string? XRange
  {
    get => _XRange ??= (string?)GetProperty<string?>(GetBackstageElement()?.XRange);
    set => UpdateField(ref _XRange, value, nameof(XRange));
  }

  private string? _XRange;

  /// <summary>
  ///   Handle Y Position Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.YRange))]
  public string? YRange
  {
    get => _YRange ??= (string?)GetProperty<string?>(GetBackstageElement()?.YRange);
    set => UpdateField(ref _YRange, value, nameof(YRange));
  }

  private string? _YRange;

  /// <summary>
  ///   Handle Polar Radius Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.RadiusRange))]
  public string? RadiusRange
  {
    get => _RadiusRange ??= (string?)GetProperty<string?>(GetBackstageElement()?.RadiusRange);
    set => UpdateField(ref _RadiusRange, value, nameof(RadiusRange));
  }

  private string? _RadiusRange;
}