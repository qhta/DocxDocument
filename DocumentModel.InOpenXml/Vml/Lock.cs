namespace DocumentModel.Vml;

/// <summary>
///   Defines the Lock Class.
/// </summary>
[OpenXmlType(typeof(DXVO.Lock))]
[DataContract]
[XmlRoot("Lock", Namespace = "DocumentModel.Vml")]
public partial class Lock: ModelElement<DXVO.Lock>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Position Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Position))]
  public bool? Position
  {
    get => GetValueProperty<bool>(ref _Position, GetBackstageElement()?.Position);
    set => UpdateField(ref _Position, value);
  }

  private bool? _Position;

  /// <summary>
  ///   Selection Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Selection))]
  public bool? Selection
  {
    get => GetValueProperty<bool>(ref _Selection, GetBackstageElement()?.Selection);
    set => UpdateField(ref _Selection, value);
  }

  private bool? _Selection;

  /// <summary>
  ///   Grouping Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Grouping))]
  public bool? Grouping
  {
    get => GetValueProperty<bool>(ref _Grouping, GetBackstageElement()?.Grouping);
    set => UpdateField(ref _Grouping, value);
  }

  private bool? _Grouping;

  /// <summary>
  ///   Ungrouping Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Ungrouping))]
  public bool? Ungrouping
  {
    get => GetValueProperty<bool>(ref _Ungrouping, GetBackstageElement()?.Ungrouping);
    set => UpdateField(ref _Ungrouping, value);
  }

  private bool? _Ungrouping;

  /// <summary>
  ///   Rotation Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Rotation))]
  public bool? Rotation
  {
    get => GetValueProperty<bool>(ref _Rotation, GetBackstageElement()?.Rotation);
    set => UpdateField(ref _Rotation, value);
  }

  private bool? _Rotation;

  /// <summary>
  ///   Cropping Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Cropping))]
  public bool? Cropping
  {
    get => GetValueProperty<bool>(ref _Cropping, GetBackstageElement()?.Cropping);
    set => UpdateField(ref _Cropping, value);
  }

  private bool? _Cropping;

  /// <summary>
  ///   Vertices Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.Verticies))]
  public bool? Verticies
  {
    get => GetValueProperty<bool>(ref _Verticies, GetBackstageElement()?.Verticies);
    set => UpdateField(ref _Verticies, value);
  }

  private bool? _Verticies;

  /// <summary>
  ///   Handles Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.AdjustHandles))]
  public bool? AdjustHandles
  {
    get => GetValueProperty<bool>(ref _AdjustHandles, GetBackstageElement()?.AdjustHandles);
    set => UpdateField(ref _AdjustHandles, value);
  }

  private bool? _AdjustHandles;

  /// <summary>
  ///   Text Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.TextLock))]
  public bool? TextLock
  {
    get => GetValueProperty<bool>(ref _TextLock, GetBackstageElement()?.TextLock);
    set => UpdateField(ref _TextLock, value);
  }

  private bool? _TextLock;

  /// <summary>
  ///   Aspect Ratio Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.AspectRatio))]
  public bool? AspectRatio
  {
    get => GetValueProperty<bool>(ref _AspectRatio, GetBackstageElement()?.AspectRatio);
    set => UpdateField(ref _AspectRatio, value);
  }

  private bool? _AspectRatio;

  /// <summary>
  ///   AutoShape Type Lock
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Lock.ShapeType))]
  public bool? ShapeType
  {
    get => GetValueProperty<bool>(ref _ShapeType, GetBackstageElement()?.ShapeType);
    set => UpdateField(ref _ShapeType, value);
  }

  private bool? _ShapeType;
}