using DocumentModel.Wordprocessing;
using DocumentModel.Wordprocessing.Vml;

namespace DocumentModel.Vml;

/// <summary>
///   Shape Definition.
/// </summary>
[OpenXmlType(typeof(DXV.Shape))]
[DataContract]
[XmlRoot("Shape", Namespace = "DocumentModel.Vml")]
public partial class Shape: ModelElement<DXV.Shape>, IEmbeddedObjectContent
{
  /// <summary>
  ///   Unique identifier for the shape element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   CSS-style formatting properties for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Style))]
  public string? Style
  {
    get => GetProperty(ref _Style, GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  ///   Target URL for hyperlink associated with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Href))]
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
  [OpenXmlProperty(nameof(DXV.Shape.Target))]
  public string? Target
  {
    get => GetProperty(ref _Target, GetBackstageElement()?.Target);
    set => UpdateField(ref _Target, value);
  }
  private string? _Target;

  /// <summary>
  ///   CSS class name for styling the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Class))]
  public string? Class
  {
    get => GetProperty(ref _Class, GetBackstageElement()?.Class);
    set => UpdateField(ref _Class, value);
  }
  private string? _Class;

  /// <summary>
  ///   Descriptive title for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Title))]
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
  [OpenXmlProperty(nameof(DXV.Shape.Alternate))]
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
  [OpenXmlProperty(nameof(DXV.Shape.CoordinateSize))]
  public string? CoordinateSize
  {
    get => GetProperty(ref _CoordinateSize, GetBackstageElement()?.CoordinateSize);
    set => UpdateField(ref _CoordinateSize, value);
  }
  private string? _CoordinateSize;

  /// <summary>
  ///   Origin point of the coordinate system for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.CoordinateOrigin))]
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
  [OpenXmlProperty(nameof(DXV.Shape.WrapCoordinates))]
  public string? WrapCoordinates
  {
    get => GetProperty(ref _WrapCoordinates, GetBackstageElement()?.WrapCoordinates);
    set => UpdateField(ref _WrapCoordinates, value);
  }
  private string? _WrapCoordinates;

  /// <summary>
  ///   Indicates whether the shape should be printed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Print))]
  public bool? Print
  {
    get => GetProperty<bool>(ref _Print, GetBackstageElement()?.Print);
    set => UpdateField(ref _Print, value);
  }
  private bool? _Print;

  /// <summary>
  ///   Additional optional text associated with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.OptionalString))]
  public string? OptionalString
  {
    get => GetProperty(ref _OptionalString, GetBackstageElement()?.OptionalString);
    set => UpdateField(ref _OptionalString, value);
  }
  private string? _OptionalString;

  /// <summary>
  ///   Indicates whether the shape uses one-dimensional handles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Oned))]
  public bool? Oned
  {
    get => GetProperty<bool>(ref _Oned, GetBackstageElement()?.Oned);
    set => UpdateField(ref _Oned, value);
  }
  private bool? _Oned;

  /// <summary>
  ///   Identifier for regrouping previously grouped shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.RegroupId))]
  public Int64? RegroupId
  {
    get => GetProperty<Int64>(ref _RegroupId, GetBackstageElement()?.RegroupId);
    set => UpdateField(ref _RegroupId, value);
  }
  private Int64? _RegroupId;

  /// <summary>
  ///   Indicates whether double-click events should be notified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.DoubleClickNotify))]
  public bool? DoubleClickNotify
  {
    get => GetProperty<bool>(ref _DoubleClickNotify, GetBackstageElement()?.DoubleClickNotify);
    set => UpdateField(ref _DoubleClickNotify, value);
  }
  private bool? _DoubleClickNotify;

  /// <summary>
  ///   Indicates whether the shape behaves as a clickable button.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Button))]
  public bool? Button
  {
    get => GetProperty<bool>(ref _Button, GetBackstageElement()?.Button);
    set => UpdateField(ref _Button, value);
  }
  private bool? _Button;

  /// <summary>
  ///   Indicates whether script anchor elements should be hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.UserHidden))]
  public bool? UserHidden
  {
    get => GetProperty<bool>(ref _UserHidden, GetBackstageElement()?.UserHidden);
    set => UpdateField(ref _UserHidden, value);
  }
  private bool? _UserHidden;

  /// <summary>
  ///   Indicates whether the shape is used as a graphical bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Bullet))]
  public bool? Bullet
  {
    get => GetProperty<bool>(ref _Bullet, GetBackstageElement()?.Bullet);
    set => UpdateField(ref _Bullet, value);
  }
  private bool? _Bullet;

  /// <summary>
  ///   Indicates whether the shape represents a horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Horizontal))]
  public bool? Horizontal
  {
    get => GetProperty<bool>(ref _Horizontal, GetBackstageElement()?.Horizontal);
    set => UpdateField(ref _Horizontal, value);
  }
  private bool? _Horizontal;

  /// <summary>
  ///   Indicates whether the horizontal rule uses standard display mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.HorizontalStandard))]
  public bool? HorizontalStandard
  {
    get => GetProperty<bool>(ref _HorizontalStandard, GetBackstageElement()?.HorizontalStandard);
    set => UpdateField(ref _HorizontalStandard, value);
  }
  private bool? _HorizontalStandard;

  /// <summary>
  ///   Indicates whether 3D shading is disabled for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.HorizontalNoShade))]
  public bool? HorizontalNoShade
  {
    get => GetProperty<bool>(ref _HorizontalNoShade, GetBackstageElement()?.HorizontalNoShade);
    set => UpdateField(ref _HorizontalNoShade, value);
  }
  private bool? _HorizontalNoShade;

  /// <summary>
  ///   Percentage of available width for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.HorizontalPercentage))]
  public Single? HorizontalPercentage
  {
    get => GetProperty<Single>(ref _HorizontalPercentage, GetBackstageElement()?.HorizontalPercentage);
    set => UpdateField(ref _HorizontalPercentage, value);
  }
  private Single? _HorizontalPercentage;

  /// <summary>
  ///   Alignment of the horizontal rule within its container.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.HorizontalAlignment))]
  public HorizontalRuleAlignment? HorizontalAlignment
  {
    get => GetProperty<HorizontalRuleAlignment>(ref _HorizontalAlignment, GetBackstageElement()?.HorizontalAlignment);
    set => UpdateField(ref _HorizontalAlignment, value);
  }
  private HorizontalRuleAlignment? _HorizontalAlignment;

  /// <summary>
  ///   Indicates whether the shape can be placed inside a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.AllowInCell))]
  public bool? AllowInCell
  {
    get => GetProperty<bool>(ref _AllowInCell, GetBackstageElement()?.AllowInCell);
    set => UpdateField(ref _AllowInCell, value);
  }
  private bool? _AllowInCell;

  /// <summary>
  ///   Indicates whether the shape can overlap other shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.AllowOverlap))]
  public bool? AllowOverlap
  {
    get => GetProperty<bool>(ref _AllowOverlap, GetBackstageElement()?.AllowOverlap);
    set => UpdateField(ref _AllowOverlap, value);
  }
  private bool? _AllowOverlap;

  /// <summary>
  ///   Indicates whether the shape was created by the user or exists in a master slide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.UserDrawn))]
  public bool? UserDrawn
  {
    get => GetProperty<bool>(ref _UserDrawn, GetBackstageElement()?.UserDrawn);
    set => UpdateField(ref _UserDrawn, value);
  }
  private bool? _UserDrawn;

  /// <summary>
  ///   Color value for the top border of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.BorderTopColor))]
  public VmlColor? BorderTopColor
  {
    get => GetProperty<VmlColor>(ref _BorderTopColor, GetBackstageElement()?.BorderTopColor);
    set => UpdateField(ref _BorderTopColor, value);
  }
  private VmlColor? _BorderTopColor;

  /// <summary>
  ///   Color value for the left border of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.BorderLeftColor))]
  public VmlColor? BorderLeftColor
  {
    get => GetProperty<VmlColor>(ref _BorderLeftColor, GetBackstageElement()?.BorderLeftColor);
    set => UpdateField(ref _BorderLeftColor, value);
  }
  private VmlColor? _BorderLeftColor;

  /// <summary>
  ///   Color value for the bottom border of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.BorderBottomColor))]
  public VmlColor? BorderBottomColor
  {
    get => GetProperty<VmlColor>(ref _BorderBottomColor, GetBackstageElement()?.BorderBottomColor);
    set => UpdateField(ref _BorderBottomColor, value);
  }
  private VmlColor? _BorderBottomColor;

  /// <summary>
  ///   Color value for the right border of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.BorderRightColor))]
  public VmlColor? BorderRightColor
  {
    get => GetProperty<VmlColor>(ref _BorderRightColor, GetBackstageElement()?.BorderRightColor);
    set => UpdateField(ref _BorderRightColor, value);
  }
  private VmlColor? _BorderRightColor;

  /// <summary>
  ///   Identifier for the layout style of a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.DiagramLayout))]
  public Int64? DiagramLayout
  {
    get => GetProperty<Int64>(ref _DiagramLayout, GetBackstageElement()?.DiagramLayout);
    set => UpdateField(ref _DiagramLayout, value);
  }
  private Int64? _DiagramLayout;

  /// <summary>
  ///   Unique identifier for a node within a diagram structure.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.DiagramNodeKind))]
  public Int64? DiagramNodeKind
  {
    get => GetProperty<Int64>(ref _DiagramNodeKind, GetBackstageElement()?.DiagramNodeKind);
    set => UpdateField(ref _DiagramNodeKind, value);
  }
  private Int64? _DiagramNodeKind;

  /// <summary>
  ///   Identifier for the most recently used layout for a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.DiagramLayoutMostRecentUsed))]
  public Int64? DiagramLayoutMostRecentUsed
  {
    get => GetProperty<Int64>(ref _DiagramLayoutMostRecentUsed, GetBackstageElement()?.DiagramLayoutMostRecentUsed);
    set => UpdateField(ref _DiagramLayoutMostRecentUsed, value);
  }
  private Int64? _DiagramLayoutMostRecentUsed;

  /// <summary>
  ///   Specifies how text margins are calculated within the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.InsetMode))]
  public InsetMargin? InsetMode
  {
    get => GetProperty<InsetMargin>(ref _InsetMode, GetBackstageElement()?.InsetMode);
    set => UpdateField(ref _InsetMode, value);
  }
  private InsetMargin? _InsetMode;

  /// <summary>
  ///   Indicates whether the shape interior is filled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Filled))]
  public bool? Filled
  {
    get => GetProperty<bool>(ref _Filled, GetBackstageElement()?.Filled);
    set => UpdateField(ref _Filled, value);
  }
  private bool? _Filled;

  /// <summary>
  ///   Primary color used to fill the shape interior.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.FillColor))]
  public VmlColor? FillColor
  {
    get => GetProperty<VmlColor>(ref _FillColor, GetBackstageElement()?.FillColor);
    set => UpdateField(ref _FillColor, value);
  }
  private VmlColor? _FillColor;

  /// <summary>
  ///   Indicates whether the shape outline is drawn.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Stroked))]
  public bool? Stroked
  {
    get => GetProperty<bool>(ref _Stroked, GetBackstageElement()?.Stroked);
    set => UpdateField(ref _Stroked, value);
  }
  private bool? _Stroked;

  /// <summary>
  ///   Color used for the shape outline stroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.StrokeColor))]
  public VmlColor? StrokeColor
  {
    get => GetProperty<VmlColor>(ref _StrokeColor, GetBackstageElement()?.StrokeColor);
    set => UpdateField(ref _StrokeColor, value);
  }
  private VmlColor? _StrokeColor;

  /// <summary>
  ///   Width of the shape outline stroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.StrokeWeight))]
  public string? StrokeWeight
  {
    get => GetProperty(ref _StrokeWeight, GetBackstageElement()?.StrokeWeight);
    set => UpdateField(ref _StrokeWeight, value);
  }
  private string? _StrokeWeight;

  /// <summary>
  ///   Indicates whether the border stroke is drawn inside the shape path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.InsetPen))]
  public bool? InsetPen
  {
    get => GetProperty<bool>(ref _InsetPen, GetBackstageElement()?.InsetPen);
    set => UpdateField(ref _InsetPen, value);
  }
  private bool? _InsetPen;

  /// <summary>
  ///   Additional optional numeric value associated with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.OptionalNumber))]
  public Int32? OptionalNumber
  {
    get => GetProperty<int>(ref _OptionalNumber, GetBackstageElement()?.OptionalNumber);
    set => UpdateField(ref _OptionalNumber, value);
  }
  private Int32? _OptionalNumber;

  /// <summary>
  ///   Type of connector line used when the shape acts as a connector.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.ConnectorType))]
  public ConnectorType? ConnectorType
  {
    get => GetProperty<ConnectorType>(ref _ConnectorType, GetBackstageElement()?.ConnectorType);
    set => UpdateField(ref _ConnectorType, value);
  }
  private ConnectorType? _ConnectorType;

  /// <summary>
  ///   Rendering mode when displaying in black and white.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.BlackWhiteMode))]
  public BlackAndWhiteMode? BlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _BlackWhiteMode, GetBackstageElement()?.BlackWhiteMode);
    set => UpdateField(ref _BlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   Rendering mode when displaying in pure black and white (no grayscale).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.PureBlackWhiteMode))]
  public BlackAndWhiteMode? PureBlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _PureBlackWhiteMode, GetBackstageElement()?.PureBlackWhiteMode);
    set => UpdateField(ref _PureBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _PureBlackWhiteMode;

  /// <summary>
  ///   Rendering mode when displaying in normal black and white with grayscale.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.NormalBlackWhiteMode))]
  public BlackAndWhiteMode? NormalBlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _NormalBlackWhiteMode, GetBackstageElement()?.NormalBlackWhiteMode);
    set => UpdateField(ref _NormalBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _NormalBlackWhiteMode;

  /// <summary>
  ///   Indicates whether the outline stroke is forced to be dashed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.ForceDash))]
  public bool? ForceDash
  {
    get => GetProperty<bool>(ref _ForceDash, GetBackstageElement()?.ForceDash);
    set => UpdateField(ref _ForceDash, value);
  }
  private bool? _ForceDash;

  /// <summary>
  ///   Indicates whether the embedded object is displayed as an icon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.OleIcon))]
  public bool? OleIcon
  {
    get => GetProperty<bool>(ref _OleIcon, GetBackstageElement()?.OleIcon);
    set => UpdateField(ref _OleIcon, value);
  }
  private bool? _OleIcon;

  /// <summary>
  ///   Indicates whether the shape contains an embedded OLE object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Ole))]
  public bool? Ole
  {
    get => GetProperty<bool>(ref _Ole, GetBackstageElement()?.Ole);
    set => UpdateField(ref _Ole, value);
  }
  private bool? _Ole;

  /// <summary>
  ///   Indicates whether the shape prefers relative resizing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.PreferRelative))]
  public bool? PreferRelative
  {
    get => GetProperty<bool>(ref _PreferRelative, GetBackstageElement()?.PreferRelative);
    set => UpdateField(ref _PreferRelative, value);
  }
  private bool? _PreferRelative;

  /// <summary>
  ///   Indicates whether the shape is clipped to the text wrapping polygon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.ClipToWrap))]
  public bool? ClipToWrap
  {
    get => GetProperty<bool>(ref _ClipToWrap, GetBackstageElement()?.ClipToWrap);
    set => UpdateField(ref _ClipToWrap, value);
  }
  private bool? _ClipToWrap;

  /// <summary>
  ///   Indicates whether rendering of the shape is clipped to its boundaries.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Clip))]
  public bool? Clip
  {
    get => GetProperty<bool>(ref _Clip, GetBackstageElement()?.Clip);
    set => UpdateField(ref _Clip, value);
  }
  private bool? _Clip;

  /// <summary>
  ///   Reference to a predefined shape type definition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Type))]
  public string? Type
  {
    get => GetProperty(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }
  private string? _Type;

  /// <summary>
  ///   Values for adjustable parameters that modify the shape geometry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.Adjustment))]
  public string? Adjustment
  {
    get => GetProperty(ref _Adjustment, GetBackstageElement()?.Adjustment);
    set => UpdateField(ref _Adjustment, value);
  }
  private string? _Adjustment;

  /// <summary>
  ///   Path definition for the shape edge used in extrusion rendering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.EdgePath))]
  public string? EdgePath
  {
    get => GetProperty(ref _EdgePath, GetBackstageElement()?.EdgePath);
    set => UpdateField(ref _EdgePath, value);
  }
  private string? _EdgePath;

  /// <summary>
  ///   Base64-encoded binary package data embedded within the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.EncodedPackage))]
  public Base64Binary? EncodedPackage
  {
    get => GetProperty<Base64Binary>(ref _EncodedPackage, GetBackstageElement()?.EncodedPackage);
    set => UpdateField(ref _EncodedPackage, value);
  }
  private Base64Binary? _EncodedPackage;

  /// <summary>
  ///   XML representation of mathematical equation content as fallback.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shape.EquationXml))]
  public string? EquationXml
  {
    get => GetProperty(ref _EquationXml, GetBackstageElement()?.EquationXml);
    set => UpdateField(ref _EquationXml, value);
  }
  private string? _EquationXml;

  /// <summary>
  ///   Defines the geometric path instructions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Path))]
  public Path? Path
  {
    get => GetElement<Path?, DXV.Path>(ref _Path, GetBackstageElement());
    set => UpdateField(ref _Path, value);
  }
  private Path? _Path;

  /// <summary>
  ///   Lists formula definitions used by the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Formulas))]
  public Formulas? Formulas
  {
    get => GetElement<Formulas?, DXV.Formulas>(ref _Formulas, GetBackstageElement());
    set => UpdateField(ref _Formulas, value);
  }
  private Formulas? _Formulas;

  /// <summary>
  ///   Specifies available handles for interactive editing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.ShapeHandles))]
  public ShapeHandles? ShapeHandles
  {
    get => GetElement<ShapeHandles?, DXV.ShapeHandles>(ref _ShapeHandles, GetBackstageElement());
    set => UpdateField(ref _ShapeHandles, value);
  }
  private ShapeHandles? _ShapeHandles;

  /// <summary>
  ///   Provides drawing fill settings for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Fill))]
  public Fill? Fill
  {
    get => GetElement<Fill?, DXV.Fill>(ref _Fill, GetBackstageElement());
    set => UpdateField(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   Describes stroke settings for the outline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Stroke))]
  public Stroke? Stroke
  {
    get => GetElement<Stroke?, DXV.Stroke>(ref _Stroke, GetBackstageElement());
    set => UpdateField(ref _Stroke, value);
  }
  private Stroke? _Stroke;

  /// <summary>
  ///   Contains drop shadow properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Shadow))]
  public Shadow? Shadow
  {
    get => GetElement<Shadow?, DXV.Shadow>(ref _Shadow, GetBackstageElement());
    set => UpdateField(ref _Shadow, value);
  }
  private Shadow? _Shadow;

  /// <summary>
  ///   Holds text box content and formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.TextBox))]
  public TextBox? TextBox
  {
    get => GetElement<TextBox?, DXV.TextBox>(ref _TextBox, GetBackstageElement());
    set => UpdateField(ref _TextBox, value);
  }
  private TextBox? _TextBox;

  /// <summary>
  ///   Defines decorative text path rendering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.TextPath))]
  public TextPath? TextPath
  {
    get => GetElement<TextPath?, DXV.TextPath>(ref _TextPath, GetBackstageElement());
    set => UpdateField(ref _TextPath, value);
  }
  private TextPath? _TextPath;

  /// <summary>
  ///   References embedded image data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.ImageData))]
  public ImageData? ImageData
  {
    get => GetElement<ImageData?, DXV.ImageData>(ref _ImageData, GetBackstageElement());
    set => UpdateField(ref _ImageData, value);
  }
  private ImageData? _ImageData;

  /// <summary>
  ///   Specifies skew transformation settings.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Skew))]
  public Skew? Skew
  {
    get => GetElement<Skew?, DXVO.Skew>(ref _Skew, GetBackstageElement());
    set => UpdateField(ref _Skew, value);
  }
  private Skew? _Skew;

  /// <summary>
  ///   Configures extrusion and 3D depth properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Extrusion))]
  public Extrusion? Extrusion
  {
    get => GetElement<Extrusion?, DXVO.Extrusion>(ref _Extrusion, GetBackstageElement());
    set => UpdateField(ref _Extrusion, value);
  }
  private Extrusion? _Extrusion;

  /// <summary>
  ///   Describes callout appearance and behavior.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Callout))]
  public Callout? Callout
  {
    get => GetElement<Callout?, DXVO.Callout>(ref _Callout, GetBackstageElement());
    set => UpdateField(ref _Callout, value);
  }
  private Callout? _Callout;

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
  ///   Represents signature line metadata.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13D.SignatureLine))]
  public SignatureLine? SignatureLine
  {
    get => GetElement<SignatureLine?, DXO13D.SignatureLine>(ref _SignatureLine, GetBackstageElement());
    set => UpdateField(ref _SignatureLine, value);
  }
  private SignatureLine? _SignatureLine;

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
  ///   Indicates whether the shape anchor is locked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.AnchorLock))]
  public bool? AnchorLock
  {
    get => GetElement<bool?, DXVW.AnchorLock>(ref _AnchorLock, GetBackstageElement());
    set => UpdateField(ref _AnchorLock, value);
  }
  private bool? _AnchorLock;

  /// <summary>
  ///   Specifies the top border definition.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.BorderType))]
  public Border? TopBorder
  {
    get => GetElement<Border?, DXVW.BorderType>(ref _TopBorder, GetBackstageElement());
    set => UpdateField(ref _TopBorder, value);
  }
  private Border? _TopBorder;

  /// <summary>
  ///   Specifies the bottom border definition.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.BorderType))]
  public Border? BottomBorder
  {
    get => GetElement<Border?, DXVW.BorderType>(ref _BottomBorder, GetBackstageElement());
    set => UpdateField(ref _BottomBorder, value);
  }
  private Border? _BottomBorder;

  /// <summary>
  ///   Specifies the left border definition.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.BorderType))]
  public Border? LeftBorder
  {
    get => GetElement<Border?, DXVW.BorderType>(ref _LeftBorder, GetBackstageElement());
    set => UpdateField(ref _LeftBorder, value);
  }
  private Border? _LeftBorder;

  /// <summary>
  ///   Specifies the right border definition.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.BorderType))]
  public Border? RightBorder
  {
    get => GetElement<Border?, DXVW.BorderType>(ref _RightBorder, GetBackstageElement());
    set => UpdateField(ref _RightBorder, value);
  }
  private Border? _RightBorder;

  /// <summary>
  ///   Contains ink drawing data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Ink))]
  public Ink? Ink
  {
    get => GetElement<Ink?, DXVO.Ink>(ref _Ink, GetBackstageElement());
    set => UpdateField(ref _Ink, value);
  }
  private Ink? _Ink;
}