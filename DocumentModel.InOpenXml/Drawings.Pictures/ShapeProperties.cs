namespace DocumentModel.Drawings.Pictures;

/// <summary>
///   Represents the set of shape properties for a DrawingML picture, including fill, outline, effects, geometry, and 3D formatting.
///   Enables advanced configuration and rendering of shapes and images in Office documents.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.CustomGeometry</description></item>
/// <item><description>DocumentModel.Drawings.EffectDag</description></item>
/// <item><description>DocumentModel.Drawings.EffectList</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.GroupFill</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.PresetGeometry</description></item>
/// <item><description>DocumentModel.Drawings.Scene3DType</description></item>
/// <item><description>DocumentModel.Drawings.Shape3DType</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// <item><description>DocumentModel.Drawings.Transform2D</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDP.ShapeProperties))]
[DataContract]
[XmlRoot("ShapeProperties", Namespace = "DocumentModel.Drawings.Pictures")]
[ChildOf(typeof(Picture))]
public partial class ShapeProperties: ModelElement<DXDP.ShapeProperties>
{
  /// <summary>
  ///   Black and white rendering mode for the shape, controlling how the shape appears in monochrome or grayscale output.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDP.ShapeProperties.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => GetProperty<BlackWhiteMode>(ref _BlackWhiteMode, GetBackstageObject()?.BlackWhiteMode);
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   2D transformation for the shape, specifying scaling, rotation, and translation for layout and positioning.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDP.ShapeProperties.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetProperty<Transform2D>(ref _Transform2D, GetBackstageObject()?.Transform2D);
    set => SetProperty(ref _Transform2D, value);
  }
  private Transform2D? _Transform2D;

  /// <summary>
  ///   Custom geometry definition for the shape, allowing for user-defined shapes and paths.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomGeometry))]
  public CustomGeometry? CustomGeometry
  {
    get => GetElement<CustomGeometry?, DXD.CustomGeometry>(ref _CustomGeometry, GetBackstageObject());
    set => SetProperty(ref _CustomGeometry, value);
  }
  private CustomGeometry? _CustomGeometry;

  /// <summary>
  ///   Preset geometry definition for the shape, selecting from predefined shapes and line types.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetGeometry))]
  public PresetGeometry? PresetGeometry
  {
    get => GetElement<PresetGeometry?, DXD.PresetGeometry>(ref _PresetGeometry, GetBackstageObject());
    set => SetProperty(ref _PresetGeometry, value);
  }
  private PresetGeometry? _PresetGeometry;

  /// <summary>
  ///   Indicates that the shape has no fill applied.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NoFill))]
  public bool? NoFill
  {
    get => GetElement<bool?, DXD.NoFill>(ref _NoFill, GetBackstageObject());
    set => SetProperty(ref _NoFill, value);
  }
  private bool? _NoFill;

  /// <summary>
  ///   Solid fill formatting for the shape, specifying a single color fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public SolidFill? SolidFill
  {
    get => GetElement<SolidFill?, DXD.SolidFill>(ref _SolidFill, GetBackstageObject());
    set => SetProperty(ref _SolidFill, value);
  }
  private SolidFill? _SolidFill;

  /// <summary>
  ///   Gradient fill formatting for the shape, specifying a color gradient fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  public GradientFill? GradientFill
  {
    get => GetElement<GradientFill?, DXD.GradientFill>(ref _GradientFill, GetBackstageObject());
    set => SetProperty(ref _GradientFill, value);
  }
  private GradientFill? _GradientFill;

  /// <summary>
  ///   Blip fill formatting for the shape, specifying an image or texture fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.BlipFill))]
  public Drawings.BlipFill? BlipFill
  {
    get => GetElement<Drawings.BlipFill?, DXDP.BlipFill>(ref _BlipFill, GetBackstageObject());
    set => SetProperty(ref _BlipFill, value);
  }
  private Drawings.BlipFill? _BlipFill;

  /// <summary>
  ///   Pattern fill formatting for the shape, specifying a repeating pattern fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  public PatternFill? PatternFill
  {
    get => GetElement<PatternFill?, DXD.PatternFill>(ref _PatternFill, GetBackstageObject());
    set => SetProperty(ref _PatternFill, value);
  }
  private PatternFill? _PatternFill;

  /// <summary>
  ///   Indicates that the shape uses the group fill from its parent group shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.GroupFill))]
  public bool? GroupFill
  {
    get => GetElement<bool?, DXD.GroupFill>(ref _GroupFill, GetBackstageObject());
    set => SetProperty(ref _GroupFill, value);
  }
  private bool? _GroupFill;

  /// <summary>
  ///   Outline (stroke) formatting for the shape, specifying line color, width, and style.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Outline))]
  public LineProperties? Outline
  {
    get => GetElement<LineProperties?, DXD.Outline>(ref _Outline, GetBackstageObject());
    set => SetProperty(ref _Outline, value);
  }
  private LineProperties? _Outline;

  /// <summary>
  ///   List of visual effects applied to the shape, such as shadows, glows, and reflections.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement<EffectList?, DXD.EffectList>(ref _EffectList, GetBackstageObject());
    set => SetProperty(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  ///   Effect DAG (Directed Acyclic Graph) for advanced effect sequencing and layering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement<EffectDag?, DXD.EffectDag>(ref _EffectDag, GetBackstageObject());
    set => SetProperty(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;

  /// <summary>
  ///   3D scene formatting for the shape, specifying camera, lighting, and perspective settings.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => GetElement<Scene3DType?, DXD.Scene3DType>(ref _Scene3DType, GetBackstageObject());
    set => SetProperty(ref _Scene3DType, value);
  }
  private Scene3DType? _Scene3DType;

  /// <summary>
  ///   3D shape formatting for the shape, specifying extrusion, bevel, and contour settings.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => GetElement<Shape3DType?, DXD.Shape3DType>(ref _Shape3DType, GetBackstageObject());
    set => SetProperty(ref _Shape3DType, value);
  }
  private Shape3DType? _Shape3DType;

  /// <summary>
  ///   List of extension elements for the shape properties, supporting extensibility and application-specific data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapePropertiesExtensionList))]
  public ShapePropertiesExtensionList? ShapePropertiesExtensionList
  {
    get => GetElement<ShapePropertiesExtensionList?, DXD.ShapePropertiesExtensionList>(ref _ShapePropertiesExtensionList, GetBackstageObject());
    set => SetProperty(ref _ShapePropertiesExtensionList, value);
  }
  private ShapePropertiesExtensionList? _ShapePropertiesExtensionList;
}
