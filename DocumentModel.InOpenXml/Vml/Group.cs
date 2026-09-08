using DocumentModel.Wordprocessing;
using DocumentModel.Wordprocessing.Vml;

namespace DocumentModel.Vml;
/// <summary>
///   Shape Group.
/// </summary>
[OpenXmlType(typeof(DXV.Group))]
[DataContract]
[XmlRoot("Group", Namespace = "DocumentModel.Vml")]
public partial class Group : ModelElementCollection<ModelElement, DXV.Group, DX.OpenXmlElement>, IEmbeddedObjectContent
{
  /// <summary>
  ///   Unique identifier for the group element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   CSS-style formatting properties for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Style))]
  public string? Style
  {
    get => GetProperty(ref _Style, GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  ///   Target URL for hyperlink associated with the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Href))]
  public string? Href
  {
    get => GetProperty(ref _Href, GetBackstageElement()?.Href);
    set => UpdateField(ref _Href, value);
  }
  private string? _Href;

  /// <summary>
  ///   Target frame or window for hyperlink navigation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Target))]
  public string? Target
  {
    get => GetProperty(ref _Target, GetBackstageElement()?.Target);
    set => UpdateField(ref _Target, value);
  }
  private string? _Target;

  /// <summary>
  ///   CSS class name for styling the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Class))]
  public string? Class
  {
    get => GetProperty(ref _Class, GetBackstageElement()?.Class);
    set => UpdateField(ref _Class, value);
  }
  private string? _Class;

  /// <summary>
  ///   Descriptive title for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageElement()?.Title);
    set => UpdateField(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   Alternative text description for accessibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Alternate))]
  public string? Alternate
  {
    get => GetProperty(ref _Alternate, GetBackstageElement()?.Alternate);
    set => UpdateField(ref _Alternate, value);
  }
  private string? _Alternate;

  /// <summary>
  ///   Dimensions of the coordinate space for shape measurements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.CoordinateSize))]
  public string? CoordinateSize
  {
    get => GetProperty(ref _CoordinateSize, GetBackstageElement()?.CoordinateSize);
    set => UpdateField(ref _CoordinateSize, value);
  }
  private string? _CoordinateSize;

  /// <summary>
  ///   Origin point of the coordinate system for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.CoordinateOrigin))]
  public string? CoordinateOrigin
  {
    get => GetProperty(ref _CoordinateOrigin, GetBackstageElement()?.CoordinateOrigin);
    set => UpdateField(ref _CoordinateOrigin, value);
  }
  private string? _CoordinateOrigin;

  /// <summary>
  ///   Polygon coordinates defining the text wrapping boundary.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.WrapCoordinates))]
  public string? WrapCoordinates
  {
    get => GetProperty(ref _WrapCoordinates, GetBackstageElement()?.WrapCoordinates);
    set => UpdateField(ref _WrapCoordinates, value);
  }
  private string? _WrapCoordinates;

  /// <summary>
  ///   Indicates whether the group should be printed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Print))]
  public bool? Print
  {
    get => GetProperty(ref _Print, GetBackstageElement()?.Print);
    set => UpdateField(ref _Print, value);
  }
  private bool? _Print;

  /// <summary>
  ///   Optional string for additional group data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.OptionalString))]
  public string? OptionalString
  {
    get => GetProperty(ref _OptionalString, GetBackstageElement()?.OptionalString);
    set => UpdateField(ref _OptionalString, value);
  }
  private string? _OptionalString;

  /// <summary>
  ///   Indicates whether the group uses one-dimensional handles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Oned))]
  public bool? Oned
  {
    get => GetProperty(ref _Oned, GetBackstageElement()?.Oned);
    set => UpdateField(ref _Oned, value);
  }
  private bool? _Oned;

  /// <summary>
  ///   Identifier for regrouping previously grouped shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.RegroupId))]
  public Int64? RegroupId
  {
    get => GetProperty(ref _RegroupId, GetBackstageElement()?.RegroupId);
    set => UpdateField(ref _RegroupId, value);
  }
  private Int64? _RegroupId;

