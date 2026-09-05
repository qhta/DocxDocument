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
    get => GetStringProperty(ref _Position, GetBackstageElement()?.Position);
    set => UpdateStringField(ref _Position, value);
  }

  private string? _Position;

  /// <summary>
  ///   Handle Polar Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Polar))]
  public string? Polar
  {
    get => GetStringProperty(ref _Polar, GetBackstageElement()?.Polar);
    set => UpdateStringField(ref _Polar, value);
  }

  private string? _Polar;

  /// <summary>
  ///   Handle Coordinate Mapping
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Map))]
  public string? Map
  {
    get => GetStringProperty(ref _Map, GetBackstageElement()?.Map);
    set => UpdateStringField(ref _Map, value);
  }

  private string? _Map;

  /// <summary>
  ///   Invert Handle's X Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.InvertX))]
  public bool? InvertX
  {
    get => GetValueProperty<bool>(ref _InvertX, GetBackstageElement()?.InvertX);
    set => UpdateField(ref _InvertX, value);
  }

  private bool? _InvertX;

  /// <summary>
  ///   Invert Handle's Y Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.InvertY))]
  public bool? InvertY
  {
    get => GetValueProperty<bool>(ref _InvertY, GetBackstageElement()?.InvertY);
    set => UpdateField(ref _InvertY, value);
  }

  private bool? _InvertY;

  /// <summary>
  ///   Handle Inversion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Switch))]
  public bool? Switch
  {
    get => GetValueProperty<bool>(ref _Switch, GetBackstageElement()?.Switch);
    set => UpdateField(ref _Switch, value);
  }

  private bool? _Switch;

  /// <summary>
  ///   Handle X Position Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.XRange))]
  public string? XRange
  {
    get => GetStringProperty(ref _XRange, GetBackstageElement()?.XRange);
    set => UpdateStringField(ref _XRange, value);
  }

  private string? _XRange;

  /// <summary>
  ///   Handle Y Position Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.YRange))]
  public string? YRange
  {
    get => GetStringProperty(ref _YRange, GetBackstageElement()?.YRange);
    set => UpdateStringField(ref _YRange, value);
  }

  private string? _YRange;

  /// <summary>
  ///   Handle Polar Radius Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.RadiusRange))]
  public string? RadiusRange
  {
    get => GetStringProperty(ref _RadiusRange, GetBackstageElement()?.RadiusRange);
    set => UpdateStringField(ref _RadiusRange, value);
  }

  private string? _RadiusRange;
}