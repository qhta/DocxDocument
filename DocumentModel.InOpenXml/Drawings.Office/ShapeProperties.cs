namespace DocumentModel.Drawings.Office;

/// <summary>
///   Represents the set of shape properties for a DrawingML shape in Office documents, including fill, outline, effects, geometry, and 3D formatting.
///   Enables advanced configuration and rendering of shapes and graphical elements in Office drawings.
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
[OpenXmlType(typeof(DXOD.ShapeProperties))]
[DataContract]
[XmlRoot("ShapeProperties", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(Shape))]
public partial class ShapeProperties: ModelElement<DXOD.ShapeProperties>
{
  /// <summary>
  ///   Black and white rendering mode for the shape, controlling how the shape appears in monochrome or grayscale output.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.ShapeProperties.BlackWhiteMode))]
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
  [OpenXmlProperty(nameof(DXOD.ShapeProperties.Transform2D))]
  public Drawings.Transform2D? Transform2D
  {
    get => GetProperty<Drawings.Transform2D>(ref _Transform2D, GetBackstageObject()?.Transform2D);
    set => SetProperty(ref _Transform2D, value);
  }
  private Drawings.Transform2D? _Transform2D;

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
  ///   Fill formatting for the shape, specifying solid, gradient, pattern, or image fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Fill))]
  public Fill? Fill
  {
    get => GetElement<Fill?, DXD.Fill>(ref _Fill, GetBackstageObject());
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   Outline (stroke) formatting for the shape, specifying line color, width, and style.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LinePropertiesType))]
  public LineProperties? Outline
  {
    get => GetElement<LineProperties?, DXD.LinePropertiesType>(ref _Outline, GetBackstageObject());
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
