using DocumentModel.Wordprocessing;
using DocumentModel.Wordprocessing.Vml;

namespace DocumentModel.Vml;
/// <summary>
///   Rounded Rectangle.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Callout</description></item>
/// <item><description>DocumentModel.Vml.ClipPath</description></item>
/// <item><description>DocumentModel.Vml.Extrusion</description></item>
/// <item><description>DocumentModel.Vml.Fill</description></item>
/// <item><description>DocumentModel.Vml.Formulas</description></item>
/// <item><description>DocumentModel.Vml.ImageData</description></item>
/// <item><description>DocumentModel.Vml.Lock</description></item>
/// <item><description>DocumentModel.Vml.Path</description></item>
/// <item><description>DocumentModel.Vml.Shadow</description></item>
/// <item><description>DocumentModel.Vml.ShapeHandles</description></item>
/// <item><description>DocumentModel.Vml.SignatureLine</description></item>
/// <item><description>DocumentModel.Vml.Skew</description></item>
/// <item><description>DocumentModel.Vml.Stroke</description></item>
/// <item><description>DocumentModel.Vml.TextBox</description></item>
/// <item><description>DocumentModel.Vml.TextPath</description></item>
/// <item><description>DocumentModel.Wordprocessing.Vml.TextWrap</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXV.RoundRectangle))]
[DataContract]
[XmlRoot("RoundRectangle", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Group))]
[ChildOf(typeof(DMW.EmbeddedObject))]
[ChildOf(typeof(DMW.Picture))]
[ChildOf(typeof(DMWV.PictureBulletBase))]
public partial class RoundRectangle : VmlElementWithProperties<DXV.RoundRectangle>, IEmbeddedObjectContent
{
  /// <summary>
  ///   Unique identifier for the rounded rectangle element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Id))]
  public string? Id { get => GetProperty(ref _Id); set => SetProperty(ref _Id, value); }
  private string? _Id;

  /// <summary>
  ///   CSS-style formatting properties for the rounded rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Style))]
  public string? Style { get => GetProperty(ref _Style); set => SetProperty(ref _Style, value); }
  private string? _Style;

  /// <summary>
  ///   Target URL for hyperlink associated with the rounded rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Href))]
  public string? Href { get => GetProperty(ref _Href); set => SetProperty(ref _Href, value); }
  private string? _Href;

  /// <summary>
  ///   Target frame or window for hyperlink navigation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Target))]
  public string? Target { get => GetProperty(ref _Target); set => SetProperty(ref _Target, value); }
  private string? _Target;

  /// <summary>
  ///   CSS class name for styling the rounded rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Class))]
  public string? Class { get => GetProperty(ref _Class); set => SetProperty(ref _Class, value); }
  private string? _Class;

  /// <summary>
  ///   Descriptive title for the rounded rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Title))]
  public string? Title { get => GetProperty(ref _Title); set => SetProperty(ref _Title, value); }
  private string? _Title;

  /// <summary>
  ///   Alternative text description for accessibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Alternate))]
  public string? Alternate { get => GetProperty(ref _Alternate); set => SetProperty(ref _Alternate, value); }
  private string? _Alternate;

  /// <summary>
  ///   Dimensions of the coordinate space for shape measurements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.CoordinateSize))]
  public string? CoordinateSize { get => GetProperty(ref _CoordinateSize); set => SetProperty(ref _CoordinateSize, value); }
  private string? _CoordinateSize;

  /// <summary>
  ///   Polygon coordinates defining the text wrapping boundary.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.WrapCoordinates))]
  public string? WrapCoordinates { get => GetProperty(ref _WrapCoordinates); set => SetProperty(ref _WrapCoordinates, value); }
  private string? _WrapCoordinates;

  /// <summary>
  ///   Indicates whether the rounded rectangle should be printed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Print))]
  public bool? Print { get => GetProperty(ref _Print); set => SetProperty(ref _Print, value); }
  private bool? _Print;

