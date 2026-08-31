namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Shape Properties.
/// </summary>
[OpenXmlType(typeof(DXDD.ShapeProperties))]
[DataContract]
[XmlRoot("ShapeProperties", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ShapeProperties: ModelElement<DXDD.ShapeProperties>
{
  /// <summary>
  ///   Black and White Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ShapeProperties.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => _BlackWhiteMode ??= (BlackWhiteMode?)GetProperty<BlackWhiteMode?>(GetBackstageElement()?.BlackWhiteMode);
    set => UpdateField(ref _BlackWhiteMode, value, nameof(BlackWhiteMode));
  }

  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   2D Transform for Individual Objects.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ShapeProperties.Transform2D))]
  public Transform2D? Transform2D
  {
    get => _Transform2D ??= (Transform2D?)GetProperty<Transform2D?>(GetBackstageElement()?.Transform2D);
    set => UpdateField(ref _Transform2D, value, nameof(Transform2D));
  }

  private Transform2D? _Transform2D;

  /// <summary>
  /// Custom Geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomGeometry))]
  public CustomGeometry? CustomGeometry
  {
    get => _CustomGeometry ??= GetElement<CustomGeometry, DXD.CustomGeometry>(GetBackstageElement());
    set => UpdateField(ref _CustomGeometry, value, nameof(CustomGeometry));
  }

  private CustomGeometry? _CustomGeometry;

  /// <summary>
  /// Preset Geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetGeometry))]
  public PresetGeometry? PresetGeometry
  {
    get => _PresetGeometry ??= GetElement<PresetGeometry, DXD.PresetGeometry>(GetBackstageElement());
    set => UpdateField(ref _PresetGeometry, value, nameof(PresetGeometry));
  }

  private PresetGeometry? _PresetGeometry;

  /// <summary>
  /// Fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NoFill))]
  public Fill? Fill
  {
    get => _Fill ??= GetElement<Fill, DXD.NoFill>(GetBackstageElement());
    set => UpdateField(ref _Fill, value, nameof(Fill));
  }

  private Fill? _Fill;

  /// <summary>
  /// Outline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Outline))]
  public LineProperties? Outline
  {
    get => _Outline ??= GetElement<LineProperties, DXD.Outline>(GetBackstageElement());
    set => UpdateField(ref _Outline, value, nameof(Outline));
  }

  private LineProperties? _Outline;

  /// <summary>
  /// Effect List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => _EffectList ??= GetElement<EffectList, DXD.EffectList>(GetBackstageElement());
    set => UpdateField(ref _EffectList, value, nameof(EffectList));
  }

  private EffectList? _EffectList;

  /// <summary>
  /// Effect Dag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => _EffectDag ??= GetElement<EffectDag, DXD.EffectDag>(GetBackstageElement());
    set => UpdateField(ref _EffectDag, value, nameof(EffectDag));
  }

  private EffectDag? _EffectDag;

  /// <summary>
  /// Scene3 DType.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => _Scene3DType ??= GetElement<Scene3DType, DXD.Scene3DType>(GetBackstageElement());
    set => UpdateField(ref _Scene3DType, value, nameof(Scene3DType));
  }

  private Scene3DType? _Scene3DType;

  /// <summary>
  /// Shape3 DType.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => _Shape3DType ??= GetElement<Shape3DType, DXD.Shape3DType>(GetBackstageElement());
    set => UpdateField(ref _Shape3DType, value, nameof(Shape3DType));
  }

  private Shape3DType? _Shape3DType;

  /// <summary>
  /// Shape Properties Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapePropertiesExtensionList))]
  public ShapePropertiesExtensionList? ShapePropertiesExtensionList
  {
    get => _ShapePropertiesExtensionList ??=
      GetElement<ShapePropertiesExtensionList, DXD.ShapePropertiesExtensionList>(GetBackstageElement());
    set => UpdateField(ref _ShapePropertiesExtensionList, value, nameof(ShapePropertiesExtensionList));
  }

  private ShapePropertiesExtensionList? _ShapePropertiesExtensionList;
}