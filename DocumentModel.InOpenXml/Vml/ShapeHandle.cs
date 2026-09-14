namespace DocumentModel.Vml;

/// <summary>
///   Shape Handle.
/// </summary>
[OpenXmlType(typeof(DXV.ShapeHandle))]
[DataContract]
[XmlRoot("ShapeHandle", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(ShapeHandles))]
public partial class ShapeHandle: ModelElement<DXV.ShapeHandle>
{
  /// <summary>
  ///   Handle Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Position))]
  public string? Position
  {
    get => GetProperty(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private string? _Position;

  /// <summary>
  ///   Handle Polar Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Polar))]
  public string? Polar
  {
    get => GetProperty(ref _Polar, GetBackstageObject()?.Polar);
    set => SetProperty(ref _Polar, value);
  }
  private string? _Polar;

  /// <summary>
  ///   Handle Coordinate Mapping
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Map))]
  public string? Map
  {
    get => GetProperty(ref _Map, GetBackstageObject()?.Map);
    set => SetProperty(ref _Map, value);
  }
  private string? _Map;

  /// <summary>
  ///   Invert Handle's X Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.InvertX))]
  public bool? InvertX
  {
    get => GetProperty<bool>(ref _InvertX, GetBackstageObject()?.InvertX);
    set => SetProperty(ref _InvertX, value);
  }
  private bool? _InvertX;

  /// <summary>
  ///   Invert Handle's Y Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.InvertY))]
  public bool? InvertY
  {
    get => GetProperty<bool>(ref _InvertY, GetBackstageObject()?.InvertY);
    set => SetProperty(ref _InvertY, value);
  }
  private bool? _InvertY;

  /// <summary>
  ///   Handle Inversion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Switch))]
  public bool? Switch
  {
    get => GetProperty<bool>(ref _Switch, GetBackstageObject()?.Switch);
    set => SetProperty(ref _Switch, value);
  }
  private bool? _Switch;

  /// <summary>
  ///   Handle X Position Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.XRange))]
  public string? XRange
  {
    get => GetProperty(ref _XRange, GetBackstageObject()?.XRange);
    set => SetProperty(ref _XRange, value);
  }
  private string? _XRange;

  /// <summary>
  ///   Handle Y Position Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.YRange))]
  public string? YRange
  {
    get => GetProperty(ref _YRange, GetBackstageObject()?.YRange);
    set => SetProperty(ref _YRange, value);
  }
  private string? _YRange;

  /// <summary>
  ///   Handle Polar Radius Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.RadiusRange))]
  public string? RadiusRange
  {
    get => GetProperty(ref _RadiusRange, GetBackstageObject()?.RadiusRange);
    set => SetProperty(ref _RadiusRange, value);
  }
  private string? _RadiusRange;
}