  /// <summary>
  ///   Additional optional text associated with the rounded rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.OptionalString))]
  public string? OptionalString { get => GetProperty(ref _OptionalString); set => SetProperty(ref _OptionalString, value); }
  private string? _OptionalString;

  /// <summary>
  ///   Indicates whether the shape uses one-dimensional handles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Oned))]
  public bool? Oned { get => GetProperty(ref _Oned); set => SetProperty(ref _Oned, value); }
  private bool? _Oned;

  /// <summary>
  ///   Identifier for regrouping previously grouped shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.RegroupId))]
  public Int64? RegroupId { get => GetProperty(ref _RegroupId); set => SetProperty(ref _RegroupId, value); }
  private Int64? _RegroupId;

  /// <summary>
  ///   Indicates whether double-click events should be notified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.DoubleClickNotify))]
  public bool? DoubleClickNotify { get => GetProperty(ref _DoubleClickNotify); set => SetProperty(ref _DoubleClickNotify, value); }
  private bool? _DoubleClickNotify;

  /// <summary>
  ///   Indicates whether the shape behaves as a clickable button.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Button))]
  public bool? Button { get => GetProperty(ref _Button); set => SetProperty(ref _Button, value); }
  private bool? _Button;

  /// <summary>
  ///   Indicates whether script anchor elements should be hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.UserHidden))]
  public bool? UserHidden { get => GetProperty(ref _UserHidden); set => SetProperty(ref _UserHidden, value); }
  private bool? _UserHidden;

  /// <summary>
  ///   Indicates whether the shape is used as a graphical bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Bullet))]
  public bool? Bullet { get => GetProperty(ref _Bullet); set => SetProperty(ref _Bullet, value); }
  private bool? _Bullet;

  /// <summary>
  ///   Indicates whether the shape represents a horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Horizontal))]
  public bool? Horizontal { get => GetProperty(ref _Horizontal); set => SetProperty(ref _Horizontal, value); }
  private bool? _Horizontal;

  /// <summary>
  ///   Indicates whether the horizontal rule uses standard display mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.HorizontalStandard))]
  public bool? HorizontalStandard { get => GetProperty(ref _HorizontalStandard); set => SetProperty(ref _HorizontalStandard, value); }
  private bool? _HorizontalStandard;

  /// <summary>
  ///   Indicates whether 3D shading is disabled for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.HorizontalNoShade))]
  public bool? HorizontalNoShade { get => GetProperty(ref _HorizontalNoShade); set => SetProperty(ref _HorizontalNoShade, value); }
  private bool? _HorizontalNoShade;

  /// <summary>
  ///   Percentage of available width for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.HorizontalPercentage))]
  public Single? HorizontalPercentage { get => GetProperty(ref _HorizontalPercentage); set => SetProperty(ref _HorizontalPercentage, value); }
  private Single? _HorizontalPercentage;

  /// <summary>
  ///   Alignment of the horizontal rule within its container.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.HorizontalAlignment))]
  public HorizontalRuleAlignment? HorizontalAlignment { get => GetProperty(ref _HorizontalAlignment); set => SetProperty(ref _HorizontalAlignment, value); }
  private HorizontalRuleAlignment? _HorizontalAlignment;

  /// <summary>
  ///   Indicates whether the shape can be placed inside a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.AllowInCell))]
  public bool? AllowInCell { get => GetProperty(ref _AllowInCell); set => SetProperty(ref _AllowInCell, value); }
  private bool? _AllowInCell;

  /// <summary>
  ///   Indicates whether the shape can overlap other shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.AllowOverlap))]
  public bool? AllowOverlap { get => GetProperty(ref _AllowOverlap); set => SetProperty(ref _AllowOverlap, value); }
  private bool? _AllowOverlap;

