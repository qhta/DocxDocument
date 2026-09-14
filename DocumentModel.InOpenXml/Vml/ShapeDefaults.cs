namespace DocumentModel.Vml;

/// <summary>
///   New Shape Defaults.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Callout</description></item>
/// <item><description>DocumentModel.Vml.ColorMenu</description></item>
/// <item><description>DocumentModel.Vml.ColorMostRecentlyUsed</description></item>
/// <item><description>DocumentModel.Vml.Extrusion</description></item>
/// <item><description>DocumentModel.Vml.Fill</description></item>
/// <item><description>DocumentModel.Vml.ImageData</description></item>
/// <item><description>DocumentModel.Vml.Lock</description></item>
/// <item><description>DocumentModel.Vml.Shadow</description></item>
/// <item><description>DocumentModel.Vml.Skew</description></item>
/// <item><description>DocumentModel.Vml.Stroke</description></item>
/// <item><description>DocumentModel.Vml.TextBox</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXVO.ShapeDefaults))]
[DataContract]
[XmlRoot("ShapeDefaults", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMWD.ShapeDefaults))]
[ChildOf(typeof(DMWV.HeaderShapeDefaults))]
public partial class ShapeDefaults : ModelElement<DXVO.ShapeDefaults>
{
  /// <summary>
  ///   Shape ID Optional Storage
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.MaxShapeId))]
  public Int64? MaxShapeId
  {
    get => GetProperty<Int64>(ref _MaxShapeId, GetBackstageObject()?.MaxShapeId);
    set => SetProperty(ref _MaxShapeId, value);
  }
  private Int64? _MaxShapeId;

  /// <summary>
  ///   style
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Style))]
  public string? Style
  {
    get => GetProperty(ref _Style, GetBackstageObject()?.Style);
    set => SetProperty(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  ///   Shape Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.BeFilled))]
  public bool? BeFilled
  {
    get => GetProperty<bool>(ref _BeFilled, GetBackstageObject()?.BeFilled);
    set => SetProperty(ref _BeFilled, value);
  }
  private bool? _BeFilled;

  /// <summary>
  ///   Default Fill Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.FillColor))]
  public DMV.VmlColor? FillColor
  {
    get => GetProperty<DMV.VmlColor>(ref _FillColor, GetBackstageObject()?.FillColor);
    set => SetProperty(ref _FillColor, value);
  }
  private DMV.VmlColor? _FillColor;

  /// <summary>
  ///   Shape Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.IsStroke))]
  public bool? IsStroke
  {
    get => GetProperty<bool>(ref _IsStroke, GetBackstageObject()?.IsStroke);
    set => SetProperty(ref _IsStroke, value);
  }
  private bool? _IsStroke;

  /// <summary>
  ///   Shape Stroke Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.StrokeColor))]
  public DMV.VmlColor? StrokeColor
  {
    get => GetProperty<DMV.VmlColor>(ref _StrokeColor, GetBackstageObject()?.StrokeColor);
    set => SetProperty(ref _StrokeColor, value);
  }
  private DMV.VmlColor? _StrokeColor;

  /// <summary>
  ///   Allow in Table Cell
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.AllowInCell))]
  public bool? AllowInCell
  {
    get => GetProperty<bool>(ref _AllowInCell, GetBackstageObject()?.AllowInCell);
    set => SetProperty(ref _AllowInCell, value);
  }
  private bool? _AllowInCell;

  /// <summary>
  ///   Allow shape overlap
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.AllowOverlap))]
  public bool? AllowOverlap
  {
    get => GetProperty<bool>(ref _AllowOverlap, GetBackstageObject()?.AllowOverlap);
    set => SetProperty(ref _AllowOverlap, value);
  }
  private bool? _AllowOverlap;

  /// <summary>
  ///   Type of Inset Margin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.InsetMode))]
  public InsetMargin? InsetMode
  {
    get => GetProperty<InsetMargin>(ref _InsetMode, GetBackstageObject()?.InsetMode);
    set => SetProperty(ref _InsetMode, value);
  }
  private InsetMargin? _InsetMode;

  /// <summary>
  ///   Fill.
  /// </summary>

  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Fill))]
  public Fill? Fill
  {
    get => GetProperty<Fill>(ref _Fill, GetBackstageObject()?.Fill);
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   ImageData.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.ImageData))]
  public ImageData? ImageData
  {
    get => GetProperty<ImageData>(ref _ImageData, GetBackstageObject()?.ImageData);
    set => SetProperty(ref _ImageData, value);
  }
  private ImageData? _ImageData;

  /// <summary>
  ///   Stroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Stroke))]
  public Stroke? Stroke
  {
    get => GetProperty<Stroke>(ref _Stroke, GetBackstageObject()?.Stroke);
    set => SetProperty(ref _Stroke, value);
  }
  private Stroke? _Stroke;

  /// <summary>
  ///   TextBox.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.TextBox))]
  public TextBox? TextBox
  {
    get => GetProperty<TextBox>(ref _TextBox, GetBackstageObject()?.TextBox);
    set => SetProperty(ref _TextBox, value);
  }
  private TextBox? _TextBox;

  /// <summary>
  ///   Shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Shadow))]
  public Shadow? Shadow
  {
    get => GetProperty<Shadow>(ref _Shadow, GetBackstageObject()?.Shadow);
    set => SetProperty(ref _Shadow, value);
  }
  private Shadow? _Shadow;

  /// <summary>
  ///   Skew.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Skew))]
  public Skew? Skew
  {
    get => GetProperty<Skew>(ref _Skew, GetBackstageObject()?.Skew);
    set => SetProperty(ref _Skew, value);
  }
  private Skew? _Skew;

  /// <summary>
  ///   Extrusion.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Extrusion))]
  public Extrusion? Extrusion
  {
    get => GetProperty<Extrusion>(ref _Extrusion, GetBackstageObject()?.Extrusion);
    set => SetProperty(ref _Extrusion, value);
  }
  private Extrusion? _Extrusion;

  /// <summary>
  ///   Callout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Callout))]
  public Callout? Callout
  {
    get => GetProperty<Callout>(ref _Callout, GetBackstageObject()?.Callout);
    set => SetProperty(ref _Callout, value);
  }
  private Callout? _Callout;

  /// <summary>
  ///   Shape Protections.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Lock))]
  public Lock? Lock
  {
    get => GetProperty<Lock>(ref _Lock, GetBackstageObject()?.Lock);
    set => SetProperty(ref _Lock, value);
  }
  private Lock? _Lock;

  /// <summary>
  ///   Most Recently Used Colors.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.ColorMostRecentlyUsed))]
  public ColorMostRecentlyUsed? ColorMostRecentlyUsed
  {
    get => GetProperty<ColorMostRecentlyUsed>(ref _ColorMostRecentlyUsed, GetBackstageObject()?.ColorMostRecentlyUsed);
    set => SetProperty(ref _ColorMostRecentlyUsed, value);
  }
  private ColorMostRecentlyUsed? _ColorMostRecentlyUsed;

  /// <summary>
  ///   UI Default Colors.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.ColorMenu))]
  public ColorMenu? ColorMenu
  {
    get => GetProperty<ColorMenu>(ref _ColorMenu, GetBackstageObject()?.ColorMenu);
    set => SetProperty(ref _ColorMenu, value);
  }
  private ColorMenu? _ColorMenu;

  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;
}
