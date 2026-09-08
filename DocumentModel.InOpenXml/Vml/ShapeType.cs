using DocumentFormat.OpenXml.EMMA;

using DocumentModel.Wordprocessing;
using DocumentModel.Wordprocessing.Vml;

namespace DocumentModel.Vml;

/// <summary>
/// Represents a shape template in a VML drawing, providing properties for styling, positioning, behavior, and embedded content.
/// This class enables advanced customization and management of VML shapes, including hyperlinks, CSS references, coordinate space, borders, fill, stroke, shadow, text, image data, and more.
/// </summary>
[OpenXmlType(typeof(DXV.Shapetype))]
[DataContract]
[XmlRoot("ShapeType", Namespace = "DocumentModel.Vml")]
public partial class ShapeType: ModelElement<DXV.Shapetype>, IEmbeddedObjectContent
{
  /// <summary>
  /// Unique identifier for the shape template.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Shape styling properties, specified as a CSS style string.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Style))]
  public string? Style
  {
    get => GetProperty(ref _Style, GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  /// Hyperlink target for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Href))]
  public string? Href
  {
    get => GetProperty(ref _Href, GetBackstageElement()?.Href);
    set => UpdateField(ref _Href, value);
  }
  private string? _Href;

  /// <summary>
  /// Hyperlink display target for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Target))]
  public string? Target
  {
    get => GetProperty(ref _Target, GetBackstageElement()?.Target);
    set => UpdateField(ref _Target, value);
  }
  private string? _Target;

  /// <summary>
  /// CSS class reference for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Class))]
  public string? Class
  {
    get => GetProperty(ref _Class, GetBackstageElement()?.Class);
    set => UpdateField(ref _Class, value);
  }
  private string? _Class;

  /// <summary>
  /// Title of the shape, used for accessibility and tooltips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageElement()?.Title);
    set => UpdateField(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  /// Alternate text for the shape, used for accessibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Alternate))]
  public string? Alternate
  {
    get => GetProperty(ref _Alternate, GetBackstageElement()?.Alternate);
    set => UpdateField(ref _Alternate, value);
  }
  private string? _Alternate;

  /// <summary>
  /// Coordinate space size for the shape, specifying the width and height of the coordinate system.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.CoordinateSize))]
  public string? CoordinateSize
  {
    get => GetProperty(ref _CoordinateSize, GetBackstageElement()?.CoordinateSize);
    set => UpdateField(ref _CoordinateSize, value);
  }
  private string? _CoordinateSize;

  /// <summary>
  /// Coordinate space origin for the shape, specifying the starting point of the coordinate system.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.CoordinateOrigin))]
  public string? CoordinateOrigin
  {
    get => GetProperty(ref _CoordinateOrigin, GetBackstageElement()?.CoordinateOrigin);
    set => UpdateField(ref _CoordinateOrigin, value);
  }
  private string? _CoordinateOrigin;

  /// <summary>
  /// Shape bounding polygon coordinates for text wrapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.WrapCoordinates))]
  public string? WrapCoordinates
  {
    get => GetProperty(ref _WrapCoordinates, GetBackstageElement()?.WrapCoordinates);
    set => UpdateField(ref _WrapCoordinates, value);
  }
  private string? _WrapCoordinates;

  /// <summary>
  /// Indicates whether the shape should be printed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Print))]
  public bool? Print
  {
    get => GetProperty<bool>(ref _Print, GetBackstageElement()?.Print);
    set => UpdateField(ref _Print, value);
  }
  private bool? _Print;

  /// <summary>
  /// Optional string for additional shape data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.OptionalString))]
  public string? OptionalString
  {
    get => GetProperty(ref _OptionalString, GetBackstageElement()?.OptionalString);
    set => UpdateField(ref _OptionalString, value);
  }
  private string? _OptionalString;

  /// <summary>
  /// Indicates whether the shape handle is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Oned))]
  public bool? Oned
  {
    get => GetProperty<bool>(ref _Oned, GetBackstageElement()?.Oned);
    set => UpdateField(ref _Oned, value);
  }
  private bool? _Oned;

  /// <summary>
  /// Regroup ID for the shape, used for grouping shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.RegroupId))]
  public Int64? RegroupId
  {
    get => GetProperty<Int64>(ref _RegroupId, GetBackstageElement()?.RegroupId);
    set => UpdateField(ref _RegroupId, value);
  }
  private Int64? _RegroupId;

  /// <summary>
  /// Indicates whether double-click notification is enabled for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.DoubleClickNotify))]
  public bool? DoubleClickNotify
  {
    get => GetProperty<bool>(ref _DoubleClickNotify, GetBackstageElement()?.DoubleClickNotify);
    set => UpdateField(ref _DoubleClickNotify, value);
  }
  private bool? _DoubleClickNotify;

  /// <summary>
  /// Indicates whether button behavior is enabled for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Button))]
  public bool? Button
  {
    get => GetProperty<bool>(ref _Button, GetBackstageElement()?.Button);
    set => UpdateField(ref _Button, value);
  }
  private bool? _Button;

  /// <summary>
  /// Indicates whether script anchors are hidden for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.UserHidden))]
  public bool? UserHidden
  {
    get => GetProperty<bool>(ref _UserHidden, GetBackstageElement()?.UserHidden);
    set => UpdateField(ref _UserHidden, value);
  }
  private bool? _UserHidden;

  /// <summary>
  /// Indicates whether the shape is a graphical bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Bullet))]
  public bool? Bullet
  {
    get => GetProperty<bool>(ref _Bullet, GetBackstageElement()?.Bullet);
    set => UpdateField(ref _Bullet, value);
  }
  private bool? _Bullet;

  /// <summary>
  /// Indicates whether the shape is a horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Horizontal))]
  public bool? Horizontal
  {
    get => GetProperty<bool>(ref _Horizontal, GetBackstageElement()?.Horizontal);
    set => UpdateField(ref _Horizontal, value);
  }
  private bool? _Horizontal;

  /// <summary>
  /// Indicates whether the horizontal rule is displayed in standard mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.HorizontalStandard))]
  public bool? HorizontalStandard
  {
    get => GetProperty<bool>(ref _HorizontalStandard, GetBackstageElement()?.HorizontalStandard);
    set => UpdateField(ref _HorizontalStandard, value);
  }
  private bool? _HorizontalStandard;

  /// <summary>
  /// Indicates whether 3D shading is applied to the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.HorizontalNoShade))]
  public bool? HorizontalNoShade
  {
    get => GetProperty<bool>(ref _HorizontalNoShade, GetBackstageElement()?.HorizontalNoShade);
    set => UpdateField(ref _HorizontalNoShade, value);
  }
  private bool? _HorizontalNoShade;

  /// <summary>
  /// Length percentage of the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.HorizontalPercentage))]
  public Single? HorizontalPercentage
  {
    get => GetProperty<Single>(ref _HorizontalPercentage, GetBackstageElement()?.HorizontalPercentage);
    set => UpdateField(ref _HorizontalPercentage, value);
  }
  private Single? _HorizontalPercentage;

  /// <summary>
  /// Alignment of the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.HorizontalAlignment))]
  public HorizontalRuleAlignment? HorizontalAlignment
  {
    get => GetProperty<HorizontalRuleAlignment>(ref _HorizontalAlignment, GetBackstageElement()?.HorizontalAlignment);
    set => UpdateField(ref _HorizontalAlignment, value);
  }
  private HorizontalRuleAlignment? _HorizontalAlignment;

  /// <summary>
  /// Indicates whether the shape is allowed in a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.AllowInCell))]
  public bool? AllowInCell
  {
    get => GetProperty<bool>(ref _AllowInCell, GetBackstageElement()?.AllowInCell);
    set => UpdateField(ref _AllowInCell, value);
  }
  private bool? _AllowInCell;

  /// <summary>
  /// Indicates whether shape overlap is allowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.AllowOverlap))]
  public bool? AllowOverlap
  {
    get => GetProperty<bool>(ref _AllowOverlap, GetBackstageElement()?.AllowOverlap);
    set => UpdateField(ref _AllowOverlap, value);
  }
  private bool? _AllowOverlap;

  /// <summary>
  /// Indicates whether the shape exists in the master slide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.UserDrawn))]
  public bool? UserDrawn
  {
    get => GetProperty<bool>(ref _UserDrawn, GetBackstageElement()?.UserDrawn);
    set => UpdateField(ref _UserDrawn, value);
  }
  private bool? _UserDrawn;

  /// <summary>
  /// Top border color of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BorderTopColor))]
  public VmlColor? BorderTopColor
  {
    get => GetProperty<VmlColor>(ref _BorderTopColor, GetBackstageElement()?.BorderTopColor);
    set => UpdateField(ref _BorderTopColor, value);
  }
  private VmlColor? _BorderTopColor;

  /// <summary>
  /// Left border color of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BorderLeftColor))]
  public VmlColor? BorderLeftColor
  {
    get => GetProperty<VmlColor>(ref _BorderLeftColor, GetBackstageElement()?.BorderLeftColor);
    set => UpdateField(ref _BorderLeftColor, value);
  }
  private VmlColor? _BorderLeftColor;

  /// <summary>
  /// Bottom border color of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BorderBottomColor))]
  public VmlColor? BorderBottomColor
  {
    get => GetProperty<VmlColor>(ref _BorderBottomColor, GetBackstageElement()?.BorderBottomColor);
    set => UpdateField(ref _BorderBottomColor, value);
  }
  private VmlColor? _BorderBottomColor;

  /// <summary>
  /// Right border color of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BorderRightColor))]
  public VmlColor? BorderRightColor
  {
    get => GetProperty<VmlColor>(ref _BorderRightColor, GetBackstageElement()?.BorderRightColor);
    set => UpdateField(ref _BorderRightColor, value);
  }
  private VmlColor? _BorderRightColor;

  /// <summary>
  /// Diagram node layout identifier for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.DiagramLayout))]
  public Int64? DiagramLayout
  {
    get => GetProperty<Int64>(ref _DiagramLayout, GetBackstageElement()?.DiagramLayout);
    set => UpdateField(ref _DiagramLayout, value);
  }
  private Int64? _DiagramLayout;

  /// <summary>
  /// Diagram node kind identifier for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.DiagramNodeKind))]
  public Int64? DiagramNodeKind
  {
    get => GetProperty<Int64>(ref _DiagramNodeKind, GetBackstageElement()?.DiagramNodeKind);
    set => UpdateField(ref _DiagramNodeKind, value);
  }
  private Int64? _DiagramNodeKind;

  /// <summary>
  /// Diagram node recent layout identifier for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.DiagramLayoutMostRecentUsed))]
  public Int64? DiagramLayoutMostRecentUsed
  {
    get => GetProperty<Int64>(ref _DiagramLayoutMostRecentUsed, GetBackstageElement()?.DiagramLayoutMostRecentUsed);
    set => UpdateField(ref _DiagramLayoutMostRecentUsed, value);
  }
  private Int64? _DiagramLayoutMostRecentUsed;

  /// <summary>
  /// Text inset mode for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.InsetMode))]
  public InsetMargin? InsetMode
  {
    get => GetProperty<InsetMargin>(ref _InsetMode, GetBackstageElement()?.InsetMode);
    set => UpdateField(ref _InsetMode, value);
  }
  private InsetMargin? _InsetMode;

  /// <summary>
  /// Indicates whether the shape is filled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Filled))]
  public bool? Filled
  {
    get => GetProperty<bool>(ref _Filled, GetBackstageElement()?.Filled);
    set => UpdateField(ref _Filled, value);
  }
  private bool? _Filled;

  /// <summary>
  /// Fill color for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.FillColor))]
  public VmlColor? FillColor
  {
    get => GetProperty<VmlColor>(ref _FillColor, GetBackstageElement()?.FillColor);
    set => UpdateField(ref _FillColor, value);
  }
  private VmlColor? _FillColor;

  /// <summary>
  /// Indicates whether the shape is stroked.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Stroked))]
  public bool? Stroked
  {
    get => GetProperty<bool>(ref _Stroked, GetBackstageElement()?.Stroked);
    set => UpdateField(ref _Stroked, value);
  }
  private bool? _Stroked;

  /// <summary>
  /// Stroke color for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.StrokeColor))]
  public VmlColor? StrokeColor
  {
    get => GetProperty<VmlColor>(ref _StrokeColor, GetBackstageElement()?.StrokeColor);
    set => UpdateField(ref _StrokeColor, value);
  }
  private VmlColor? _StrokeColor;

  /// <summary>
  /// Stroke weight for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.StrokeWeight))]
  public string? StrokeWeight
  {
    get => GetProperty(ref _StrokeWeight, GetBackstageElement()?.StrokeWeight);
    set => UpdateField(ref _StrokeWeight, value);
  }
  private string? _StrokeWeight;

  /// <summary>
  /// Indicates whether the border is inset from the path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.InsetPen))]
  public bool? InsetPen
  {
    get => GetProperty<bool>(ref _InsetPen, GetBackstageElement()?.InsetPen);
    set => UpdateField(ref _InsetPen, value);
  }
  private bool? _InsetPen;

  /// <summary>
  /// Optional number for additional shape data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.OptionalNumber))]
  public Int32? OptionalNumber
  {
    get => GetProperty<int>(ref _OptionalNumber, GetBackstageElement()?.OptionalNumber);
    set => UpdateField(ref _OptionalNumber, value);
  }
  private Int32? _OptionalNumber;

  /// <summary>
  /// Connector type for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.ConnectorType))]
  public ConnectorType? ConnectorType
  {
    get => GetProperty<ConnectorType>(ref _ConnectorType, GetBackstageElement()?.ConnectorType);
    set => UpdateField(ref _ConnectorType, value);
  }
  private ConnectorType? _ConnectorType;

  /// <summary>
  /// Black-and-white mode for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BlackWhiteMode))]
  public BlackAndWhiteMode? BlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _BlackWhiteMode, GetBackstageElement()?.BlackWhiteMode);
    set => UpdateField(ref _BlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _BlackWhiteMode;

  /// <summary>
  /// Pure black-and-white mode for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.PureBlackWhiteMode))]
  public BlackAndWhiteMode? PureBlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _PureBlackWhiteMode, GetBackstageElement()?.PureBlackWhiteMode);
    set => UpdateField(ref _PureBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _PureBlackWhiteMode;

  /// <summary>
  /// Normal black-and-white mode for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.NormalBlackWhiteMode))]
  public BlackAndWhiteMode? NormalBlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _NormalBlackWhiteMode, GetBackstageElement()?.NormalBlackWhiteMode);
    set => UpdateField(ref _NormalBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _NormalBlackWhiteMode;

  /// <summary>
  /// Indicates whether a dashed outline is forced for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.ForceDash))]
  public bool? ForceDash
  {
    get => GetProperty<bool>(ref _ForceDash, GetBackstageElement()?.ForceDash);
    set => UpdateField(ref _ForceDash, value);
  }
  private bool? _ForceDash;

  /// <summary>
  /// Indicates whether the shape is an embedded object icon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.OleIcon))]
  public bool? OleIcon
  {
    get => GetProperty<bool>(ref _OleIcon, GetBackstageElement()?.OleIcon);
    set => UpdateField(ref _OleIcon, value);
  }
  private bool? _OleIcon;

  /// <summary>
  /// Indicates whether the shape is an embedded object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Ole))]
  public bool? Ole
  {
    get => GetProperty<bool>(ref _Ole, GetBackstageElement()?.Ole);
    set => UpdateField(ref _Ole, value);
  }
  private bool? _Ole;

  /// <summary>
  /// Indicates whether relative resize is preferred for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.PreferRelative))]
  public bool? PreferRelative
  {
    get => GetProperty<bool>(ref _PreferRelative, GetBackstageElement()?.PreferRelative);
    set => UpdateField(ref _PreferRelative, value);
  }
  private bool? _PreferRelative;

  /// <summary>
  /// Indicates whether the shape should be clipped to the wrapping polygon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.ClipToWrap))]
  public bool? ClipToWrap
  {
    get => GetProperty<bool>(ref _ClipToWrap, GetBackstageElement()?.ClipToWrap);
    set => UpdateField(ref _ClipToWrap, value);
  }
  private bool? _ClipToWrap;

  /// <summary>
  /// Indicates whether clipping is enabled for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Clip))]
  public bool? Clip
  {
    get => GetProperty<bool>(ref _Clip, GetBackstageElement()?.Clip);
    set => UpdateField(ref _Clip, value);
  }
  private bool? _Clip;

  /// <summary>
  /// Adjustment parameters for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Adjustment))]
  public string? Adjustment
  {
    get => GetProperty(ref _Adjustment, GetBackstageElement()?.Adjustment);
    set => UpdateField(ref _Adjustment, value);
  }
  private string? _Adjustment;

  /// <summary>
  /// Edge path for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.EdgePath))]
  public string? EdgePath
  {
    get => GetProperty(ref _EdgePath, GetBackstageElement()?.EdgePath);
    set => UpdateField(ref _EdgePath, value);
  }
  private string? _EdgePath;

  /// <summary>
  /// Master element toggle for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Master))]
  public string? Master
  {
    get => GetProperty(ref _Master, GetBackstageElement()?.Master);
    set => UpdateField(ref _Master, value);
  }
  private string? _Master;

  /// <summary>
  /// Path element for the shape, specifying the geometry.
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
  /// Formulas element for the shape, specifying calculation formulas.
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
  /// Shape handles element for the shape, specifying interactive handles.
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
  /// Fill element for the shape, specifying fill formatting.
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
  /// Stroke element for the shape, specifying stroke formatting.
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
  /// Shadow element for the shape, specifying shadow formatting.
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
  /// Text box element for the shape, specifying text layout and formatting.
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
  /// Text path element for the shape, specifying text path formatting.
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
  /// Image data element for the shape, specifying embedded image content.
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
  /// Skew element for the shape, specifying skew transformation.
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
  /// Extrusion element for the shape, specifying 3D extrusion formatting.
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
  /// Callout element for the shape, specifying callout formatting.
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
  /// Lock element for the shape, specifying locking options.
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
  /// Clip path element for the shape, specifying a custom clipping path.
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
  /// Signature line element for the shape, specifying digital signature options.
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
  /// Text wrap element for the shape, specifying text wrapping options.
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
  /// Indicates whether the shape anchor is locked.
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
  /// Top border type for the shape.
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
  /// Bottom border type for the shape.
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
  /// Left border type for the shape.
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
  /// Right border type for the shape.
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
  /// Complex element for the shape, specifying advanced formatting or behavior.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Complex))]
  public Complex? Complex
  {
    get => GetElement<Complex?, DXVO.Complex>(ref _Complex, GetBackstageElement());
    set => UpdateField(ref _Complex, value);
  }
  private Complex? _Complex;
}