  /// <summary>
  ///   Indicates whether the shape was created by the user or exists in a master slide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.UserDrawn))]
  public bool? UserDrawn { get => GetProperty(ref _UserDrawn); set => SetProperty(ref _UserDrawn, value); }
  private bool? _UserDrawn;

  /// <summary>
  ///   Color value for the top border of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.BorderTopColor))]
  public VmlColor? BorderTopColor { get => GetProperty(ref _BorderTopColor); set => SetProperty(ref _BorderTopColor, value); }
  private VmlColor? _BorderTopColor;

  /// <summary>
  ///   Color value for the left border of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.BorderLeftColor))]
  public VmlColor? BorderLeftColor { get => GetProperty(ref _BorderLeftColor); set => SetProperty(ref _BorderLeftColor, value); }
  private VmlColor? _BorderLeftColor;

  /// <summary>
  ///   Color value for the bottom border of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.BorderBottomColor))]
  public VmlColor? BorderBottomColor { get => GetProperty(ref _BorderBottomColor); set => SetProperty(ref _BorderBottomColor, value); }
  private VmlColor? _BorderBottomColor;

  /// <summary>
  ///   Color value for the right border of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.BorderRightColor))]
  public VmlColor? BorderRightColor { get => GetProperty(ref _BorderRightColor); set => SetProperty(ref _BorderRightColor, value); }
  private VmlColor? _BorderRightColor;

  /// <summary>
  ///   Identifier for the layout style of a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.DiagramLayout))]
  public Int64? DiagramLayout { get => GetProperty(ref _DiagramLayout); set => SetProperty(ref _DiagramLayout, value); }
  private Int64? _DiagramLayout;

  /// <summary>
  ///   Unique identifier for a node within a diagram structure.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.DiagramNodeKind))]
  public Int64? DiagramNodeKind { get => GetProperty(ref _DiagramNodeKind); set => SetProperty(ref _DiagramNodeKind, value); }
  private Int64? _DiagramNodeKind;

  /// <summary>
  ///   Identifier for the most recently used layout for a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.DiagramLayoutMostRecentUsed))]
  public Int64? DiagramLayoutMostRecentUsed { get => GetProperty(ref _DiagramLayoutMostRecentUsed); set => SetProperty(ref _DiagramLayoutMostRecentUsed, value); }
  private Int64? _DiagramLayoutMostRecentUsed;

  /// <summary>
  ///   Specifies how text margins are calculated within the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.InsetMode))]
  public InsetMargin? InsetMode { get => GetProperty(ref _InsetMode); set => SetProperty(ref _InsetMode, value); }
  private InsetMargin? _InsetMode;

  /// <summary>
  ///   Indicates whether the shape interior is filled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Filled))]
  public bool? Filled { get => GetProperty(ref _Filled); set => SetProperty(ref _Filled, value); }
  private bool? _Filled;

  /// <summary>
  ///   Primary color used to fill the shape interior.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.FillColor))]
  public VmlColor? FillColor { get => GetProperty(ref _FillColor); set => SetProperty(ref _FillColor, value); }
  private VmlColor? _FillColor;

  /// <summary>
  ///   Indicates whether the shape outline is drawn.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Stroked))]
  public bool? Stroked { get => GetProperty(ref _Stroked); set => SetProperty(ref _Stroked, value); }
  private bool? _Stroked;

  /// <summary>
  ///   Color used for the shape outline stroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.StrokeColor))]
  public VmlColor? StrokeColor { get => GetProperty(ref _StrokeColor); set => SetProperty(ref _StrokeColor, value); }
  private VmlColor? _StrokeColor;

  /// <summary>
  ///   Width of the shape outline stroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.StrokeWeight))]
  public VmlColor? StrokeWeight { get => GetProperty(ref _StrokeWeight); set => SetProperty(ref _StrokeWeight, value); }
  private VmlColor? _StrokeWeight;

  /// <summary>
  ///   Indicates whether the border stroke is drawn inside the shape path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.InsetPen))]
  public bool? InsetPen { get => GetProperty(ref _InsetPen); set => SetProperty(ref _InsetPen, value); }
  private bool? _InsetPen;

