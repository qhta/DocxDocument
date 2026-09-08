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
  public string? Id { get => _Id; set => UpdateField(ref _Id, value); }
  private string? _Id;

  /// <summary>
  ///   CSS-style formatting properties for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Style))]
  public string? Style { get => _Style; set => UpdateField(ref _Style, value); }
  private string? _Style;

  /// <summary>
  ///   Target URL for hyperlink associated with the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Href))]
  public string? Href { get => _Href; set => UpdateField(ref _Href, value); }
  private string? _Href;

  /// <summary>
  ///   Target frame or window for hyperlink navigation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Target))]
  public string? Target { get => _Target; set => UpdateField(ref _Target, value); }
  private string? _Target;

  /// <summary>
  ///   CSS class name for styling the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Class))]
  public string? Class { get => _Class; set => UpdateField(ref _Class, value); }
  private string? _Class;

  /// <summary>
  ///   Descriptive title for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Title))]
  public string? Title { get => _Title; set => UpdateField(ref _Title, value); }
  private string? _Title;

  /// <summary>
  ///   Alternative text description for accessibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Alternate))]
  public string? Alternate { get => _Alternate; set => UpdateField(ref _Alternate, value); }
  private string? _Alternate;

  /// <summary>
  ///   Dimensions of the coordinate space for shape measurements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.CoordinateSize))]
  public string? CoordinateSize { get => _CoordinateSize; set => UpdateField(ref _CoordinateSize, value); }
  private string? _CoordinateSize;

  /// <summary>
  ///   Origin point of the coordinate system for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.CoordinateOrigin))]
  public string? CoordinateOrigin { get => _CoordinateOrigin; set => UpdateField(ref _CoordinateOrigin, value); }
  private string? _CoordinateOrigin;

  /// <summary>
  ///   Polygon coordinates defining the text wrapping boundary.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.WrapCoordinates))]
  public string? WrapCoordinates { get => _WrapCoordinates; set => UpdateField(ref _WrapCoordinates, value); }
  private string? _WrapCoordinates;

  /// <summary>
  ///   Indicates whether the group should be printed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Print))]
  public bool? Print { get => _Print; set => UpdateField(ref _Print, value); }
  private bool? _Print;

  /// <summary>
  ///   Optional string for additional group data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.OptionalString))]
  public string? OptionalString { get => _OptionalString; set => UpdateField(ref _OptionalString, value); }
  private string? _OptionalString;

  /// <summary>
  ///   Indicates whether the group uses one-dimensional handles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Oned))]
  public bool? Oned { get => _Oned; set => UpdateField(ref _Oned, value); }
  private bool? _Oned;

  /// <summary>
  ///   Identifier for regrouping previously grouped shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.RegroupId))]
  public Int64? RegroupId { get => _RegroupId; set => UpdateField(ref _RegroupId, value); }
  private Int64? _RegroupId;

  /// <summary>
  ///   Indicates whether double-click events should be notified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DoubleClickNotify))]
  public bool? DoubleClickNotify { get => _DoubleClickNotify; set => UpdateField(ref _DoubleClickNotify, value); }
  private bool? _DoubleClickNotify;

  /// <summary>
  ///   Indicates whether the group behaves as a clickable button.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Button))]
  public bool? Button { get => _Button; set => UpdateField(ref _Button, value); }
  private bool? _Button;

  /// <summary>
  ///   Indicates whether script anchor elements should be hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.UserHidden))]
  public bool? UserHidden { get => _UserHidden; set => UpdateField(ref _UserHidden, value); }
  private bool? _UserHidden;

  /// <summary>
  ///   Indicates whether the group is used as a graphical bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Bullet))]
  public bool? Bullet { get => _Bullet; set => UpdateField(ref _Bullet, value); }
  private bool? _Bullet;

  /// <summary>
  ///   Indicates whether the group represents a horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Horizontal))]
  public bool? Horizontal { get => _Horizontal; set => UpdateField(ref _Horizontal, value); }
  private bool? _Horizontal;

  /// <summary>
  ///   Indicates whether the horizontal rule uses standard display mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalStandard))]
  public bool? HorizontalStandard { get => _HorizontalStandard; set => UpdateField(ref _HorizontalStandard, value); }
  private bool? _HorizontalStandard;

  /// <summary>
  ///   Indicates whether 3D shading is disabled for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalNoShade))]
  public bool? HorizontalNoShade { get => _HorizontalNoShade; set => UpdateField(ref _HorizontalNoShade, value); }
  private bool? _HorizontalNoShade;

  /// <summary>
  ///   Percentage of available width for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalPercentage))]
  public Single? HorizontalPercentage { get => _HorizontalPercentage; set => UpdateField(ref _HorizontalPercentage, value); }
  private Single? _HorizontalPercentage;

  /// <summary>
  ///   Alignment of the horizontal rule within its container.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalAlignment))]
  public HorizontalRuleAlignment? HorizontalAlignment { get => _HorizontalAlignment; set => UpdateField(ref _HorizontalAlignment, value); }
  private HorizontalRuleAlignment? _HorizontalAlignment;

  /// <summary>
  ///   Indicates whether the group can be placed inside a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.AllowInCell))]
  public bool? AllowInCell { get => _AllowInCell; set => UpdateField(ref _AllowInCell, value); }
  private bool? _AllowInCell;

  /// <summary>
  ///   Indicates whether the group can overlap other shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.AllowOverlap))]
  public bool? AllowOverlap { get => _AllowOverlap; set => UpdateField(ref _AllowOverlap, value); }
  private bool? _AllowOverlap;

  /// <summary>
  ///   Indicates whether the group was created by the user or exists in a master slide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.UserDrawn))]
  public bool? UserDrawn { get => _UserDrawn; set => UpdateField(ref _UserDrawn, value); }
  private bool? _UserDrawn;

  /// <summary>
  ///   Identifier for the layout style of a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DiagramLayout))]
  public Int64? DiagramLayout { get => _DiagramLayout; set => UpdateField(ref _DiagramLayout, value); }
  private Int64? _DiagramLayout;

  /// <summary>
  ///   Unique identifier for a node within a diagram structure.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DiagramNodeKind))]
  public Int64? DiagramNodeKind { get => _DiagramNodeKind; set => UpdateField(ref _DiagramNodeKind, value); }
  private Int64? _DiagramNodeKind;

  /// <summary>
  ///   Identifier for the most recently used layout for a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DiagramLayoutMostRecentUsed))]
  public Int64? DiagramLayoutMostRecentUsed { get => _DiagramLayoutMostRecentUsed; set => UpdateField(ref _DiagramLayoutMostRecentUsed, value); }
  private Int64? _DiagramLayoutMostRecentUsed;

  /// <summary>
  ///   Specifies how text margins are calculated within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.InsetMode))]
  public InsetMargin? InsetMode { get => _InsetMode; set => UpdateField(ref _InsetMode, value); }
  private InsetMargin? _InsetMode;

  /// <summary>
  ///   Base64-encoded binary package data embedded within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Gfxdata))]
  public Base64Binary? GfxData { get => _GfxData; set => UpdateField(ref _GfxData, value); }
  private Base64Binary? _GfxData;

  /// <summary>
  ///   Specifies the group diagram type for editing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.EditAs))]
  public EditAs? EditAs { get => _EditAs; set => UpdateField(ref _EditAs, value); }
  private EditAs? _EditAs;

  /// <summary>
  ///   Table property settings for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.TableProperties))]
  public string? TableProperties { get => _TableProperties; set => UpdateField(ref _TableProperties, value); }
  private string? _TableProperties;

  /// <summary>
  ///   Table row height limits for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.TableLimits))]
  public string? TableLimits { get => _TableLimits; set => UpdateField(ref _TableLimits, value); }
  private string? _TableLimits;

  /// <summary>
  ///   Nested group element within this group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Group))]
  public Group? ChildGroup { get => _ChildGroup; set => UpdateField(ref _ChildGroup, value); }
  private Group? _ChildGroup;

  /// <summary>
  ///   Shape element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Shape))]
  public Shape? Shape { get => _Shape; set => UpdateField(ref _Shape, value); }
  private Shape? _Shape;

  /// <summary>
  ///   Shape type definition for the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Shapetype))]
  public ShapeType? ShapeType { get => _ShapeType; set => UpdateField(ref _ShapeType, value); }
  private ShapeType? _ShapeType;

  /// <summary>
  ///   Arc element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Arc))]
  public Arc? Arc { get => _Arc; set => UpdateField(ref _Arc, value); }
  private Arc? _Arc;

  /// <summary>
  ///   Curve element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Curve))]
  public Curve? Curve { get => _Curve; set => UpdateField(ref _Curve, value); }
  private Curve? _Curve;

  /// <summary>
  ///   Image file element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.ImageFile))]
  public ImageFile? ImageFile { get => _ImageFile; set => UpdateField(ref _ImageFile, value); }
  private ImageFile? _ImageFile;

  /// <summary>
  ///   Distance element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Line))]
  public Line? Line { get => _Line; set => UpdateField(ref _Line, value); }
  private Line? _Line;

  /// <summary>
  ///   Oval element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Oval))]
  public Oval? Oval { get => _Oval; set => UpdateField(ref _Oval, value); }
  private Oval? _Oval;

  /// <summary>
  ///   Polyline element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.PolyLine))]
  public PolyLine? PolyLine { get => _PolyLine; set => UpdateField(ref _PolyLine, value); }
  private PolyLine? _PolyLine;

  /// <summary>
  ///   Rectangle element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Rectangle))]
  public Rectangle? Rectangle { get => _Rectangle; set => UpdateField(ref _Rectangle, value); }
  private Rectangle? _Rectangle;

  /// <summary>
  ///   Rounded rectangle element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.RoundRectangle))]
  public RoundRectangle? RoundRectangle { get => _RoundRectangle; set => UpdateField(ref _RoundRectangle, value); }
  private RoundRectangle? _RoundRectangle;

  /// <summary>
  ///   Diagram element contained in the group.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Diagram))]
  public Diagram? Diagram { get => _Diagram; set => UpdateField(ref _Diagram, value); }
  private Diagram? _Diagram;

  /// <summary>
  ///   Contains locking flags that restrict editing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Lock))]
  public Lock? Lock { get => _Lock; set => UpdateField(ref _Lock, value); }
  private Lock? _Lock;

  /// <summary>
  ///   Stores clipping path geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.ClipPath))]
  public ClipPath? ClipPath { get => _ClipPath; set => UpdateField(ref _ClipPath, value); }
  private ClipPath? _ClipPath;

  /// <summary>
  ///   Defines text wrapping behavior.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.TextWrap))]
  public TextWrap? TextWrap { get => _TextWrap; set => UpdateField(ref _TextWrap, value); }
  private TextWrap? _TextWrap;

  /// <summary>
  ///   Indicates whether the group anchor is locked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.AnchorLock))]
  public bool? AnchorLock { get => _AnchorLock; set => UpdateField(ref _AnchorLock, value); }
  private bool? _AnchorLock;
}