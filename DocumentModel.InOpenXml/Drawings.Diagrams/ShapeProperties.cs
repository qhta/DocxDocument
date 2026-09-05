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
    get => GetValueProperty<BlackWhiteMode>(ref _BlackWhiteMode, GetBackstageElement()?.BlackWhiteMode);
    set => UpdateField(ref _BlackWhiteMode, value);
  }

  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   2D Transform for Individual Objects.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ShapeProperties.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetProperty<Transform2D>(ref _Transform2D, GetBackstageElement()?.Transform2D);
    set => UpdateField(ref _Transform2D, value);
  }

  private Transform2D? _Transform2D;

  /// <summary>
  /// Custom Geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomGeometry))]
  public CustomGeometry? CustomGeometry
  {
    get => GetElement<CustomGeometry, DXD.CustomGeometry>(ref _CustomGeometry, GetBackstageElement());
    set => UpdateField(ref _CustomGeometry, value);
  }

  private CustomGeometry? _CustomGeometry;

  /// <summary>
  /// Preset Geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetGeometry))]
  public PresetGeometry? PresetGeometry
  {
    get => GetElement<PresetGeometry, DXD.PresetGeometry>(ref _PresetGeometry, GetBackstageElement());
    set => UpdateField(ref _PresetGeometry, value);
  }

  private PresetGeometry? _PresetGeometry;

  /// <summary>
  /// Fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NoFill))]
  public Fill? Fill
  {
    get => GetElement<Fill, DXD.NoFill>(ref _Fill, GetBackstageElement());
    set => UpdateField(ref _Fill, value);
  }

  private Fill? _Fill;

  /// <summary>
  /// Outline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Outline))]
  public LineProperties? Outline
  {
    get => GetElement<LineProperties, DXD.Outline>(ref _Outline, GetBackstageElement());
    set => UpdateField(ref _Outline, value);
  }

  private LineProperties? _Outline;

  /// <summary>
  /// Effect List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement<EffectList, DXD.EffectList>(ref _EffectList, GetBackstageElement());
    set => UpdateField(ref _EffectList, value);
  }

  private EffectList? _EffectList;

  /// <summary>
  /// Effect Dag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement<EffectDag, DXD.EffectDag>(ref _EffectDag, GetBackstageElement());
    set => UpdateField(ref _EffectDag, value);
  }

  private EffectDag? _EffectDag;

  /// <summary>
  /// Scene3 DType.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => GetElement<Scene3DType, DXD.Scene3DType>(ref _Scene3DType, GetBackstageElement());
    set => UpdateField(ref _Scene3DType, value);
  }

  private Scene3DType? _Scene3DType;

  /// <summary>
  /// Shape3 DType.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => GetElement<Shape3DType, DXD.Shape3DType>(ref _Shape3DType, GetBackstageElement());
    set => UpdateField(ref _Shape3DType, value);
  }

  private Shape3DType? _Shape3DType;

  /// <summary>
  /// Shape Properties Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapePropertiesExtensionList))]
  public ShapePropertiesExtensionList? ShapePropertiesExtensionList
  {
    get => GetElement<ShapePropertiesExtensionList, DXD.ShapePropertiesExtensionList>(ref _ShapePropertiesExtensionList, GetBackstageElement());
    set => UpdateField(ref _ShapePropertiesExtensionList, value);
  }

  private ShapePropertiesExtensionList? _ShapePropertiesExtensionList;
}