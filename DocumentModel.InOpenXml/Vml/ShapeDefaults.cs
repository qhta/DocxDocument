namespace DocumentModel.Vml;

/// <summary>
///   New Shape Defaults.
/// </summary>
[OpenXmlType(typeof(DXVO.ShapeDefaults))]
[DataContract]
[XmlRoot("ShapeDefaults", Namespace = "DocumentModel.Vml")]
public partial class ShapeDefaults : ModelElement<DXVO.ShapeDefaults>
{
  /// <summary>
  ///   Shape ID Optional Storage
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.MaxShapeId))]
  public Int64? MaxShapeId
  {
    get => GetValueProperty<Int64>(ref _MaxShapeId, GetBackstageElement()?.MaxShapeId);
    set => UpdateField(ref _MaxShapeId, value);
  }
  private Int64? _MaxShapeId;

  /// <summary>
  ///   style
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Style))]
  public string? Style
  {
    get => GetStringProperty(ref _Style, GetBackstageElement()?.Style);
    set => UpdateStringField(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  ///   Shape Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.BeFilled))]
  public bool? BeFilled
  {
    get => GetValueProperty<bool>(ref _BeFilled, GetBackstageElement()?.BeFilled);
    set => UpdateField(ref _BeFilled, value);
  }
  private bool? _BeFilled;

  /// <summary>
  ///   Default Fill Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.FillColor))]
  public DMV.VmlColor? FillColor
  {
    get => GetProperty<DMV.VmlColor>(ref _FillColor, GetBackstageElement()?.FillColor);
    set => UpdateField(ref _FillColor, value);
  }
  private DMV.VmlColor? _FillColor;

  /// <summary>
  ///   Shape Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.IsStroke))]
  public bool? IsStroke
  {
    get => GetValueProperty<bool>(ref _IsStroke, GetBackstageElement()?.IsStroke);
    set => UpdateField(ref _IsStroke, value);
  }
  private bool? _IsStroke;

  /// <summary>
  ///   Shape Stroke Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.StrokeColor))]
  public DMV.VmlColor? StrokeColor
  {
    get => GetProperty<DMV.VmlColor>(ref _StrokeColor, GetBackstageElement()?.StrokeColor);
    set => UpdateField(ref _StrokeColor, value);
  }
  private DMV.VmlColor? _StrokeColor;

  /// <summary>
  ///   Allow in Table Cell
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.AllowInCell))]
  public bool? AllowInCell
  {
    get => GetValueProperty<bool>(ref _AllowInCell, GetBackstageElement()?.AllowInCell);
    set => UpdateField(ref _AllowInCell, value);
  }
  private bool? _AllowInCell;

  /// <summary>
  ///   Allow shape overlap
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.AllowOverlap))]
  public bool? AllowOverlap
  {
    get => GetValueProperty<bool>(ref _AllowOverlap, GetBackstageElement()?.AllowOverlap);
    set => UpdateField(ref _AllowOverlap, value);
  }
  private bool? _AllowOverlap;

  /// <summary>
  ///   Type of Inset Margin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.InsetMode))]
  public InsetMargin? InsetMode
  {
    get => GetValueProperty<InsetMargin>(ref _InsetMode, GetBackstageElement()?.InsetMode);
    set => UpdateField(ref _InsetMode, value);
  }
  private InsetMargin? _InsetMode;

  /// <summary>
  ///   Fill.
  /// </summary>

  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Fill))]
  public Fill? Fill
  {
    get => GetProperty<Fill>(ref _Fill, GetBackstageElement()?.Fill);
    set => UpdateField(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   ImageData.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.ImageData))]
  public ImageData? ImageData
  {
    get => GetProperty<ImageData>(ref _ImageData, GetBackstageElement()?.ImageData);
    set => UpdateField(ref _ImageData, value);
  }
  private ImageData? _ImageData;

  /// <summary>
  ///   Stroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Stroke))]
  public Stroke? Stroke
  {
    get => GetProperty<Stroke>(ref _Stroke, GetBackstageElement()?.Stroke);
    set => UpdateField(ref _Stroke, value);
  }
  private Stroke? _Stroke;

  /// <summary>
  ///   TextBox.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.TextBox))]
  public TextBox? TextBox
  {
    get => GetProperty<TextBox>(ref _TextBox, GetBackstageElement()?.TextBox);
    set => UpdateField(ref _TextBox, value);
  }
  private TextBox? _TextBox;

  /// <summary>
  ///   Shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Shadow))]
  public Shadow? Shadow
  {
    get => GetProperty<Shadow>(ref _Shadow, GetBackstageElement()?.Shadow);
    set => UpdateField(ref _Shadow, value);
  }
  private Shadow? _Shadow;

  /// <summary>
  ///   Skew.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Skew))]
  public Skew? Skew
  {
    get => GetProperty<Skew>(ref _Skew, GetBackstageElement()?.Skew);
    set => UpdateField(ref _Skew, value);
  }
  private Skew? _Skew;

  /// <summary>
  ///   Extrusion.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Extrusion))]
  public Extrusion? Extrusion
  {
    get => GetProperty<Extrusion>(ref _Extrusion, GetBackstageElement()?.Extrusion);
    set => UpdateField(ref _Extrusion, value);
  }
  private Extrusion? _Extrusion;

  /// <summary>
  ///   Callout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Callout))]
  public Callout? Callout
  {
    get => GetProperty<Callout>(ref _Callout, GetBackstageElement()?.Callout);
    set => UpdateField(ref _Callout, value);
  }
  private Callout? _Callout;

  /// <summary>
  ///   Shape Protections.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Lock))]
  public Lock? Lock
  {
    get => GetProperty<Lock>(ref _Lock, GetBackstageElement()?.Lock);
    set => UpdateField(ref _Lock, value);
  }
  private Lock? _Lock;

  /// <summary>
  ///   Most Recently Used Colors.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.ColorMostRecentlyUsed))]
  public ColorMostRecentlyUsed? ColorMostRecentlyUsed
  {
    get => GetProperty<ColorMostRecentlyUsed>(ref _ColorMostRecentlyUsed, GetBackstageElement()?.ColorMostRecentlyUsed);
    set => UpdateField(ref _ColorMostRecentlyUsed, value);
  }
  private ColorMostRecentlyUsed? _ColorMostRecentlyUsed;

  /// <summary>
  ///   UI Default Colors.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.ColorMenu))]
  public ColorMenu? ColorMenu
  {
    get => GetProperty<ColorMenu>(ref _ColorMenu, GetBackstageElement()?.ColorMenu);
    set => UpdateField(ref _ColorMenu, value);
  }
  private ColorMenu? _ColorMenu;

  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;
}
