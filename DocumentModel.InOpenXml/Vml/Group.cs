using DocumentModel.Wordprocessing;
using DocumentModel.Wordprocessing.Vml;

namespace DocumentModel.Vml;
/// <summary>
///   Shape Group.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Arc</description></item>
/// <item><description>DocumentModel.Vml.ClipPath</description></item>
/// <item><description>DocumentModel.Vml.Curve</description></item>
/// <item><description>DocumentModel.Vml.Diagram</description></item>
/// <item><description>DocumentModel.Vml.Group</description></item>
/// <item><description>DocumentModel.Vml.ImageFile</description></item>
/// <item><description>DocumentModel.Vml.Line</description></item>
/// <item><description>DocumentModel.Vml.Lock</description></item>
/// <item><description>DocumentModel.Vml.Oval</description></item>
/// <item><description>DocumentModel.Vml.PolyLine</description></item>
/// <item><description>DocumentModel.Vml.Rectangle</description></item>
/// <item><description>DocumentModel.Vml.RoundRectangle</description></item>
/// <item><description>DocumentModel.Vml.Shape</description></item>
/// <item><description>DocumentModel.Vml.ShapeType</description></item>
/// <item><description>DocumentModel.Wordprocessing.Vml.TextWrap</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXV.Group))]
[DataContract]
[XmlRoot("Group", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Group))]
[ChildOf(typeof(DMW.EmbeddedObject))]
[ChildOf(typeof(DMW.Picture))]
[ChildOf(typeof(DMWV.PictureBulletBase))]
public partial class Group : ModelElementWithItems<DXV.Group>, IEmbeddedObjectContent
{
  /// <summary>
  ///   Unique identifier for the group element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   CSS-style formatting properties for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Style))]
  public string? Style
  {
    get => GetProperty(ref _Style);
    set => SetProperty(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  ///   Target URL for hyperlink associated with the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Href))]
  public string? Href
  {
    get => GetProperty(ref _Href);
    set => SetProperty(ref _Href, value);
  }
  private string? _Href;

  /// <summary>
  ///   Target frame or window for hyperlink navigation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Target))]
  public string? Target
  {
    get => GetProperty(ref _Target);
    set => SetProperty(ref _Target, value);
  }
  private string? _Target;

  /// <summary>
  ///   CSS class name for styling the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Class))]
  public string? Class
  {
    get => GetProperty(ref _Class);
    set => SetProperty(ref _Class, value);
  }
  private string? _Class;

  /// <summary>
  ///   Descriptive title for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   Alternative text description for accessibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Alternate))]
  public string? Alternate
  {
    get => GetProperty(ref _Alternate);
    set => SetProperty(ref _Alternate, value);
  }
  private string? _Alternate;

  /// <summary>
  ///   Dimensions of the coordinate space for shape measurements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.CoordinateSize))]
  public string? CoordinateSize
  {
    get => GetProperty(ref _CoordinateSize);
    set => SetProperty(ref _CoordinateSize, value);
  }
  private string? _CoordinateSize;

  /// <summary>
  ///   Origin point of the coordinate system for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.CoordinateOrigin))]
  public string? CoordinateOrigin
  {
    get => GetProperty(ref _CoordinateOrigin);
    set => SetProperty(ref _CoordinateOrigin, value);
  }
  private string? _CoordinateOrigin;

  /// <summary>
  ///   Polygon coordinates defining the text wrapping boundary.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.WrapCoordinates))]
  public string? WrapCoordinates
  {
    get => GetProperty(ref _WrapCoordinates);
    set => SetProperty(ref _WrapCoordinates, value);
  }
  private string? _WrapCoordinates;

  /// <summary>
  ///   Indicates whether the group should be printed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Print))]
  public bool? Print
  {
    get => GetProperty(ref _Print);
    set => SetProperty(ref _Print, value);
  }
  private bool? _Print;

  /// <summary>
  ///   Optional string for additional group data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.OptionalString))]
  public string? OptionalString
  {
    get => GetProperty(ref _OptionalString);
    set => SetProperty(ref _OptionalString, value);
  }
  private string? _OptionalString;

  /// <summary>
  ///   Indicates whether the group uses one-dimensional handles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Oned))]
  public bool? Oned
  {
    get => GetProperty(ref _Oned);
    set => SetProperty(ref _Oned, value);
  }
  private bool? _Oned;

  /// <summary>
  ///   Identifier for regrouping previously grouped shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.RegroupId))]
  public Int64? RegroupId
  {
    get => GetProperty(ref _RegroupId);
    set => SetProperty(ref _RegroupId, value);
  }
  private Int64? _RegroupId;

  /// <summary>
  ///   Indicates whether double-click events should be notified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DoubleClickNotify))]
  public bool? DoubleClickNotify
  {
    get => GetProperty(ref _DoubleClickNotify);
    set => SetProperty(ref _DoubleClickNotify, value);
  }
  private bool? _DoubleClickNotify;

  /// <summary>
  ///   Indicates whether the group behaves as a clickable button.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Button))]
  public bool? Button
  {
    get => GetProperty(ref _Button);
    set => SetProperty(ref _Button, value);
  }
  private bool? _Button;

  /// <summary>
  ///   Indicates whether script anchor elements should be hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.UserHidden))]
  public bool? UserHidden
  {
    get => GetProperty(ref _UserHidden);
    set => SetProperty(ref _UserHidden, value);
  }
  private bool? _UserHidden;

  /// <summary>
  ///   Indicates whether the group is used as a graphical bullet.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Bullet))]
  public bool? Bullet
  {
    get => GetProperty(ref _Bullet);
    set => SetProperty(ref _Bullet, value);
  }
  private bool? _Bullet;

  /// <summary>
  ///   Indicates whether the group represents a horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Horizontal))]
  public bool? Horizontal
  {
    get => GetProperty(ref _Horizontal);
    set => SetProperty(ref _Horizontal, value);
  }
  private bool? _Horizontal;

  /// <summary>
  ///   Indicates whether the horizontal rule uses standard display mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalStandard))]
  public bool? HorizontalStandard
  {
    get => GetProperty(ref _HorizontalStandard);
    set => SetProperty(ref _HorizontalStandard, value);
  }
  private bool? _HorizontalStandard;

  /// <summary>
  ///   Indicates whether 3D shading is disabled for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalNoShade))]
  public bool? HorizontalNoShade
  {
    get => GetProperty(ref _HorizontalNoShade);
    set => SetProperty(ref _HorizontalNoShade, value);
  }
  private bool? _HorizontalNoShade;

  /// <summary>
  ///   Percentage of available width for the horizontal rule.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalPercentage))]
  public Single? HorizontalPercentage
  {
    get => GetProperty(ref _HorizontalPercentage);
    set => SetProperty(ref _HorizontalPercentage, value);
  }
  private Single? _HorizontalPercentage;

  /// <summary>
  ///   Alignment of the horizontal rule within its container.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.HorizontalAlignment))]
  public HorizontalRuleAlignment? HorizontalAlignment
  {
    get => GetProperty(ref _HorizontalAlignment);
    set => SetProperty(ref _HorizontalAlignment, value);
  }
  private HorizontalRuleAlignment? _HorizontalAlignment;

  /// <summary>
  ///   Indicates whether the group can be placed inside a table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.AllowInCell))]
  public bool? AllowInCell
  {
    get => GetProperty(ref _AllowInCell);
    set => SetProperty(ref _AllowInCell, value);
  }
  private bool? _AllowInCell;

  /// <summary>
  ///   Indicates whether the group can overlap other shapes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.AllowOverlap))]
  public bool? AllowOverlap
  {
    get => GetProperty(ref _AllowOverlap);
    set => SetProperty(ref _AllowOverlap, value);
  }
  private bool? _AllowOverlap;

  /// <summary>
  ///   Indicates whether the group was created by the user or exists in a master slide.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.UserDrawn))]
  public bool? UserDrawn
  {
    get => GetProperty(ref _UserDrawn);
    set => SetProperty(ref _UserDrawn, value);
  }
  private bool? _UserDrawn;

  /// <summary>
  ///   Identifier for the layout style of a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DiagramLayout))]
  public Int64? DiagramLayout
  {
    get => GetProperty(ref _DiagramLayout);
    set => SetProperty(ref _DiagramLayout, value);
  }
  private Int64? _DiagramLayout;

  /// <summary>
  ///   Unique identifier for a node within a diagram structure.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DiagramNodeKind))]
  public Int64? DiagramNodeKind
  {
    get => GetProperty(ref _DiagramNodeKind);
    set => SetProperty(ref _DiagramNodeKind, value);
  }
  private Int64? _DiagramNodeKind;

  /// <summary>
  ///   Identifier for the most recently used layout for a diagram node.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.DiagramLayoutMostRecentUsed))]
  public Int64? DiagramLayoutMostRecentUsed
  {
    get => GetProperty(ref _DiagramLayoutMostRecentUsed);
    set => SetProperty(ref _DiagramLayoutMostRecentUsed, value);
  }
  private Int64? _DiagramLayoutMostRecentUsed;

  /// <summary>
  ///   Specifies how text margins are calculated within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.InsetMode))]
  public InsetMargin? InsetMode
  {
    get => GetProperty(ref _InsetMode);
    set => SetProperty(ref _InsetMode, value);
  }
  private InsetMargin? _InsetMode;

  /// <summary>
  ///   Base64-encoded binary package data embedded within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.Gfxdata))]
  public Base64Binary? GfxData
  {
    get => GetProperty(ref _GfxData);
    set => SetProperty(ref _GfxData, value);
  }
  private Base64Binary? _GfxData;

  /// <summary>
  ///   Specifies the group diagram type for editing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.EditAs))]
  public EditAs? EditAs
  {
    get => GetProperty(ref _EditAs);
    set => SetProperty(ref _EditAs, value);
  }
  private EditAs? _EditAs;

  /// <summary>
  ///   Table property settings for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.TableProperties))]
  public string? TableProperties
  {
    get => GetProperty(ref _TableProperties);
    set => SetProperty(ref _TableProperties, value);
  }
  private string? _TableProperties;

  /// <summary>
  ///   Table row height limits for the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Group.TableLimits))]
  public string? TableLimits
  {
    get => GetProperty(ref _TableLimits);
    set => SetProperty(ref _TableLimits, value);
  }
  private string? _TableLimits;

  
  /// <summary>
  ///   Contains locking flags that restrict editing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVO.Lock))]
  public Lock? Lock
  {
    get => GetProperty(ref _Lock);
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
    get => GetProperty(ref _ClipPath);
    set => SetProperty(ref _ClipPath, value);
  }
  private ClipPath? _ClipPath;

  /// <summary>
  ///   Defines text wrapping behavior.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.TextWrap))]
  public TextWrap? TextWrap
  {
    get => GetProperty(ref _TextWrap);
    set => SetProperty(ref _TextWrap, value);
  }
  private TextWrap? _TextWrap;

  /// <summary>
  ///   Indicates whether the group anchor is locked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXVW.AnchorLock))]
  public bool? AnchorLock
  {
    get => GetProperty(ref _AnchorLock);
    set => SetProperty(ref _AnchorLock, value);
  }
  private bool? _AnchorLock;

  /// <summary>
  /// Identifier for the anchor.
  /// </summary>
  [DataMember]
  [OpenXmlAttribute("w14:anchorId")]
  public HexBinary? AnchorId
  {
    get => GetProperty(ref _AnchorId);
    set => SetProperty(ref _AnchorId, value);
  }
  private HexBinary? _AnchorId;
}
