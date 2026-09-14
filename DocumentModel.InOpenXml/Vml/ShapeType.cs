using DocumentFormat.OpenXml.EMMA;

using DocumentModel.Wordprocessing;
using DocumentModel.Wordprocessing.Vml;

namespace DocumentModel.Vml;

/// <summary>
/// Represents a shape template in a VML drawing, providing properties for styling, positioning, behavior, and embedded content.
/// This class enables advanced customization and management of VML shapes, including hyperlinks, CSS references, coordinate space, borders, fill, stroke, shadow, text, image data, and more.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Callout</description></item>
/// <item><description>DocumentModel.Vml.ClipPath</description></item>
/// <item><description>DocumentModel.Vml.Complex</description></item>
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
[OpenXmlType(typeof(DXV.Shapetype))]
[DataContract]
[XmlRoot("ShapeType", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Group))]
[ChildOf(typeof(DMW.EmbeddedObject))]
[ChildOf(typeof(DMW.Picture))]
[ChildOf(typeof(DMWV.PictureBulletBase))]
public partial class ShapeType: ModelElement<DXV.Shapetype>, IEmbeddedObjectContent
{
  /// <summary>
  /// Unique identifier for the shape template.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Shape styling properties, specified as a CSS style string.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Style))]
  public string? Style
  {
    get => GetProperty(ref _Style, GetBackstageObject()?.Style);
    set => SetProperty(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  /// Hyperlink target for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Href))]
  public string? Href
  {
    get => GetProperty(ref _Href, GetBackstageObject()?.Href);
    set => SetProperty(ref _Href, value);
  }
  private string? _Href;

  /// <summary>
  /// Hyperlink display target for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Target))]
  public string? Target
  {
    get => GetProperty(ref _Target, GetBackstageObject()?.Target);
    set => SetProperty(ref _Target, value);
  }
  private string? _Target;

  /// <summary>
  /// CSS class reference for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Class))]
  public string? Class
  {
    get => GetProperty(ref _Class, GetBackstageObject()?.Class);
    set => SetProperty(ref _Class, value);
  }
  private string? _Class;

  /// <summary>
  /// Title of the shape, used for accessibility and tooltips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageObject()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  /// Alternate text for the shape, used for accessibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Alternate))]
  public string? Alternate
  {
    get => GetProperty(ref _Alternate, GetBackstageObject()?.Alternate);
    set => SetProperty(ref _Alternate, value);
  }
  private string? _Alternate;

  /// <summary>
  /// Coordinate space size for the shape, specifying the width and height of the coordinate system.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.CoordinateSize))]
  public string? CoordinateSize
  {
    get => GetProperty(ref _CoordinateSize, GetBackstageObject()?.CoordinateSize);
    set => SetProperty(ref _CoordinateSize, value);
  }
  private string? _CoordinateSize;

  /// <summary>
  /// Coordinate space origin for the shape, specifying the starting point of the coordinate system.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.CoordinateOrigin))]
  public string? CoordinateOrigin
  {
    get => GetProperty(ref _CoordinateOrigin, GetBackstageObject()?.CoordinateOrigin);
    set => SetProperty(ref _CoordinateOrigin, value);
  }
  private string? _CoordinateOrigin;

  /// <summary>
  /// Shape bounding polygon coordinates for text wrapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.WrapCoordinates))]
  public string? WrapCoordinates
  {
    get => GetProperty(ref _WrapCoordinates, GetBackstageObject()?.WrapCoordinates);
    set => SetProperty(ref _WrapCoordinates, value);
  }
  private string? _WrapCoordinates;

  /// <summary>
  /// Indicates whether the shape should be printed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Print))]
  public bool? Print
  {
    get => GetProperty<bool>(ref _Print, GetBackstageObject()?.Print);
    set => SetProperty(ref _Print, value);
  }
  private bool? _Print;

  /// <summary>
  /// Optional string for additional shape data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.OptionalString))]
  public string? OptionalString
  {
    get => GetProperty(ref _OptionalString, GetBackstageObject()?.OptionalString);
    set => SetProperty(ref _OptionalString, value);
  }
  private string? _OptionalString;

  /// <summary>
  /// Indicates whether the shape handle is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Oned))]
  public bool? Oned
  {
    get => GetProperty<bool>(ref _Oned, GetBackstageObject()?.Oned);
    set => SetProperty(ref _Oned, value);
  }
  private bool? _Oned;

  /// <summary>
  /// Regroup ID for the shape, used for grouping shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.RegroupId))]
  public Int64? RegroupId
  {
    get => GetProperty<Int64>(ref _RegroupId, GetBackstageObject()?.RegroupId);
    set => SetProperty(ref _RegroupId, value);
  }
  private Int64? _RegroupId;

  /// <summary>
  /// Indicates whether double-click notification is enabled for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.DoubleClickNotify))]
  public bool? DoubleClickNotify
  {
    get => GetProperty<bool>(ref _DoubleClickNotify, GetBackstageObject()?.DoubleClickNotify);
    set => SetProperty(ref _DoubleClickNotify, value);
  }
  private bool? _DoubleClickNotify;

  /// <summary>
  /// Indicates whether button behavior is enabled for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Button))]
  public bool? Button
  {
    get => GetProperty<bool>(ref _Button, GetBackstageObject()?.Button);
    set => SetProperty(ref _Button, value);
  }
  private bool? _Button;

  /// <summary>
  /// Indicates whether script anchors are hidden for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.UserHidden))]
  public bool? UserHidden
  {
    get => GetProperty<bool>(ref _UserHidden, GetBackstageObject()?.UserHidden);
    set => SetProperty(ref _UserHidden, value);
  }
  private bool? _UserHidden;

  /// <summary>
  /// Indicates whether the shape is a graphical bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Bullet))]
  public bool? Bullet
  {
    get => GetProperty<bool>(ref _Bullet, GetBackstageObject()?.Bullet);
    set => SetProperty(ref _Bullet, value);
  }
  private bool? _Bullet;

  /// <summary>
  /// Indicates whether the shape is a horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Horizontal))]
  public bool? Horizontal
  {
    get => GetProperty<bool>(ref _Horizontal, GetBackstageObject()?.Horizontal);
    set => SetProperty(ref _Horizontal, value);
  }
  private bool? _Horizontal;

  /// <summary>
  /// Indicates whether the horizontal rule is displayed in standard mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.HorizontalStandard))]
  public bool? HorizontalStandard
  {
    get => GetProperty<bool>(ref _HorizontalStandard, GetBackstageObject()?.HorizontalStandard);
    set => SetProperty(ref _HorizontalStandard, value);
  }
  private bool? _HorizontalStandard;

  /// <summary>
  /// Indicates whether 3D shading is applied to the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.HorizontalNoShade))]
  public bool? HorizontalNoShade
  {
    get => GetProperty<bool>(ref _HorizontalNoShade, GetBackstageObject()?.HorizontalNoShade);
    set => SetProperty(ref _HorizontalNoShade, value);
  }
  private bool? _HorizontalNoShade;

  /// <summary>
  /// Length percentage of the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.HorizontalPercentage))]
  public Single? HorizontalPercentage
  {
    get => GetProperty<Single>(ref _HorizontalPercentage, GetBackstageObject()?.HorizontalPercentage);
    set => SetProperty(ref _HorizontalPercentage, value);
  }
  private Single? _HorizontalPercentage;

  /// <summary>
  /// Alignment of the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.HorizontalAlignment))]
  public HorizontalRuleAlignment? HorizontalAlignment
  {
    get => GetProperty<HorizontalRuleAlignment>(ref _HorizontalAlignment, GetBackstageObject()?.HorizontalAlignment);
    set => SetProperty(ref _HorizontalAlignment, value);
  }
  private HorizontalRuleAlignment? _HorizontalAlignment;

  /// <summary>
  /// Indicates whether the shape is allowed in a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.AllowInCell))]
  public bool? AllowInCell
  {
    get => GetProperty<bool>(ref _AllowInCell, GetBackstageObject()?.AllowInCell);
    set => SetProperty(ref _AllowInCell, value);
  }
  private bool? _AllowInCell;

  /// <summary>
  /// Indicates whether shape overlap is allowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.AllowOverlap))]
  public bool? AllowOverlap
  {
    get => GetProperty<bool>(ref _AllowOverlap, GetBackstageObject()?.AllowOverlap);
    set => SetProperty(ref _AllowOverlap, value);
  }
  private bool? _AllowOverlap;

  /// <summary>
  /// Indicates whether the shape exists in the master slide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.UserDrawn))]
  public bool? UserDrawn
  {
    get => GetProperty<bool>(ref _UserDrawn, GetBackstageObject()?.UserDrawn);
    set => SetProperty(ref _UserDrawn, value);
  }
  private bool? _UserDrawn;

  /// <summary>
  /// Top border color of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BorderTopColor))]
  public VmlColor? BorderTopColor
  {
    get => GetProperty<VmlColor>(ref _BorderTopColor, GetBackstageObject()?.BorderTopColor);
    set => SetProperty(ref _BorderTopColor, value);
  }
  private VmlColor? _BorderTopColor;

  /// <summary>
  /// Left border color of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BorderLeftColor))]
  public VmlColor? BorderLeftColor
  {
    get => GetProperty<VmlColor>(ref _BorderLeftColor, GetBackstageObject()?.BorderLeftColor);
    set => SetProperty(ref _BorderLeftColor, value);
  }
  private VmlColor? _BorderLeftColor;

  /// <summary>
  /// Bottom border color of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BorderBottomColor))]
  public VmlColor? BorderBottomColor
  {
    get => GetProperty<VmlColor>(ref _BorderBottomColor, GetBackstageObject()?.BorderBottomColor);
    set => SetProperty(ref _BorderBottomColor, value);
  }
  private VmlColor? _BorderBottomColor;

  /// <summary>
  /// Right border color of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BorderRightColor))]
  public VmlColor? BorderRightColor
  {
    get => GetProperty<VmlColor>(ref _BorderRightColor, GetBackstageObject()?.BorderRightColor);
    set => SetProperty(ref _BorderRightColor, value);
  }
  private VmlColor? _BorderRightColor;

  /// <summary>
  /// Diagram node layout identifier for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.DiagramLayout))]
  public Int64? DiagramLayout
  {
    get => GetProperty<Int64>(ref _DiagramLayout, GetBackstageObject()?.DiagramLayout);
    set => SetProperty(ref _DiagramLayout, value);
  }
  private Int64? _DiagramLayout;

  /// <summary>
  /// Diagram node kind identifier for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.DiagramNodeKind))]
  public Int64? DiagramNodeKind
  {
    get => GetProperty<Int64>(ref _DiagramNodeKind, GetBackstageObject()?.DiagramNodeKind);
    set => SetProperty(ref _DiagramNodeKind, value);
  }
  private Int64? _DiagramNodeKind;

  /// <summary>
  /// Diagram node recent layout identifier for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.DiagramLayoutMostRecentUsed))]
  public Int64? DiagramLayoutMostRecentUsed
  {
    get => GetProperty<Int64>(ref _DiagramLayoutMostRecentUsed, GetBackstageObject()?.DiagramLayoutMostRecentUsed);
    set => SetProperty(ref _DiagramLayoutMostRecentUsed, value);
  }
  private Int64? _DiagramLayoutMostRecentUsed;

  /// <summary>
  /// Text inset mode for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.InsetMode))]
  public InsetMargin? InsetMode
  {
    get => GetProperty<InsetMargin>(ref _InsetMode, GetBackstageObject()?.InsetMode);
    set => SetProperty(ref _InsetMode, value);
  }
  private InsetMargin? _InsetMode;

  /// <summary>
  /// Indicates whether the shape is filled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Filled))]
  public bool? Filled
  {
    get => GetProperty<bool>(ref _Filled, GetBackstageObject()?.Filled);
    set => SetProperty(ref _Filled, value);
  }
  private bool? _Filled;

  /// <summary>
  /// Fill color for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.FillColor))]
  public VmlColor? FillColor
  {
    get => GetProperty<VmlColor>(ref _FillColor, GetBackstageObject()?.FillColor);
    set => SetProperty(ref _FillColor, value);
  }
  private VmlColor? _FillColor;

  /// <summary>
  /// Indicates whether the shape is stroked.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Stroked))]
  public bool? Stroked
  {
    get => GetProperty<bool>(ref _Stroked, GetBackstageObject()?.Stroked);
    set => SetProperty(ref _Stroked, value);
  }
  private bool? _Stroked;

  /// <summary>
  /// Stroke color for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.StrokeColor))]
  public VmlColor? StrokeColor
  {
    get => GetProperty<VmlColor>(ref _StrokeColor, GetBackstageObject()?.StrokeColor);
    set => SetProperty(ref _StrokeColor, value);
  }
  private VmlColor? _StrokeColor;

  /// <summary>
  /// Stroke weight for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.StrokeWeight))]
  public string? StrokeWeight
  {
    get => GetProperty(ref _StrokeWeight, GetBackstageObject()?.StrokeWeight);
    set => SetProperty(ref _StrokeWeight, value);
  }
  private string? _StrokeWeight;

  /// <summary>
  /// Indicates whether the border is inset from the path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.InsetPen))]
  public bool? InsetPen
  {
    get => GetProperty<bool>(ref _InsetPen, GetBackstageObject()?.InsetPen);
    set => SetProperty(ref _InsetPen, value);
  }
  private bool? _InsetPen;

  /// <summary>
  /// Optional number for additional shape data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.OptionalNumber))]
  public Int32? OptionalNumber
  {
    get => GetProperty<int>(ref _OptionalNumber, GetBackstageObject()?.OptionalNumber);
    set => SetProperty(ref _OptionalNumber, value);
  }
  private Int32? _OptionalNumber;

  /// <summary>
  /// Connector type for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.ConnectorType))]
  public ConnectorType? ConnectorType
  {
    get => GetProperty<ConnectorType>(ref _ConnectorType, GetBackstageObject()?.ConnectorType);
    set => SetProperty(ref _ConnectorType, value);
  }
  private ConnectorType? _ConnectorType;

  /// <summary>
  /// Black-and-white mode for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.BlackWhiteMode))]
  public BlackAndWhiteMode? BlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _BlackWhiteMode, GetBackstageObject()?.BlackWhiteMode);
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _BlackWhiteMode;

  /// <summary>
  /// Pure black-and-white mode for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.PureBlackWhiteMode))]
  public BlackAndWhiteMode? PureBlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _PureBlackWhiteMode, GetBackstageObject()?.PureBlackWhiteMode);
    set => SetProperty(ref _PureBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _PureBlackWhiteMode;

  /// <summary>
  /// Normal black-and-white mode for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.NormalBlackWhiteMode))]
  public BlackAndWhiteMode? NormalBlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _NormalBlackWhiteMode, GetBackstageObject()?.NormalBlackWhiteMode);
    set => SetProperty(ref _NormalBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _NormalBlackWhiteMode;

  /// <summary>
  /// Indicates whether a dashed outline is forced for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.ForceDash))]
  public bool? ForceDash
  {
    get => GetProperty<bool>(ref _ForceDash, GetBackstageObject()?.ForceDash);
    set => SetProperty(ref _ForceDash, value);
  }
  private bool? _ForceDash;

  /// <summary>
  /// Indicates whether the shape is an embedded object icon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.OleIcon))]
  public bool? OleIcon
  {
    get => GetProperty<bool>(ref _OleIcon, GetBackstageObject()?.OleIcon);
    set => SetProperty(ref _OleIcon, value);
  }
  private bool? _OleIcon;

  /// <summary>
  /// Indicates whether the shape is an embedded object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Ole))]
  public bool? Ole
  {
    get => GetProperty<bool>(ref _Ole, GetBackstageObject()?.Ole);
    set => SetProperty(ref _Ole, value);
  }
  private bool? _Ole;

  /// <summary>
  /// Indicates whether relative resize is preferred for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.PreferRelative))]
  public bool? PreferRelative
  {
    get => GetProperty<bool>(ref _PreferRelative, GetBackstageObject()?.PreferRelative);
    set => SetProperty(ref _PreferRelative, value);
  }
  private bool? _PreferRelative;

  /// <summary>
  /// Indicates whether the shape should be clipped to the wrapping polygon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.ClipToWrap))]
  public bool? ClipToWrap
  {
    get => GetProperty<bool>(ref _ClipToWrap, GetBackstageObject()?.ClipToWrap);
    set => SetProperty(ref _ClipToWrap, value);
  }
  private bool? _ClipToWrap;

  /// <summary>
  /// Indicates whether clipping is enabled for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Clip))]
  public bool? Clip
  {
    get => GetProperty<bool>(ref _Clip, GetBackstageObject()?.Clip);
    set => SetProperty(ref _Clip, value);
  }
  private bool? _Clip;

  /// <summary>
  /// Adjustment parameters for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Adjustment))]
  public string? Adjustment
  {
    get => GetProperty(ref _Adjustment, GetBackstageObject()?.Adjustment);
    set => SetProperty(ref _Adjustment, value);
  }
  private string? _Adjustment;

  /// <summary>
  /// Edge path for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.EdgePath))]
  public string? EdgePath
  {
    get => GetProperty(ref _EdgePath, GetBackstageObject()?.EdgePath);
    set => SetProperty(ref _EdgePath, value);
  }
  private string? _EdgePath;

  /// <summary>
  /// Master element toggle for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shapetype.Master))]
  public string? Master
  {
    get => GetProperty(ref _Master, GetBackstageObject()?.Master);
    set => SetProperty(ref _Master, value);
  }
  private string? _Master;

  /// <summary>
  /// Path element for the shape, specifying the geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Path))]
  public Path? Path
  {
    get => GetElement<Path?, DXV.Path>(ref _Path, GetBackstageObject());
    set => SetProperty(ref _Path, value);
  }
  private Path? _Path;

  /// <summary>
  /// Formulas element for the shape, specifying calculation formulas.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Formulas))]
  public Formulas? Formulas
  {
    get => GetElement<Formulas?, DXV.Formulas>(ref _Formulas, GetBackstageObject());
    set => SetProperty(ref _Formulas, value);
  }
  private Formulas? _Formulas;

  /// <summary>
  /// Shape handles element for the shape, specifying interactive handles.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.ShapeHandles))]
  public ShapeHandles? ShapeHandles
  {
    get => GetElement<ShapeHandles?, DXV.ShapeHandles>(ref _ShapeHandles, GetBackstageObject());
    set => SetProperty(ref _ShapeHandles, value);
  }
  private ShapeHandles? _ShapeHandles;

  /// <summary>
  /// Fill element for the shape, specifying fill formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Fill))]
  public Fill? Fill
  {
    get => GetElement<Fill?, DXV.Fill>(ref _Fill, GetBackstageObject());
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  /// Stroke element for the shape, specifying stroke formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Stroke))]
  public Stroke? Stroke
  {
    get => GetElement<Stroke?, DXV.Stroke>(ref _Stroke, GetBackstageObject());
    set => SetProperty(ref _Stroke, value);
  }
  private Stroke? _Stroke;

  /// <summary>
  /// Shadow element for the shape, specifying shadow formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Shadow))]
  public Shadow? Shadow
  {
    get => GetElement<Shadow?, DXV.Shadow>(ref _Shadow, GetBackstageObject());
    set => SetProperty(ref _Shadow, value);
  }
  private Shadow? _Shadow;

  /// <summary>
  /// Text box element for the shape, specifying text layout and formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.TextBox))]
  public TextBox? TextBox
  {
    get => GetElement<TextBox?, DXV.TextBox>(ref _TextBox, GetBackstageObject());
    set => SetProperty(ref _TextBox, value);
  }
  private TextBox? _TextBox;

  /// <summary>
  /// Text path element for the shape, specifying text path formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.TextPath))]
  public TextPath? TextPath
  {
    get => GetElement<TextPath?, DXV.TextPath>(ref _TextPath, GetBackstageObject());
    set => SetProperty(ref _TextPath, value);
  }
  private TextPath? _TextPath;

  /// <summary>
  /// Image data element for the shape, specifying embedded image content.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.ImageData))]
  public ImageData? ImageData
  {
    get => GetElement<ImageData?, DXV.ImageData>(ref _ImageData, GetBackstageObject());
    set => SetProperty(ref _ImageData, value);
  }
  private ImageData? _ImageData;

  /// <summary>
  /// Skew element for the shape, specifying skew transformation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Skew))]
  public Skew? Skew
  {
    get => GetElement<Skew?, DXVO.Skew>(ref _Skew, GetBackstageObject());
    set => SetProperty(ref _Skew, value);
  }
  private Skew? _Skew;

  /// <summary>
  /// Extrusion element for the shape, specifying 3D extrusion formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Extrusion))]
  public Extrusion? Extrusion
  {
    get => GetElement<Extrusion?, DXVO.Extrusion>(ref _Extrusion, GetBackstageObject());
    set => SetProperty(ref _Extrusion, value);
  }
  private Extrusion? _Extrusion;

  /// <summary>
  /// Callout element for the shape, specifying callout formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Callout))]
  public Callout? Callout
  {
    get => GetElement<Callout?, DXVO.Callout>(ref _Callout, GetBackstageObject());
    set => SetProperty(ref _Callout, value);
  }
  private Callout? _Callout;

  /// <summary>
  /// Lock element for the shape, specifying locking options.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Lock))]
  public Lock? Lock
  {
    get => GetElement<Lock?, DXVO.Lock>(ref _Lock, GetBackstageObject());
    set => SetProperty(ref _Lock, value);
  }
  private Lock? _Lock;

  /// <summary>
  /// Clip path element for the shape, specifying a custom clipping path.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.ClipPath))]
  public ClipPath? ClipPath
  {
    get => GetElement<ClipPath?, DXVO.ClipPath>(ref _ClipPath, GetBackstageObject());
    set => SetProperty(ref _ClipPath, value);
  }
  private ClipPath? _ClipPath;

  /// <summary>
  /// Signature line element for the shape, specifying digital signature options.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13D.SignatureLine))]
  public SignatureLine? SignatureLine
  {
    get => GetElement<SignatureLine?, DXO13D.SignatureLine>(ref _SignatureLine, GetBackstageObject());
    set => SetProperty(ref _SignatureLine, value);
  }
  private SignatureLine? _SignatureLine;

  /// <summary>
  /// Text wrap element for the shape, specifying text wrapping options.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.TextWrap))]
  public TextWrap? TextWrap
  {
    get => GetElement<TextWrap?, DXVW.TextWrap>(ref _TextWrap, GetBackstageObject());
    set => SetProperty(ref _TextWrap, value);
  }
  private TextWrap? _TextWrap;

  /// <summary>
  /// Indicates whether the shape anchor is locked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.AnchorLock))]
  public bool? AnchorLock
  {
    get => GetElement<bool?, DXVW.AnchorLock>(ref _AnchorLock, GetBackstageObject());
    set => SetProperty(ref _AnchorLock, value);
  }
  private bool? _AnchorLock;

  /// <summary>
  /// Top border type for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.BorderType))]
  public DMWV.Border? TopBorder
  {
    get => GetElement<DMWV.Border?, DXVW.BorderType>(ref _TopBorder, GetBackstageObject());
    set => SetProperty(ref _TopBorder, value);
  }
  private DMWV.Border? _TopBorder;

  /// <summary>
  /// Bottom border type for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.BorderType))]
  public DMWV.Border? BottomBorder
  {
    get => GetElement<DMWV.Border?, DXVW.BorderType>(ref _BottomBorder, GetBackstageObject());
    set => SetProperty(ref _BottomBorder, value);
  }
  private DMWV.Border? _BottomBorder;

  /// <summary>
  /// Left border type for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.BorderType))]
  public DMWV.Border? LeftBorder
  {
    get => GetElement<DMWV.Border?, DXVW.BorderType>(ref _LeftBorder, GetBackstageObject());
    set => SetProperty(ref _LeftBorder, value);
  }
  private DMWV.Border? _LeftBorder;

  /// <summary>
  /// Right border type for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.BorderType))]
  public DMWV.Border? RightBorder
  {
    get => GetElement<DMWV.Border?, DXVW.BorderType>(ref _RightBorder, GetBackstageObject());
    set => SetProperty(ref _RightBorder, value);
  }
  private DMWV.Border? _RightBorder;

  /// <summary>
  /// Complex element for the shape, specifying advanced formatting or behavior.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Complex))]
  public Complex? Complex
  {
    get => GetElement<Complex?, DXVO.Complex>(ref _Complex, GetBackstageObject());
    set => SetProperty(ref _Complex, value);
  }
  private Complex? _Complex;
}
