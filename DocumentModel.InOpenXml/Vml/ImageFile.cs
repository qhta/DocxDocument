using DocumentModel.Wordprocessing;
using DocumentModel.Wordprocessing.Vml;

namespace DocumentModel.Vml;
/// <summary>
///   Image File.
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
[OpenXmlType(typeof(DXV.ImageFile))]
[DataContract]
[XmlRoot("ImageFile", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Group))]
[ChildOf(typeof(DMW.EmbeddedObject))]
[ChildOf(typeof(DMW.Picture))]
[ChildOf(typeof(DMWV.PictureBulletBase))]
public partial class ImageFile : ModelElement<DXV.ImageFile>, IEmbeddedObjectContent
{
  /// <summary>
  ///   Unique identifier for the image file element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   CSS-style formatting properties for the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Style))]
  public string? Style
  {
    get => GetProperty(ref _Style, GetBackstageObject()?.Style);
    set => SetProperty(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  ///   Target URL for hyperlink associated with the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Href))]
  public string? Href
  {
    get => GetProperty(ref _Href, GetBackstageObject()?.Href);
    set => SetProperty(ref _Href, value);
  }
  private string? _Href;

  /// <summary>
  ///   Target frame or window for hyperlink navigation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Target))]
  public string? Target
  {
    get => GetProperty(ref _Target, GetBackstageObject()?.Target);
    set => SetProperty(ref _Target, value);
  }
  private string? _Target;

  /// <summary>
  ///   CSS class name for styling the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Class))]
  public string? Class
  {
    get => GetProperty(ref _Class, GetBackstageObject()?.Class);
    set => SetProperty(ref _Class, value);
  }
  private string? _Class;

  /// <summary>
  ///   Descriptive title for the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageObject()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   Alternative text description for accessibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Alternate))]
  public string? Alternate
  {
    get => GetProperty(ref _Alternate, GetBackstageObject()?.Alternate);
    set => SetProperty(ref _Alternate, value);
  }
  private string? _Alternate;

  /// <summary>
  ///   Dimensions of the coordinate space for shape measurements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.CoordinateSize))]
  public string? CoordinateSize
  {
    get => GetProperty(ref _CoordinateSize, GetBackstageObject()?.CoordinateSize);
    set => SetProperty(ref _CoordinateSize, value);
  }
  private string? _CoordinateSize;

  /// <summary>
  ///   Polygon coordinates defining the text wrapping boundary.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.WrapCoordinates))]
  public string? WrapCoordinates
  {
    get => GetProperty(ref _WrapCoordinates, GetBackstageObject()?.WrapCoordinates);
    set => SetProperty(ref _WrapCoordinates, value);
  }
  private string? _WrapCoordinates;

  /// <summary>
  ///   Indicates whether the image file should be printed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Print))]
  public bool? Print
  {
    get => GetProperty(ref _Print, GetBackstageObject()?.Print);
    set => SetProperty(ref _Print, value);
  }
  private bool? _Print;

  /// <summary>
  ///   Additional optional text associated with the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.OptionalString))]
  public string? OptionalString
  {
    get => GetProperty(ref _OptionalString, GetBackstageObject()?.OptionalString);
    set => SetProperty(ref _OptionalString, value);
  }
  private string? _OptionalString;

  /// <summary>
  ///   Indicates whether the shape uses one-dimensional handles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Oned))]
  public bool? Oned
  {
    get => GetProperty(ref _Oned, GetBackstageObject()?.Oned);
    set => SetProperty(ref _Oned, value);
  }
  private bool? _Oned;

  /// <summary>
  ///   Identifier for regrouping previously grouped shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.RegroupId))]
  public Int64? RegroupId
  {
    get => GetProperty(ref _RegroupId, GetBackstageObject()?.RegroupId);
    set => SetProperty(ref _RegroupId, value);
  }
  private Int64? _RegroupId;

  /// <summary>
  ///   Indicates whether double-click events should be notified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.DoubleClickNotify))]
  public bool? DoubleClickNotify
  {
    get => GetProperty(ref _DoubleClickNotify, GetBackstageObject()?.DoubleClickNotify);
    set => SetProperty(ref _DoubleClickNotify, value);
  }
  private bool? _DoubleClickNotify;

  /// <summary>
  ///   Indicates whether the shape behaves as a clickable button.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Button))]
  public bool? Button
  {
    get => GetProperty(ref _Button, GetBackstageObject()?.Button);
    set => SetProperty(ref _Button, value);
  }
  private bool? _Button;

  /// <summary>
  ///   Indicates whether script anchor elements should be hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.UserHidden))]
  public bool? UserHidden
  {
    get => GetProperty(ref _UserHidden, GetBackstageObject()?.UserHidden);
    set => SetProperty(ref _UserHidden, value);
  }
  private bool? _UserHidden;

  /// <summary>
  ///   Indicates whether the shape is used as a graphical bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Bullet))]
  public bool? Bullet
  {
    get => GetProperty(ref _Bullet, GetBackstageObject()?.Bullet);
    set => SetProperty(ref _Bullet, value);
  }
  private bool? _Bullet;

  /// <summary>
  ///   Indicates whether the shape represents a horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Horizontal))]
  public bool? Horizontal
  {
    get => GetProperty(ref _Horizontal, GetBackstageObject()?.Horizontal);
    set => SetProperty(ref _Horizontal, value);
  }
  private bool? _Horizontal;

  /// <summary>
  ///   Indicates whether the horizontal rule uses standard display mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.HorizontalStandard))]
  public bool? HorizontalStandard
  {
    get => GetProperty(ref _HorizontalStandard, GetBackstageObject()?.HorizontalStandard);
    set => SetProperty(ref _HorizontalStandard, value);
  }
  private bool? _HorizontalStandard;

  /// <summary>
  ///   Indicates whether 3D shading is disabled for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.HorizontalNoShade))]
  public bool? HorizontalNoShade
  {
    get => GetProperty(ref _HorizontalNoShade, GetBackstageObject()?.HorizontalNoShade);
    set => SetProperty(ref _HorizontalNoShade, value);
  }
  private bool? _HorizontalNoShade;

  /// <summary>
  ///   Percentage of available width for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.HorizontalPercentage))]
  public Single? HorizontalPercentage
  {
    get => GetProperty(ref _HorizontalPercentage, GetBackstageObject()?.HorizontalPercentage);
    set => SetProperty(ref _HorizontalPercentage, value);
  }
  private Single? _HorizontalPercentage;

  /// <summary>
  ///   Alignment of the horizontal rule within its container.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.HorizontalAlignment))]
  public HorizontalRuleAlignment? HorizontalAlignment
  {
    get => GetProperty(ref _HorizontalAlignment, GetBackstageObject()?.HorizontalAlignment);
    set => SetProperty(ref _HorizontalAlignment, value);
  }
  private HorizontalRuleAlignment? _HorizontalAlignment;

  /// <summary>
  ///   Indicates whether the shape can be placed inside a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.AllowInCell))]
  public bool? AllowInCell
  {
    get => GetProperty(ref _AllowInCell, GetBackstageObject()?.AllowInCell);
    set => SetProperty(ref _AllowInCell, value);
  }
  private bool? _AllowInCell;

  /// <summary>
  ///   Indicates whether the shape can overlap other shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.AllowOverlap))]
  public bool? AllowOverlap
  {
    get => GetProperty(ref _AllowOverlap, GetBackstageObject()?.AllowOverlap);
    set => SetProperty(ref _AllowOverlap, value);
  }
  private bool? _AllowOverlap;

  /// <summary>
  ///   Indicates whether the shape was created by the user or exists in a master slide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.UserDrawn))]
  public bool? UserDrawn
  {
    get => GetProperty(ref _UserDrawn, GetBackstageObject()?.UserDrawn);
    set => SetProperty(ref _UserDrawn, value);
  }
  private bool? _UserDrawn;

  /// <summary>
  ///   Color value for the top border of the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.BorderTopColor))]
  public VmlColor? BorderTopColor
  {
    get => GetProperty(ref _BorderTopColor, GetBackstageObject()?.BorderTopColor);
    set => SetProperty(ref _BorderTopColor, value);
  }
  private VmlColor? _BorderTopColor;

  /// <summary>
  ///   Color value for the left border of the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.BorderLeftColor))]
  public VmlColor? BorderLeftColor
  {
    get => GetProperty(ref _BorderLeftColor, GetBackstageObject()?.BorderLeftColor);
    set => SetProperty(ref _BorderLeftColor, value);
  }
  private VmlColor? _BorderLeftColor;

  /// <summary>
  ///   Color value for the bottom border of the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.BorderBottomColor))]
  public VmlColor? BorderBottomColor
  {
    get => GetProperty(ref _BorderBottomColor, GetBackstageObject()?.BorderBottomColor);
    set => SetProperty(ref _BorderBottomColor, value);
  }
  private VmlColor? _BorderBottomColor;

  /// <summary>
  ///   Color value for the right border of the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.BorderRightColor))]
  public VmlColor? BorderRightColor
  {
    get => GetProperty(ref _BorderRightColor, GetBackstageObject()?.BorderRightColor);
    set => SetProperty(ref _BorderRightColor, value);
  }
  private VmlColor? _BorderRightColor;

  /// <summary>
  ///   Identifier for the layout style of a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.DiagramLayout))]
  public Int64? DiagramLayout
  {
    get => GetProperty(ref _DiagramLayout, GetBackstageObject()?.DiagramLayout);
    set => SetProperty(ref _DiagramLayout, value);
  }
  private Int64? _DiagramLayout;

  /// <summary>
  ///   Unique identifier for a node within a diagram structure.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.DiagramNodeKind))]
  public Int64? DiagramNodeKind
  {
    get => GetProperty(ref _DiagramNodeKind, GetBackstageObject()?.DiagramNodeKind);
    set => SetProperty(ref _DiagramNodeKind, value);
  }
  private Int64? _DiagramNodeKind;

  /// <summary>
  ///   Identifier for the most recently used layout for a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.DiagramLayoutMostRecentUsed))]
  public Int64? DiagramLayoutMostRecentUsed
  {
    get => GetProperty(ref _DiagramLayoutMostRecentUsed, GetBackstageObject()?.DiagramLayoutMostRecentUsed);
    set => SetProperty(ref _DiagramLayoutMostRecentUsed, value);
  }
  private Int64? _DiagramLayoutMostRecentUsed;

  /// <summary>
  ///   Specifies how text margins are calculated within the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.InsetMode))]
  public InsetMargin? InsetMode
  {
    get => GetProperty(ref _InsetMode, GetBackstageObject()?.InsetMode);
    set => SetProperty(ref _InsetMode, value);
  }
  private InsetMargin? _InsetMode;

  /// <summary>
  ///   Indicates whether the image file interior is filled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Filled))]
  public bool? Filled
  {
    get => GetProperty(ref _Filled, GetBackstageObject()?.Filled);
    set => SetProperty(ref _Filled, value);
  }
  private bool? _Filled;

  /// <summary>
  ///   Primary color used to fill the image file interior.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.FillColor))]
  public VmlColor? FillColor
  {
    get => GetProperty(ref _FillColor, GetBackstageObject()?.FillColor);
    set => SetProperty(ref _FillColor, value);
  }
  private VmlColor? _FillColor;

  /// <summary>
  ///   Indicates whether the image file outline is drawn.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Stroked))]
  public bool? Stroked
  {
    get => GetProperty(ref _Stroked, GetBackstageObject()?.Stroked);
    set => SetProperty(ref _Stroked, value);
  }
  private bool? _Stroked;

  /// <summary>
  ///   Color used for the image file outline stroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.StrokeColor))]
  public VmlColor? StrokeColor
  {
    get => GetProperty(ref _StrokeColor, GetBackstageObject()?.StrokeColor);
    set => SetProperty(ref _StrokeColor, value);
  }
  private VmlColor? _StrokeColor;

  /// <summary>
  ///   Width of the image file outline stroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.StrokeWeight))]
  public string? StrokeWeight
  {
    get => GetProperty(ref _StrokeWeight, GetBackstageObject()?.StrokeWeight);
    set => SetProperty(ref _StrokeWeight, value);
  }
  private string? _StrokeWeight;

  /// <summary>
  ///   Indicates whether the border stroke is drawn inside the image file path.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.InsetPen))]
  public bool? InsetPen
  {
    get => GetProperty(ref _InsetPen, GetBackstageObject()?.InsetPen);
    set => SetProperty(ref _InsetPen, value);
  }
  private bool? _InsetPen;

  /// <summary>
  ///   Additional optional numeric value associated with the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.OptionalNumber))]
  public Int32? OptionalNumber
  {
    get => GetProperty(ref _OptionalNumber, GetBackstageObject()?.OptionalNumber);
    set => SetProperty(ref _OptionalNumber, value);
  }
  private Int32? _OptionalNumber;

  /// <summary>
  ///   Type of connector line used when the image file acts as a connector.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.ConnectorType))]
  public ConnectorType? ConnectorType
  {
    get => GetProperty(ref _ConnectorType, GetBackstageObject()?.ConnectorType);
    set => SetProperty(ref _ConnectorType, value);
  }
  private ConnectorType? _ConnectorType;

  /// <summary>
  ///   Rendering mode when displaying in black and white.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.BlackWhiteMode))]
  public BlackAndWhiteMode? BlackWhiteMode
  {
    get => GetProperty(ref _BlackWhiteMode, GetBackstageObject()?.BlackWhiteMode);
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   Rendering mode when displaying in pure black and white (no grayscale).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.PureBlackWhiteMode))]
  public BlackAndWhiteMode? PureBlackWhiteMode
  {
    get => GetProperty(ref _PureBlackWhiteMode, GetBackstageObject()?.PureBlackWhiteMode);
    set => SetProperty(ref _PureBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _PureBlackWhiteMode;

  /// <summary>
  ///   Rendering mode when displaying in normal black and white with grayscale.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.NormalBlackWhiteMode))]
  public BlackAndWhiteMode? NormalBlackWhiteMode
  {
    get => GetProperty(ref _NormalBlackWhiteMode, GetBackstageObject()?.NormalBlackWhiteMode);
    set => SetProperty(ref _NormalBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _NormalBlackWhiteMode;

  /// <summary>
  ///   Indicates whether the outline stroke is forced to be dashed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.ForceDash))]
  public bool? ForceDash
  {
    get => GetProperty(ref _ForceDash, GetBackstageObject()?.ForceDash);
    set => SetProperty(ref _ForceDash, value);
  }
  private bool? _ForceDash;

  /// <summary>
  ///   Indicates whether the embedded object is displayed as an icon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.OleIcon))]
  public bool? OleIcon
  {
    get => GetProperty(ref _OleIcon, GetBackstageObject()?.OleIcon);
    set => SetProperty(ref _OleIcon, value);
  }
  private bool? _OleIcon;

  /// <summary>
  ///   Indicates whether the image file contains an embedded OLE object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Ole))]
  public bool? Ole
  {
    get => GetProperty(ref _Ole, GetBackstageObject()?.Ole);
    set => SetProperty(ref _Ole, value);
  }
  private bool? _Ole;

  /// <summary>
  ///   Indicates whether the image file prefers relative resizing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.PreferRelative))]
  public bool? PreferRelative
  {
    get => GetProperty(ref _PreferRelative, GetBackstageObject()?.PreferRelative);
    set => SetProperty(ref _PreferRelative, value);
  }
  private bool? _PreferRelative;

  /// <summary>
  ///   Indicates whether the image file is clipped to the text wrapping polygon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.ClipToWrap))]
  public bool? ClipToWrap
  {
    get => GetProperty(ref _ClipToWrap, GetBackstageObject()?.ClipToWrap);
    set => SetProperty(ref _ClipToWrap, value);
  }
  private bool? _ClipToWrap;

  /// <summary>
  ///   Indicates whether rendering of the image file is clipped to its boundaries.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Clip))]
  public bool? Clip
  {
    get => GetProperty(ref _Clip, GetBackstageObject()?.Clip);
    set => SetProperty(ref _Clip, value);
  }
  private bool? _Clip;

  /// <summary>
  ///   URI or path to the image source file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Source))]
  public string? Source
  {
    get => GetProperty(ref _Source, GetBackstageObject()?.Source);
    set => SetProperty(ref _Source, value);
  }
  private string? _Source;

  /// <summary>
  ///   Amount to crop from the left edge of the image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.CropLeft))]
  public string? CropLeft
  {
    get => GetProperty(ref _CropLeft, GetBackstageObject()?.CropLeft);
    set => SetProperty(ref _CropLeft, value);
  }
  private string? _CropLeft;

  /// <summary>
  ///   Amount to crop from the top edge of the image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.CropTop))]
  public string? CropTop
  {
    get => GetProperty(ref _CropTop, GetBackstageObject()?.CropTop);
    set => SetProperty(ref _CropTop, value);
  }
  private string? _CropTop;

  /// <summary>
  ///   Amount to crop from the right edge of the image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.CropRight))]
  public string? CropRight
  {
    get => GetProperty(ref _CropRight, GetBackstageObject()?.CropRight);
    set => SetProperty(ref _CropRight, value);
  }
  private string? _CropRight;

  /// <summary>
  ///   Amount to crop from the bottom edge of the image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.CropBottom))]
  public string? CropBottom
  {
    get => GetProperty(ref _CropBottom, GetBackstageObject()?.CropBottom);
    set => SetProperty(ref _CropBottom, value);
  }
  private string? _CropBottom;

  /// <summary>
  ///   Intensity adjustment for the image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Gain))]
  public string? Gain
  {
    get => GetProperty(ref _Gain, GetBackstageObject()?.Gain);
    set => SetProperty(ref _Gain, value);
  }
  private string? _Gain;

  /// <summary>
  ///   Brightness adjustment for the image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.BlackLevel))]
  public string? BlackLevel
  {
    get => GetProperty(ref _BlackLevel, GetBackstageObject()?.BlackLevel);
    set => SetProperty(ref _BlackLevel, value);
  }
  private string? _BlackLevel;

  /// <summary>
  ///   Gamma correction value for the image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Gamma))]
  public string? Gamma
  {
    get => GetProperty(ref _Gamma, GetBackstageObject()?.Gamma);
    set => SetProperty(ref _Gamma, value);
  }
  private string? _Gamma;

  /// <summary>
  ///   Indicates whether the image is displayed in grayscale.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.GrayScale))]
  public Boolean? GrayScale
  {
    get => GetProperty(ref _GrayScale, GetBackstageObject()?.GrayScale);
    set => SetProperty(ref _GrayScale, value);
  }
  private Boolean? _GrayScale;

  /// <summary>
  ///   Indicates whether the image is displayed in bilevel (black and white) mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.BiLevel))]
  public bool? BiLevel
  {
    get => GetProperty(ref _BiLevel, GetBackstageObject()?.BiLevel);
    set => SetProperty(ref _BiLevel, value);
  }
  private bool? _BiLevel;

  /// <summary>
  ///   Base64-encoded binary package data embedded within the image file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageFile.Gfxdata))]
  public Base64Binary? GfxData
  {
    get => GetProperty(ref _GfxData, GetBackstageObject()?.Gfxdata);
    set => SetProperty(ref _GfxData, value);
  }
  private Base64Binary? _GfxData;

  /// <summary>
  ///   Defines the geometric path instructions.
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
  ///   Lists formula definitions used by the image file.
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
  ///   Specifies available handles for interactive editing.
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
  ///   Provides drawing fill settings for the image file.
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
  ///   Describes stroke settings for the outline.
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
  ///   Contains drop shadow properties.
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
  ///   Holds text box content and formatting.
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
  ///   Defines decorative text path rendering.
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
  ///   References embedded image data.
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
  ///   Specifies skew transformation settings.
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
  ///   Configures extrusion and 3D depth properties.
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
  ///   Describes callout appearance and behavior.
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
  ///   Contains locking flags that restrict editing.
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
  ///   Stores clipping path geometry.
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
  ///   Represents signature line metadata.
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
  ///   Defines text wrapping behavior.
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
  ///   Indicates whether the image file anchor is locked.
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
  ///   Specifies the top border definition.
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
  ///   Specifies the bottom border definition.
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
  ///   Specifies the left border definition.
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
  ///   Specifies the right border definition.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.BorderType))]
  public DMWV.Border? RightBorder
  {
    get => GetElement<DMWV.Border?, DXVW.BorderType>(ref _RightBorder, GetBackstageObject());
    set => SetProperty(ref _RightBorder, value);
  }
  private DMWV.Border? _RightBorder;
}
