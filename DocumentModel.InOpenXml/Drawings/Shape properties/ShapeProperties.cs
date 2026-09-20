namespace DocumentModel.Drawings;

/// <summary>
///   Represents visual properties for a shape, including geometry, fill, outline, effects, 2D and 3D transforms, and extension lists.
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
[OpenXmlType(typeof(DXD.ShapeProperties))]
public abstract partial class ShapeProperties<T>: ModelElement<T> where T: DX.OpenXmlElement
{
  /// <summary>
  ///   Black and white rendering mode for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeProperties.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => GetProperty(ref _BlackWhiteMode, GetBackstageObject(), "BlackWhiteMode");
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   2D transformation applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetElement(ref _Transform2D, GetBackstageObject(), typeof(DXD.Transform2D));
    set => SetProperty(ref _Transform2D, value);
  }
  private Transform2D? _Transform2D;

  /// <summary>
  ///   Custom geometry definition for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomGeometry))]
  public CustomGeometry? CustomGeometry
  {
    get => GetElement(ref _CustomGeometry, GetBackstageObject(), typeof(DXD.CustomGeometry));
    set => SetProperty(ref _CustomGeometry, value);
  }
  private CustomGeometry? _CustomGeometry;

  /// <summary>
  ///   Preset geometry definition for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetGeometry))]
  public PresetGeometry? PresetGeometry
  {
    get => GetElement(ref _PresetGeometry, GetBackstageObject(), typeof(DXD.PresetGeometry));
    set => SetProperty(ref _PresetGeometry, value);
  }
  private PresetGeometry? _PresetGeometry;

  /// <summary>
  ///   Fill formatting for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipFill))]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.GroupFill))]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public Fill? Fill
  {
    get => GetElement(ref _Fill, GetBackstageObject(), 
      typeof(DXD.BlipFill),
      typeof(DXD.GradientFill),
      typeof(DXD.GroupFill),
      typeof(DXD.NoFill),
      typeof(DXD.PatternFill),
      typeof(DXD.SolidFill));
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   Outline formatting for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Outline))]
  public Outline? Outline
  {
    get => GetElement(ref _Outline, GetBackstageObject(), typeof(DXD.Outline));
    set => SetProperty(ref _Outline, value);
  }
  private Outline? _Outline;

  /// <summary>
  ///   List of effects applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement(ref _EffectList, GetBackstageObject(), typeof(DXD.EffectList));
    set => SetProperty(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  ///   Effect DAG (Directed Acyclic Graph) for advanced effect composition.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement(ref _EffectDag, GetBackstageObject(), typeof(DXD.EffectDag));
    set => SetProperty(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;

  /// <summary>
  ///   3D scene properties for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => GetElement(ref _Scene3DType, GetBackstageObject(), typeof(DXD.Scene3DType));
    set => SetProperty(ref _Scene3DType, value);
  }
  private Scene3DType? _Scene3DType;

  /// <summary>
  ///   3D shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => GetElement(ref _Shape3DType, GetBackstageObject(), typeof(DXD.Shape3DType));
    set => SetProperty(ref _Shape3DType, value);
  }
  private Shape3DType? _Shape3DType;

  /// <summary>
  ///   Extension list for additional shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapePropertiesExtensionList))]
  public ShapePropertiesExtensionList? ShapePropertiesExtensionList
  {
    get => GetElement(ref _ShapePropertiesExtensionList, GetBackstageObject(), typeof(DXD.ShapePropertiesExtensionList));
    set => SetProperty(ref _ShapePropertiesExtensionList, value);
  }
  private ShapePropertiesExtensionList? _ShapePropertiesExtensionList;
}

/// <summary>
///  Represents visual properties for a shape, including geometry, fill, outline, effects, 2D and 3D transforms, and extension lists.
/// </summary>
[OpenXmlType(typeof(DXD.ShapeProperties))]
[DataContract]
[XmlRoot("ShapeProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(TextDefault))]
public partial class ShapeProperties: ShapeProperties<DXD.ShapeProperties>
{

}