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
    get => GetProperty(ref _Position);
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
    get => GetProperty(ref _Polar);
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
    get => GetProperty(ref _Map);
    set => SetProperty(ref _Map, value);
  }
  private string? _Map;

  /// <summary>
  ///   Invert Handle's X Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.InvertX))]
  public TSBoolean? InvertX
  {
    get => GetProperty(ref _InvertX);
    set => SetProperty(ref _InvertX, value);
  }
  private TSBoolean? _InvertX;

  /// <summary>
  ///   Invert Handle's Y Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.InvertY))]
  public TSBoolean? InvertY
  {
    get => GetProperty(ref _InvertY);
    set => SetProperty(ref _InvertY, value);
  }
  private TSBoolean? _InvertY;

  /// <summary>
  ///   Handle Inversion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.Switch))]
  public TSBoolean? Switch
  {
    get => GetProperty(ref _Switch);
    set => SetProperty(ref _Switch, value);
  }
  private TSBoolean? _Switch;

  /// <summary>
  ///   Handle X Position Range
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ShapeHandle.XRange))]
  public string? XRange
  {
    get => GetProperty(ref _XRange);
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
    get => GetProperty(ref _YRange);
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
    get => GetProperty(ref _RadiusRange);
    set => SetProperty(ref _RadiusRange, value);
  }
  private string? _RadiusRange;
}
