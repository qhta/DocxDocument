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
    get => _MaxShapeId ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.MaxShapeId);
    set => UpdateField(ref _MaxShapeId, value, nameof(MaxShapeId));
  }
  private Int64? _MaxShapeId;

  /// <summary>
  ///   style
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Style))]
  public string? Style
  {
    get => _Style ??= (string?)GetProperty<string?>(GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value, nameof(Style));
  }
  private string? _Style;

  /// <summary>
  ///   Shape Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.BeFilled))]
  public bool? BeFilled
  {
    get => _BeFilled ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.BeFilled);
    set => UpdateField(ref _BeFilled, value, nameof(BeFilled));
  }
  private bool? _BeFilled;

  /// <summary>
  ///   Default Fill Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.FillColor))]
  public DMV.VmlColor? FillColor
  {
    get => _FillColor ??= (DMV.VmlColor?)GetProperty<DMV.VmlColor?>(GetBackstageElement()?.FillColor);
    set => UpdateField(ref _FillColor, value, nameof(FillColor));
  }
  private DMV.VmlColor? _FillColor;

  /// <summary>
  ///   Shape Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.IsStroke))]
  public bool? IsStroke
  {
    get => _IsStroke ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.IsStroke);
    set => UpdateField(ref _IsStroke, value, nameof(IsStroke));
  }
  private bool? _IsStroke;

  /// <summary>
  ///   Shape Stroke Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.StrokeColor))]
  public DMV.VmlColor? StrokeColor
  {
    get => _StrokeColor ??= (DMV.VmlColor?)GetProperty<DMV.VmlColor?>(GetBackstageElement()?.StrokeColor);
    set => UpdateField(ref _StrokeColor, value, nameof(StrokeColor));
  }
  private DMV.VmlColor? _StrokeColor;

  /// <summary>
  ///   Allow in Table Cell
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.AllowInCell))]
  public bool? AllowInCell
  {
    get => _AllowInCell ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowInCell);
    set => UpdateField(ref _AllowInCell, value, nameof(AllowInCell));
  }
  private bool? _AllowInCell;

  /// <summary>
  ///   Allow shape overlap
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.AllowOverlap))]
  public bool? AllowOverlap
  {
    get => _AllowOverlap ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowOverlap);
    set => UpdateField(ref _AllowOverlap, value, nameof(AllowOverlap));
  }
  private bool? _AllowOverlap;

  /// <summary>
  ///   Type of Inset Margin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.InsetMode))]
  public InsetMargin? InsetMode
  {
    get => _InsetMode ??= (InsetMargin?)GetProperty<InsetMargin?>(GetBackstageElement()?.InsetMode);
    set => UpdateField(ref _InsetMode, value, nameof(InsetMode));
  }
  private InsetMargin? _InsetMode;

  /// <summary>
  ///   Fill.
  /// </summary>

  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Fill))]
  public Fill? Fill
  {
    get => _Fill ??= (Fill?)GetProperty<Fill?>(GetBackstageElement()?.Fill);
    set => UpdateField(ref _Fill, value, nameof(Fill));
  }
  private Fill? _Fill;

  /// <summary>
  ///   ImageData.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.ImageData))]
  public ImageData? ImageData
  {
    get => _ImageData ??= (ImageData?)GetProperty<ImageData?>(GetBackstageElement()?.ImageData);
    set => UpdateField(ref _ImageData, value, nameof(ImageData));
  }
  private ImageData? _ImageData;

  /// <summary>
  ///   Stroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Stroke))]
  public Stroke? Stroke
  {
    get => _Stroke ??= (Stroke?)GetProperty<Stroke?>(GetBackstageElement()?.Stroke);
    set => UpdateField(ref _Stroke, value, nameof(Stroke));
  }
  private Stroke? _Stroke;

  /// <summary>
  ///   TextBox.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.TextBox))]
  public TextBox? TextBox
  {
    get => _TextBox ??= (TextBox?)GetProperty<TextBox?>(GetBackstageElement()?.TextBox);
    set => UpdateField(ref _TextBox, value, nameof(TextBox));
  }
  private TextBox? _TextBox;

  /// <summary>
  ///   Shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Shadow))]
  public Shadow? Shadow
  {
    get => _Shadow ??= (Shadow?)GetProperty<Shadow?>(GetBackstageElement()?.Shadow);
    set => UpdateField(ref _Shadow, value, nameof(Shadow));
  }
  private Shadow? _Shadow;

  /// <summary>
  ///   Skew.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Skew))]
  public Skew? Skew
  {
    get => _Skew ??= (Skew?)GetProperty<Skew?>(GetBackstageElement()?.Skew);
    set => UpdateField(ref _Skew, value, nameof(Skew));
  }
  private Skew? _Skew;

  /// <summary>
  ///   Extrusion.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Extrusion))]
  public Extrusion? Extrusion
  {
    get => _Extrusion ??= (Extrusion?)GetProperty<Extrusion?>(GetBackstageElement()?.Extrusion);
    set => UpdateField(ref _Extrusion, value, nameof(Extrusion));
  }
  private Extrusion? _Extrusion;

  /// <summary>
  ///   Callout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Callout))]
  public Callout? Callout
  {
    get => _Callout ??= (Callout?)GetProperty<Callout?>(GetBackstageElement()?.Callout);
    set => UpdateField(ref _Callout, value, nameof(Callout));
  }
  private Callout? _Callout;

  /// <summary>
  ///   Shape Protections.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Lock))]
  public Lock? Lock
  {
    get => _Lock ??= (Lock?)GetProperty<Lock?>(GetBackstageElement()?.Lock);
    set => UpdateField(ref _Lock, value, nameof(Lock));
  }
  private Lock? _Lock;

  /// <summary>
  ///   Most Recently Used Colors.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.ColorMostRecentlyUsed))]
  public ColorMostRecentlyUsed? ColorMostRecentlyUsed
  {
    get => _ColorMostRecentlyUsed ??= (ColorMostRecentlyUsed?)GetProperty<ColorMostRecentlyUsed?>(GetBackstageElement()?.ColorMostRecentlyUsed);
    set => UpdateField(ref _ColorMostRecentlyUsed, value, nameof(ColorMostRecentlyUsed));
  }
  private ColorMostRecentlyUsed? _ColorMostRecentlyUsed;

  /// <summary>
  ///   UI Default Colors.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.ColorMenu))]
  public ColorMenu? ColorMenu
  {
    get => _ColorMenu ??= (ColorMenu?)GetProperty<ColorMenu?>(GetBackstageElement()?.ColorMenu);
    set => UpdateField(ref _ColorMenu, value, nameof(ColorMenu));
  }
  private ColorMenu? _ColorMenu;

  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeDefaults.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => _Extension ??= (ExtensionHandlingBehavior?)GetProperty<ExtensionHandlingBehavior?>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }
  private ExtensionHandlingBehavior? _Extension;
}