  /// <summary>
  ///   Indicates whether double-click events should be notified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DoubleClickNotify))]
  public bool? DoubleClickNotify
  {
    get => GetProperty(ref _DoubleClickNotify, GetBackstageElement()?.DoubleClickNotify);
    set => UpdateField(ref _DoubleClickNotify, value);
  }
  private bool? _DoubleClickNotify;

  /// <summary>
  ///   Indicates whether the group behaves as a clickable button.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Button))]
  public bool? Button
  {
    get => GetProperty(ref _Button, GetBackstageElement()?.Button);
    set => UpdateField(ref _Button, value);
  }
  private bool? _Button;

  /// <summary>
  ///   Indicates whether script anchor elements should be hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.UserHidden))]
  public bool? UserHidden
  {
    get => GetProperty(ref _UserHidden, GetBackstageElement()?.UserHidden);
    set => UpdateField(ref _UserHidden, value);
  }
  private bool? _UserHidden;

  /// <summary>
  ///   Indicates whether the group is used as a graphical bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Bullet))]
  public bool? Bullet
  {
    get => GetProperty(ref _Bullet, GetBackstageElement()?.Bullet);
    set => UpdateField(ref _Bullet, value);
  }
  private bool? _Bullet;

  /// <summary>
  ///   Indicates whether the group represents a horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Horizontal))]
  public bool? Horizontal
  {
    get => GetProperty(ref _Horizontal, GetBackstageElement()?.Horizontal);
    set => UpdateField(ref _Horizontal, value);
  }
  private bool? _Horizontal;

  /// <summary>
  ///   Indicates whether the horizontal rule uses standard display mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalStandard))]
  public bool? HorizontalStandard
  {
    get => GetProperty(ref _HorizontalStandard, GetBackstageElement()?.HorizontalStandard);
    set => UpdateField(ref _HorizontalStandard, value);
  }
  private bool? _HorizontalStandard;

  /// <summary>
  ///   Indicates whether 3D shading is disabled for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalNoShade))]
  public bool? HorizontalNoShade
  {
    get => GetProperty(ref _HorizontalNoShade, GetBackstageElement()?.HorizontalNoShade);
    set => UpdateField(ref _HorizontalNoShade, value);
  }
  private bool? _HorizontalNoShade;

  /// <summary>
  ///   Percentage of available width for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalPercentage))]
  public Single? HorizontalPercentage
  {
    get => GetProperty(ref _HorizontalPercentage, GetBackstageElement()?.HorizontalPercentage);
    set => UpdateField(ref _HorizontalPercentage, value);
  }
  private Single? _HorizontalPercentage;

  /// <summary>
  ///   Alignment of the horizontal rule within its container.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalAlignment))]
  public HorizontalRuleAlignment? HorizontalAlignment
  {
    get => GetProperty(ref _HorizontalAlignment, GetBackstageElement()?.HorizontalAlignment);
    set => UpdateField(ref _HorizontalAlignment, value);
  }
  private HorizontalRuleAlignment? _HorizontalAlignment;

  /// <summary>
  ///   Indicates whether the group can be placed inside a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.AllowInCell))]
  public bool? AllowInCell
  {
    get => GetProperty(ref _AllowInCell, GetBackstageElement()?.AllowInCell);
    set => UpdateField(ref _AllowInCell, value);
  }
  private bool? _AllowInCell;

  /// <summary>
  ///   Indicates whether the group can overlap other shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.AllowOverlap))]
  public bool? AllowOverlap
  {
    get => GetProperty(ref _AllowOverlap, GetBackstageElement()?.AllowOverlap);
    set => UpdateField(ref _AllowOverlap, value);
  }
  private bool? _AllowOverlap;

