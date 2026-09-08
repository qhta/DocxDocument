namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the ShapeProperties Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.ShapeProperties))]
[DataContract]
[XmlRoot("ShapeProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class ShapeProperties: ModelElement<DXO16DCD.ShapeProperties>
{
  /// <summary>
  /// Specifies the black white mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ShapeProperties.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => GetProperty<BlackWhiteMode>(ref _BlackWhiteMode, GetBackstageElement()?.BlackWhiteMode);
    set => UpdateField(ref _BlackWhiteMode, value);
  }

  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  /// Specifies the transform2d.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ShapeProperties.Transform2D))]
  public Drawings.Transform2D? Transform2D
  {
    get => GetProperty<Drawings.Transform2D>(ref _Transform2D, GetBackstageElement()?.Transform2D);
    set => UpdateField(ref _Transform2D, value);
  }

  private Drawings.Transform2D? _Transform2D;

  /// <summary>
  /// Specifies the custom geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomGeometry))]
  public CustomGeometry? CustomGeometry
  {
    get => _CustomGeometry;
    set => UpdateField(ref _CustomGeometry, value);
  }

  private CustomGeometry? _CustomGeometry;

  /// <summary>
  /// Specifies the preset geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetGeometry))]
  public PresetGeometry? PresetGeometry
  {
    get => _PresetGeometry;
    set => UpdateField(ref _PresetGeometry, value);
  }

  private PresetGeometry? _PresetGeometry;

  /// <summary>
  /// Specifies the fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Fill))]
  public Fill? Fill { get => _Fill; set => UpdateField(ref _Fill, value); }

  private Fill? _Fill;

  /// <summary>
  /// Specifies the outline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Outline))]
  public LineProperties? Outline { get => _Outline; set => UpdateField(ref _Outline, value); }

  private LineProperties? _Outline;

  /// <summary>
  /// Specifies the effect list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList { get => _EffectList; set => UpdateField(ref _EffectList, value); }

  private EffectList? _EffectList;

  /// <summary>
  /// Specifies the effect dag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag { get => _EffectDag; set => UpdateField(ref _EffectDag, value); }

  private EffectDag? _EffectDag;

  /// <summary>
  /// Specifies the scene3d type.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => _Scene3DType;
    set => UpdateField(ref _Scene3DType, value);
  }

  private Scene3DType? _Scene3DType;

  /// <summary>
  /// Specifies the shape3d type.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => _Shape3DType;
    set => UpdateField(ref _Shape3DType, value);
  }

  private Shape3DType? _Shape3DType;

  /// <summary>
  /// Specifies the shape properties extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapePropertiesExtensionList))]
  public ShapePropertiesExtensionList? ShapePropertiesExtensionList
  {
    get => _ShapePropertiesExtensionList;
    set => UpdateField(ref _ShapePropertiesExtensionList, value);
  }

  private ShapePropertiesExtensionList? _ShapePropertiesExtensionList;
}