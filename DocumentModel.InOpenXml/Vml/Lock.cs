namespace DocumentModel.Vml;

/// <summary>
///   Defines the Lock Class.
/// </summary>
[OpenXmlType(typeof(DXVO.Lock))]
[DataContract]
[XmlRoot("Lock", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(Group))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeDefaults))]
[ChildOf(typeof(ShapeType))]
public partial class Lock: ModelElement<DXVO.Lock>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Position Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Position))]
  public bool? Position
  {
    get => GetProperty<bool>(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private bool? _Position;

  /// <summary>
  ///   Selection Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Selection))]
  public bool? Selection
  {
    get => GetProperty<bool>(ref _Selection, GetBackstageObject()?.Selection);
    set => SetProperty(ref _Selection, value);
  }
  private bool? _Selection;

  /// <summary>
  ///   Grouping Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Grouping))]
  public bool? Grouping
  {
    get => GetProperty<bool>(ref _Grouping, GetBackstageObject()?.Grouping);
    set => SetProperty(ref _Grouping, value);
  }
  private bool? _Grouping;

  /// <summary>
  ///   Ungrouping Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Ungrouping))]
  public bool? Ungrouping
  {
    get => GetProperty<bool>(ref _Ungrouping, GetBackstageObject()?.Ungrouping);
    set => SetProperty(ref _Ungrouping, value);
  }
  private bool? _Ungrouping;

  /// <summary>
  ///   Rotation Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Rotation))]
  public bool? Rotation
  {
    get => GetProperty<bool>(ref _Rotation, GetBackstageObject()?.Rotation);
    set => SetProperty(ref _Rotation, value);
  }
  private bool? _Rotation;

  /// <summary>
  ///   Cropping Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Cropping))]
  public bool? Cropping
  {
    get => GetProperty<bool>(ref _Cropping, GetBackstageObject()?.Cropping);
    set => SetProperty(ref _Cropping, value);
  }
  private bool? _Cropping;

  /// <summary>
  ///   Vertices Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Verticies))]
  public bool? Verticies
  {
    get => GetProperty<bool>(ref _Verticies, GetBackstageObject()?.Verticies);
    set => SetProperty(ref _Verticies, value);
  }
  private bool? _Verticies;

  /// <summary>
  ///   Handles Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.AdjustHandles))]
  public bool? AdjustHandles
  {
    get => GetProperty<bool>(ref _AdjustHandles, GetBackstageObject()?.AdjustHandles);
    set => SetProperty(ref _AdjustHandles, value);
  }
  private bool? _AdjustHandles;

  /// <summary>
  ///   Text Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.TextLock))]
  public bool? TextLock
  {
    get => GetProperty<bool>(ref _TextLock, GetBackstageObject()?.TextLock);
    set => SetProperty(ref _TextLock, value);
  }
  private bool? _TextLock;

  /// <summary>
  ///   Aspect Ratio Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.AspectRatio))]
  public bool? AspectRatio
  {
    get => GetProperty<bool>(ref _AspectRatio, GetBackstageObject()?.AspectRatio);
    set => SetProperty(ref _AspectRatio, value);
  }
  private bool? _AspectRatio;

  /// <summary>
  ///   AutoShape Type Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.ShapeType))]
  public bool? ShapeType
  {
    get => GetProperty<bool>(ref _ShapeType, GetBackstageObject()?.ShapeType);
    set => SetProperty(ref _ShapeType, value);
  }
  private bool? _ShapeType;
}