  /// <summary>
  ///   Indicates whether the group was created by the user or exists in a master slide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.UserDrawn))]
  public bool? UserDrawn
  {
    get => GetProperty(ref _UserDrawn, GetBackstageElement()?.UserDrawn);
    set => UpdateField(ref _UserDrawn, value);
  }
  private bool? _UserDrawn;

  /// <summary>
  ///   Identifier for the layout style of a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DiagramLayout))]
  public Int64? DiagramLayout
  {
    get => GetProperty(ref _DiagramLayout, GetBackstageElement()?.DiagramLayout);
    set => UpdateField(ref _DiagramLayout, value);
  }
  private Int64? _DiagramLayout;

  /// <summary>
  ///   Unique identifier for a node within a diagram structure.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DiagramNodeKind))]
  public Int64? DiagramNodeKind
  {
    get => GetProperty(ref _DiagramNodeKind, GetBackstageElement()?.DiagramNodeKind);
    set => UpdateField(ref _DiagramNodeKind, value);
  }
  private Int64? _DiagramNodeKind;

  /// <summary>
  ///   Identifier for the most recently used layout for a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DiagramLayoutMostRecentUsed))]
  public Int64? DiagramLayoutMostRecentUsed
  {
    get => GetProperty(ref _DiagramLayoutMostRecentUsed, GetBackstageElement()?.DiagramLayoutMostRecentUsed);
    set => UpdateField(ref _DiagramLayoutMostRecentUsed, value);
  }
  private Int64? _DiagramLayoutMostRecentUsed;

  /// <summary>
  ///   Specifies how text margins are calculated within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.InsetMode))]
  public InsetMargin? InsetMode
  {
    get => GetProperty(ref _InsetMode, GetBackstageElement()?.InsetMode);
    set => UpdateField(ref _InsetMode, value);
  }
  private InsetMargin? _InsetMode;

  /// <summary>
  ///   Base64-encoded binary package data embedded within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Gfxdata))]
  public Base64Binary? GfxData
  {
    get => GetProperty(ref _GfxData, GetBackstageElement()?.Gfxdata);
    set => UpdateField(ref _GfxData, value);
  }
  private Base64Binary? _GfxData;

  /// <summary>
  ///   Specifies the group diagram type for editing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.EditAs))]
  public EditAs? EditAs
  {
    get => GetProperty(ref _EditAs, GetBackstageElement()?.EditAs);
    set => UpdateField(ref _EditAs, value);
  }
  private EditAs? _EditAs;

  /// <summary>
  ///   Table property settings for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.TableProperties))]
  public string? TableProperties
  {
    get => GetProperty(ref _TableProperties, GetBackstageElement()?.TableProperties);
    set => UpdateField(ref _TableProperties, value);
  }
  private string? _TableProperties;

  /// <summary>
  ///   Table row height limits for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.TableLimits))]
  public string? TableLimits
  {
    get => GetProperty(ref _TableLimits, GetBackstageElement()?.TableLimits);
    set => UpdateField(ref _TableLimits, value);
  }
  private string? _TableLimits;

  /// <summary>
  ///   Nested group element within this group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Group))]
  public Group? ChildGroup
  {
    get => GetElement<Group?, DXV.Group>(ref _ChildGroup, GetBackstageElement());
    set => UpdateField(ref _ChildGroup, value);
  }
  private Group? _ChildGroup;

  /// <summary>
  ///   Shape element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Shape))]
  public Shape? Shape
  {
    get => GetElement<Shape?, DXV.Shape>(ref _Shape, GetBackstageElement());
    set => UpdateField(ref _Shape, value);
  }
  private Shape? _Shape;

  /// <summary>
  ///   Shape type definition for the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Shapetype))]
  public ShapeType? ShapeType
  {
    get => GetElement<ShapeType?, DXV.Shapetype>(ref _ShapeType, GetBackstageElement());
    set => UpdateField(ref _ShapeType, value);
  }
  private ShapeType? _ShapeType;