  /// <summary>
  ///   Additional optional numeric value associated with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.OptionalNumber))]
  public Int32? OptionalNumber { get => GetProperty(ref _OptionalNumber); set => SetProperty(ref _OptionalNumber, value); }
  private Int32? _OptionalNumber;

  /// <summary>
  ///   Type of connector line used when the shape acts as a connector.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.ConnectorType))]
  public ConnectorType? ConnectorType { get => GetProperty(ref _ConnectorType); set => SetProperty(ref _ConnectorType, value); }
  private ConnectorType? _ConnectorType;

  /// <summary>
  ///   Rendering mode when displaying in black and white.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.BlackWhiteMode))]
  public BlackAndWhiteMode? BlackWhiteMode { get => GetProperty(ref _BlackWhiteMode); set => SetProperty(ref _BlackWhiteMode, value); }
  private BlackAndWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   Rendering mode when displaying in pure black and white (no grayscale).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.PureBlackWhiteMode))]
  public BlackAndWhiteMode? PureBlackWhiteMode { get => GetProperty(ref _PureBlackWhiteMode); set => SetProperty(ref _PureBlackWhiteMode, value); }
  private BlackAndWhiteMode? _PureBlackWhiteMode;

  /// <summary>
  ///   Rendering mode when displaying in normal black and white with grayscale.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.NormalBlackWhiteMode))]
  public BlackAndWhiteMode? NormalBlackWhiteMode { get => GetProperty(ref _NormalBlackWhiteMode); set => SetProperty(ref _NormalBlackWhiteMode, value); }
  private BlackAndWhiteMode? _NormalBlackWhiteMode;

  /// <summary>
  ///   Indicates whether the outline stroke is forced to be dashed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.ForceDash))]
  public bool? ForceDash { get => GetProperty(ref _ForceDash); set => SetProperty(ref _ForceDash, value); }
  private bool? _ForceDash;

  /// <summary>
  ///   Indicates whether the embedded object is displayed as an icon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.OleIcon))]
  public TSBoolean? OleIcon { get => GetProperty(ref _OleIcon); set => SetProperty(ref _OleIcon, value); }
  private TSBoolean? _OleIcon;

  /// <summary>
  ///   Indicates whether the shape contains an embedded OLE object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Ole))]
  public TSBoolean? Ole { get => GetProperty(ref _Ole); set => SetProperty(ref _Ole, value); }
  private TSBoolean? _Ole;

  /// <summary>
  ///   Indicates whether the shape prefers relative resizing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.PreferRelative))]
  public bool? PreferRelative { get => GetProperty(ref _PreferRelative); set => SetProperty(ref _PreferRelative, value); }
  private bool? _PreferRelative;

  /// <summary>
  ///   Indicates whether the shape is clipped to the text wrapping polygon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.ClipToWrap))]
  public bool? ClipToWrap { get => GetProperty(ref _ClipToWrap); set => SetProperty(ref _ClipToWrap, value); }
  private bool? _ClipToWrap;

  /// <summary>
  ///   Indicates whether rendering of the shape is clipped to its boundaries.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Clip))]
  public bool? Clip { get => GetProperty(ref _Clip); set => SetProperty(ref _Clip, value); }
  private bool? _Clip;

  /// <summary>
  ///   Base64-encoded binary package data embedded within the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.Gfxdata))]
  public Base64Binary? GfxData { get => GetProperty(ref _GfxData); set => SetProperty(ref _GfxData, value); }
  private Base64Binary? _GfxData;

  /// <summary>
  ///   Radius of the rounded corners as a percentage of the smaller dimension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.RoundRectangle.ArcSize))]
  public string? ArcSize { get => GetProperty(ref _ArcSize); set => SetProperty(ref _ArcSize, value); }
  private string? _ArcSize;

}