  /// <summary>
  ///   Arc element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Arc))]
  public Arc? Arc
  {
    get => GetElement<Arc?, DXV.Arc>(ref _Arc, GetBackstageElement());
    set => UpdateField(ref _Arc, value);
  }
  private Arc? _Arc;

  /// <summary>
  ///   Curve element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Curve))]
  public Curve? Curve
  {
    get => GetElement<Curve?, DXV.Curve>(ref _Curve, GetBackstageElement());
    set => UpdateField(ref _Curve, value);
  }
  private Curve? _Curve;

  /// <summary>
  ///   Image file element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.ImageFile))]
  public ImageFile? ImageFile
  {
    get => GetElement<ImageFile?, DXV.ImageFile>(ref _ImageFile, GetBackstageElement());
    set => UpdateField(ref _ImageFile, value);
  }
  private ImageFile? _ImageFile;

  /// <summary>
  ///   Distance element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Line))]
  public Line? Line
  {
    get => GetElement<Line?, DXV.Line>(ref _Line, GetBackstageElement());
    set => UpdateField(ref _Line, value);
  }
  private Line? _Line;

  /// <summary>
  ///   Oval element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Oval))]
  public Oval? Oval
  {
    get => GetElement<Oval?, DXV.Oval>(ref _Oval, GetBackstageElement());
    set => UpdateField(ref _Oval, value);
  }
  private Oval? _Oval;

  /// <summary>
  ///   Polyline element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.PolyLine))]
  public PolyLine? PolyLine
  {
    get => GetElement<PolyLine?, DXV.PolyLine>(ref _PolyLine, GetBackstageElement());
    set => UpdateField(ref _PolyLine, value);
  }
  private PolyLine? _PolyLine;

  /// <summary>
  ///   Rectangle element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Rectangle))]
  public Rectangle? Rectangle
  {
    get => GetElement<Rectangle?, DXV.Rectangle>(ref _Rectangle, GetBackstageElement());
    set => UpdateField(ref _Rectangle, value);
  }
  private Rectangle? _Rectangle;

  /// <summary>
  ///   Rounded rectangle element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.RoundRectangle))]
  public RoundRectangle? RoundRectangle
  {
    get => GetElement<RoundRectangle?, DXV.RoundRectangle>(ref _RoundRectangle, GetBackstageElement());
    set => UpdateField(ref _RoundRectangle, value);
  }
  private RoundRectangle? _RoundRectangle;

  /// <summary>
  ///   Diagram element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Diagram))]
  public Diagram? Diagram
  {
    get => GetElement<Diagram?, DXD.Diagram>(ref _Diagram, GetBackstageElement());
    set => UpdateField(ref _Diagram, value);
  }
  private Diagram? _Diagram;

  /// <summary>
  ///   Contains locking flags that restrict editing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Lock))]
  public Lock? Lock
  {
    get => GetElement<Lock?, DXVO.Lock>(ref _Lock, GetBackstageElement());
    set => UpdateField(ref _Lock, value);
  }
  private Lock? _Lock;

  /// <summary>
  ///   Stores clipping path geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.ClipPath))]
  public ClipPath? ClipPath
  {
    get => GetElement<ClipPath?, DXVO.ClipPath>(ref _ClipPath, GetBackstageElement());
    set => UpdateField(ref _ClipPath, value);
  }
  private ClipPath? _ClipPath;

  /// <summary>
  ///   Defines text wrapping behavior.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.TextWrap))]
  public TextWrap? TextWrap
  {
    get => GetElement<TextWrap?, DXVW.TextWrap>(ref _TextWrap, GetBackstageElement());
    set => UpdateField(ref _TextWrap, value);
  }
  private TextWrap? _TextWrap;

  /// <summary>
  ///   Indicates whether the group anchor is locked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.AnchorLock))]
  public bool? AnchorLock
  {
    get => GetElement<bool?, DXVW.AnchorLock>(ref _AnchorLock, GetBackstageElement());
    set => UpdateField(ref _AnchorLock, value);
  }
  private bool? _AnchorLock;
}